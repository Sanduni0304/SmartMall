
from plate_parser import match_plate


class VehicleMatcher:

    @staticmethod
    def normalize_plate(text):

        if not text:
            return ""

        return "".join(
            character
            for character in str(text).upper()
            if character.isalnum()
        )

    @staticmethod
    def parse_vehicle_number(plate):

        normalized = VehicleMatcher.normalize_plate(plate)

        if len(normalized) < 3:

            return {
                "full_number": normalized,
                "prefix": "",
                "remaining": normalized
            }

        return {
            "full_number": normalized,
            "prefix": normalized[:2],
            "remaining": normalized[2:]
        }

    def match(self, reading, target_plate):

        detected_plate = reading.get("plate", "")

        candidates = reading.get("candidates", [])

        if not candidates and detected_plate:

            candidates = [{
                "plate": detected_plate,
                "method": reading.get("method", "fallback")
            }]

        for candidate in candidates:

            candidate_plate = candidate.get("plate", "")

            result = match_plate(
                candidate_plate,
                target_plate
            )

            print(
                "PLATE CHECK:",
                candidate_plate,
                "| Matched:",
                result["matched"],
                "| Method:",
                result["method"]
            )

            if result["matched"]:

                print("\nFULL VEHICLE NUMBER MATCHED!")
                print("Confirmed plate:", result["plate"])
                print("Matching method:", result["method"])

                return {
                    "matched": True,
                    "plate": result["plate"],
                    "method": result["method"]
                }

        return {
            "matched": False,
            "plate": "",
            "method": "none"
        }

    def check_partial_match(self, detected_plate, target_info):

        target_remaining = target_info["remaining"]

        if not detected_plate or not target_remaining:
            return False

        return (
            detected_plate == target_remaining
            or detected_plate.endswith(target_remaining)
        )
