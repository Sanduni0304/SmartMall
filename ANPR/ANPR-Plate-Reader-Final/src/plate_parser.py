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


# --------------------------------------
# OCR CONFUSABLE CHARACTERS
# --------------------------------------
#
# These pairs look visually similar and are the ones OCR
# genuinely tends to mix up (0/O, 1/I, 5/S, 8/B, 2/Z, 6/G).
#
# IMPORTANT: this is intentionally NOT the same as "any two
# characters that differ". A registration number's digits are
# what make a vehicle unique - a real digit difference (e.g.
# 3286 vs 3287) means a DIFFERENT vehicle, not an OCR mistake,
# even though it is only "1 edit away". Confusable matching
# only forgives swaps between characters that actually look
# alike, so a genuinely different plate is never accepted.
CONFUSABLE_PAIRS = {
    frozenset({"0", "O"}),
    frozenset({"1", "I"}),
    frozenset({"5", "S"}),
    frozenset({"8", "B"}),
    frozenset({"2", "Z"}),
    frozenset({"6", "G"}),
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


def _is_confusable(char_a: str, char_b: str) -> bool:
    """
    True if char_a and char_b are the same character, or a
    known visually-confusable OCR pair (0/O, 1/I, 5/S, 8/B,
    2/Z, 6/G). False for any other difference - including any
    digit-vs-different-digit mismatch, since that represents a
    different vehicle, not an OCR mistake.
    """

    if char_a == char_b:
        return True

    return frozenset({char_a, char_b}) in CONFUSABLE_PAIRS


def confusable_match(candidate: str, target: str, max_substitutions: int = 1):
    """
    Compare two SAME-LENGTH strings character by character.

    Returns (True, substitution_count) only if every differing
    position is a known OCR-confusable pair, and the number of
    such differences is within max_substitutions. Returns
    (False, 0) for any length mismatch, or if any differing
    position is NOT a recognized look-alike pair (this is what
    protects against matching a genuinely different plate).
    """

    if len(candidate) != len(target):
        return False, 0

    substitutions = 0

    for char_a, char_b in zip(candidate, target):

        if char_a == char_b:
            continue

        if not _is_confusable(char_a, char_b):
            return False, 0

        substitutions += 1

        if substitutions > max_substitutions:
            return False, 0

    return substitutions > 0, substitutions


def match_plate(ocr_text: str, target_plate: str, max_substitutions: int = 1):
    """
    Compare the normalized OCR registration against the
    customer-entered registration, as a single flat string
    (no row structure available).

    Tries an exact match first (including the known
    reversed-letter-pair correction). If nothing matches
    exactly, falls back to confusable-character matching: the
    OCR reading is accepted only if it is the SAME LENGTH as
    the target and differs only in positions where the two
    characters are visually confusable OCR look-alikes (see
    CONFUSABLE_PAIRS), up to max_substitutions differences.

    This deliberately does NOT use generic edit distance.
    Registration digits identify a specific vehicle - a plate
    that is "close" in edit-distance terms (e.g. 3286 vs 3287)
    is a DIFFERENT vehicle, not an OCR mistake, and must never
    be accepted as a match. Only genuine look-alike character
    confusions are forgiven.

    Prefer match_plate_from_rows() when row data is available -
    it can additionally recover cases where an OCR artifact
    lands on the letters row only (see that function's
    docstring), which this flat-string version cannot.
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
    # CONFUSABLE-CHARACTER FALLBACK
    # --------------------------------------

    best_candidate = None
    best_substitutions = max_substitutions + 1

    for candidate in candidates:

        matched, substitutions = confusable_match(
            candidate["plate"],
            target,
            max_substitutions
        )

        if matched and substitutions < best_substitutions:
            best_candidate = candidate
            best_substitutions = substitutions

    if best_candidate is not None:
        return {
            "matched": True,
            "plate": target,
            "method": f"confusable_match_{best_substitutions}",
        }

    return {
        "matched": False,
        "plate": None,
        "method": "no_match",
    }


def _strip_one_and_compare(longer: str, shorter: str) -> bool:
    """
    `longer` is exactly one character longer than `shorter`.
    Try removing each single character from `longer` in turn
    and check whether what remains matches `shorter` exactly
    or by a single confusable substitution. Used only for the
    letters/prefix portion of a plate - never for digits.
    """

    if len(longer) != len(shorter) + 1:
        return False

    for i in range(len(longer)):

        trimmed = longer[:i] + longer[i + 1:]

        if trimmed == shorter:
            return True

        matched, _ = confusable_match(trimmed, shorter, max_substitutions=1)

        if matched:
            return True

    return False


def prefix_matches(prefix: str, target_letters: str, max_substitutions: int = 1) -> bool:
    """
    Tolerant comparison for the LETTERS portion of a plate only
    (province/series code). Allows:
      - an exact match,
      - confusable-character substitutions at equal length,
      - one extra/missing character (common when a stray OCR
        artifact lands on the letters row instead of the
        digits row - see match_plate_from_rows).

    Never used for digits - see match_plate_from_rows.
    """

    if prefix == target_letters:
        return True

    if len(prefix) == len(target_letters):
        matched, _ = confusable_match(prefix, target_letters, max_substitutions)
        return matched

    if len(prefix) == len(target_letters) + 1:
        return _strip_one_and_compare(prefix, target_letters)

    if len(target_letters) == len(prefix) + 1:
        return _strip_one_and_compare(target_letters, prefix)

    return False


def match_plate_from_rows(rows, target_plate: str, max_substitutions: int = 1):
    """
    Preferred matching entry point when OCR row structure is
    available (reading["rows"] / candidate["rows"]).

    Splits the TARGET plate into its letters prefix and trailing
    digits (e.g. "SPND4957" -> "SPND", "4957"). If that split
    succeeds and the OCR's LAST row is purely digits, that last
    row must match the target's digits EXACTLY - no tolerance at
    all, since the digits are what make the vehicle unique and a
    real digit difference is always a different vehicle.

    Only the remaining row(s) (the letters/prefix portion) are
    compared tolerantly via prefix_matches(), which is what
    recovers real-world OCR noise like:
        target:  SPND | 4957
        OCR:     SPND5 | 4957   <- stray "5" on the letters row,
                                   digits row ("4957") still exact
    without ever accepting a genuinely different plate.

    Falls back to match_plate() on the flattened rows when the
    target doesn't cleanly split into letters+digits, or the
    last row isn't a clean digit match.
    """

    target = normalize_plate(target_plate)

    if not target:
        return {
            "matched": False,
            "plate": None,
            "method": "invalid_target",
        }

    normalized_rows = [
        normalize_plate(row) for row in (rows or []) if normalize_plate(row)
    ]

    flattened = "".join(normalized_rows)

    split = re.fullmatch(r"([A-Z]+)([0-9]+)", target)

    if split and normalized_rows:

        target_letters, target_digits = split.group(1), split.group(2)

        last_row = normalized_rows[-1]

        if last_row.isdigit() and last_row == target_digits:

            prefix = "".join(normalized_rows[:-1])

            if prefix_matches(prefix, target_letters, max_substitutions):

                return {
                    "matched": True,
                    "plate": target,
                    "method": "row_aware_digit_exact",
                }

    # Fall back to flat-string exact / confusable matching.
    return match_plate(flattened, target_plate, max_substitutions)