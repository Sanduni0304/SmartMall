
from src.plate_parser import (
    parse_plate,
    get_plate_candidates,
    match_plate,
)

target = "SP QL-9904"

print("\n--- TARGET PLATE ---")
print(parse_plate(target))

print("\n--- OCR CANDIDATES ---")
print(get_plate_candidates("QLSP9904"))

print("\n--- MATCH TESTS ---")

tests = [
    "SPQL9904",
    "QLSP9904",
    "QLSP9204",
    "QL9904SP",
    "CBO3286",
]

for ocr in tests:
    result = match_plate(ocr, target)

    print(
        f"OCR: {ocr:12} "
        f"Matched: {result['matched']} "
        f"Method: {result['method']}"
    )
