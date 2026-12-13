
import re


# Sri Lankan historical province codes.
# Used only for the specific OCR correction rule below.
PROVINCE_CODES = {
    "WP": "Western",
    "CP": "Central",
    "SP": "Southern",
    "NP": "Northern",
    "EP": "Eastern",
    "NW": "North Western",
    "NC": "North Central",
    "UP": "Uva",
    "SG": "Sabaragamuwa",
}


def normalize_plate(text: str) -> str:
    """
    Normalize a registration number.

    Remove spaces and special characters and convert to uppercase.
    No fixed registration length or format is assumed.
    """
    if not text:
        return ""

    return re.sub(r"[^A-Z0-9]", "", str(text).upper())


def parse_plate(text: str):
    """
    Parse a registration number without assuming a fixed length.

    Examples:
        SP QL-9904 -> SPQL9904
        CBO 3286   -> CBO3286

    Returns None only when no alphanumeric characters remain.
    """

    plate = normalize_plate(text)

    if not plate:
        return None

    # General information available for any registration.
    details = {
        "original": text,
        "normalized": plate,
        "length": len(plate),
        "letters": "".join(c for c in plate if c.isalpha()),
        "digits": "".join(c for c in plate if c.isdigit()),
    }

    # Optional breakdown for registrations ending in digits.
    # This is descriptive, not a format validation rule.
    match = re.fullmatch(r"([A-Z]+)([0-9]+)", plate)

    if match:
        details["prefix"] = match.group(1)
        details["number"] = match.group(2)

    # Preserve the previous breakdown for the known
    # province + series + four-digit registration pattern.
    if (
        len(plate) == 8
        and plate[:2] in PROVINCE_CODES
        and plate[2:4].isalpha()
        and plate[4:].isdigit()
    ):
        details["province_code"] = plate[:2]
        details["province_name"] = PROVINCE_CODES[plate[:2]]
        details["series"] = plate[2:4]

    return details


def get_plate_candidates(ocr_text: str):
    """
    Generate possible OCR readings.

    Always preserve the original normalized reading.

    Only apply the existing reversed-letter-pair correction
    to the known 4-letter + 4-digit structure when the
    rearranged first pair is a recognized province code.
    """

    normalized = normalize_plate(ocr_text)

    if not normalized:
        return []

    candidates = [
        {
            "plate": normalized,
            "method": "original",
        }
    ]

    # Example:
    # OCR: QLSP9904
    # Alternative: SPQL9904

    if (
        len(normalized) == 8
        and normalized[:4].isalpha()
        and normalized[4:].isdigit()
    ):
        first_pair = normalized[:2]
        second_pair = normalized[2:4]
        number = normalized[4:]

        rearranged = second_pair + first_pair + number

        if (
            second_pair in PROVINCE_CODES
            and rearranged != normalized
        ):
            candidates.append({
                "plate": rearranged,
                "method": "reversed_letter_pairs",
            })

    return candidates


def levenshtein_distance(a: str, b: str) -> int:
    """
    Standard edit distance between two strings
    (insertions, deletions, substitutions all cost 1).
    """

    if a == b:
        return 0

    if not a:
        return len(b)

    if not b:
        return len(a)

    previous_row = list(range(len(b) + 1))

    for i, char_a in enumerate(a, start=1):

        current_row = [i]

        for j, char_b in enumerate(b, start=1):

            insertion_cost = previous_row[j] + 1
            deletion_cost = current_row[j - 1] + 1
            substitution_cost = previous_row[j - 1] + (char_a != char_b)

            current_row.append(
                min(insertion_cost, deletion_cost, substitution_cost)
            )

        previous_row = current_row

    return previous_row[-1]


def match_plate(ocr_text: str, target_plate: str, max_distance: int = 2):
    """
    Compare the normalized OCR registration against the
    customer-entered registration.

    Tries an exact match first (including the known
    reversed-letter-pair correction). If nothing matches
    exactly, falls back to a fuzzy match: the candidate with
    the smallest edit distance to the target is accepted if
    that distance is within `max_distance`.

    OCR readings are rarely pixel-perfect (dropped/added/
    misread characters are common), so single-frame fuzzy
    matches are expected to be noisy. The caller's frame-
    voting window (see MatchTracker / REQUIRED_MATCHES /
    VOTE_WINDOW) is what turns a repeated fuzzy match into a
    confirmed "vehicle found" result, so this function does
    not need to be certain on its own.

    Raise `max_distance` and you'll catch worse OCR readings,
    but also raise the risk of matching the wrong vehicle on
    plates that are only 1-2 characters apart. Tune with real
    OCR output before changing the default.
    """

    target = normalize_plate(target_plate)

    if not target:
        return {
            "matched": False,
            "plate": None,
            "method": "invalid_target",
        }

    candidates = get_plate_candidates(ocr_text)

    # --------------------------------------
    # EXACT MATCH (includes rearranged pairs)
    # --------------------------------------

    for candidate in candidates:
        if candidate["plate"] == target:
            return {
                "matched": True,
                "plate": candidate["plate"],
                "method": candidate["method"],
            }

    # --------------------------------------
    # FUZZY FALLBACK
    # --------------------------------------

    if max_distance > 0 and candidates:

        best_candidate = None
        best_distance = max_distance + 1

        for candidate in candidates:

            distance = levenshtein_distance(candidate["plate"], target)

            if distance <= max_distance and distance < best_distance:
                best_candidate = candidate
                best_distance = distance

        if best_candidate is not None:
            return {
                "matched": True,
                "plate": best_candidate["plate"],
                "method": f"fuzzy_distance_{best_distance}",
            }

    return {
        "matched": False,
        "plate": None,
        "method": "no_match",
    }
