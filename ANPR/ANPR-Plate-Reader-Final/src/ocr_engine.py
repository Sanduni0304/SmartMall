
import cv2
import statistics

import app as anpr

from config import OCR_ALLOWLIST
from debug_logger import DebugLogger


class OCREngine:

    def __init__(self, reader, debug_logger=None):

        self.reader = reader

        self.debug_logger = (
            debug_logger or DebugLogger()
        )

    @staticmethod
    def normalize_plate(text):

        if not text:
            return ""

        return "".join(
            character
            for character in str(text).upper()
            if character.isalnum()
        )

    def prepare_images(self, crop):

        enhanced, binary, scale = anpr.enhance_plate_fast(
            crop
        )

        original = cv2.copyMakeBorder(
            crop,
            20, 20, 30, 30,
            cv2.BORDER_CONSTANT,
            value=(255, 255, 255)
        )

        enlarged = cv2.resize(
            original,
            None,
            fx=2,
            fy=2,
            interpolation=cv2.INTER_CUBIC
        )

        enhanced_padded = cv2.copyMakeBorder(
            enhanced,
            20, 20, 30, 30,
            cv2.BORDER_CONSTANT,
            value=255
        )

        binary_padded = cv2.copyMakeBorder(
            binary,
            20, 20, 30, 30,
            cv2.BORDER_CONSTANT,
            value=255
        )

        return [
            ("original", enlarged),
            ("enhanced", enhanced_padded),
            ("binary", binary_padded)
        ]

    def arrange_rows(self, results):

        entries = []

        for result in results:

            if len(result) < 3:
                continue

            bbox, text, confidence = result

            if not text:
                continue

            xs = [point[0] for point in bbox]
            ys = [point[1] for point in bbox]

            center_x = sum(xs) / len(xs)
            center_y = sum(ys) / len(ys)

            box_height = max(ys) - min(ys)

            entries.append({

                "text": text,
                "x": center_x,
                "y": center_y,
                "height": max(box_height, 1),
                "confidence": float(confidence)

            })

        if not entries:
            return []

        median_height = statistics.median(
            item["height"] for item in entries
        )

        row_tolerance = max(
            8,
            median_height * 0.65
        )

        entries.sort(
            key=lambda item: (item["y"], item["x"])
        )

        rows = []

        for entry in entries:

            matched_row = None

            for row in rows:

                row_center = sum(
                    item["y"] for item in row
                ) / len(row)

                if abs(entry["y"] - row_center) <= row_tolerance:

                    matched_row = row
                    break

            if matched_row is None:
                rows.append([entry])
            else:
                matched_row.append(entry)

        rows.sort(
            key=lambda row: sum(
                item["y"] for item in row
            ) / len(row)
        )

        arranged_rows = []

        for row in rows:

            row.sort(key=lambda item: item["x"])

            row_text = "".join(
                item["text"] for item in row
            )

            row_text = self.normalize_plate(row_text)

            if row_text:

                arranged_rows.append({

                    "text": row_text,

                    "confidence": sum(
                        item["confidence"] for item in row
                    ) / len(row)

                })

        return arranged_rows

    def read_image(self, image, method):

        results = self.reader.readtext(
            image,
            detail=1,
            paragraph=False,
            min_size=5,
            allowlist=OCR_ALLOWLIST
        )

        rows = self.arrange_rows(results)

        if not rows:
            return None

        normalized = "".join(
            row["text"] for row in rows
        )

        if not normalized:
            return None

        raw_text = " | ".join(
            row["text"] for row in rows
        )

        confidence = sum(
            row["confidence"] for row in rows
        ) / len(rows)

        return {

            "plate": normalized,
            "raw": raw_text,
            "confidence": confidence,
            "method": method,
            "rows": [row["text"] for row in rows]

        }

    def read_plate(self, crop, debug_id, debug_saved=False):

        try:

            images = self.prepare_images(crop)

            if debug_saved:

                self.debug_logger.save_ocr_images(
                    images,
                    debug_id
                )

            all_candidates = []

            for method, image in images:

                candidate = self.read_image(
                    image,
                    method
                )

                if candidate:
                    all_candidates.append(candidate)

            if not all_candidates:

                fallback = anpr.read_plate_fast(
                    crop,
                    self.reader
                )

                if isinstance(fallback, tuple):
                    fallback = fallback[0]

                fallback = self.normalize_plate(fallback)

                if fallback:

                    return {

                        "plate": fallback,
                        "raw": str(fallback),
                        "confidence": 0.0,
                        "method": "original-fallback",
                        "rows": [],
                        "candidates": []

                    }

                return self.empty_result()

            best = max(
                all_candidates,
                key=lambda item: (
                    item["confidence"],
                    len(item["plate"])
                )
            )

            return {

                **best,
                "candidates": all_candidates

            }

        except Exception as error:

            print("OCR error:", error)

            return self.empty_result()

    @staticmethod
    def empty_result():

        return {

            "plate": "",
            "raw": "",
            "confidence": 0.0,
            "method": "none",
            "rows": [],
            "candidates": []

        }
