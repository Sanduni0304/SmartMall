
from config import (
    CONFIDENCE,
    IOU_THRESHOLD,
    IMAGE_SIZE,
    CROP_PADDING_RATIO
)


class PlateDetector:

    def __init__(self, model, debug_logger):

        self.model = model
        self.debug_logger = debug_logger

        self.detection_id_counter = 0

    def detect(self, frame):

        detections = []

        results = self.model.predict(
            source=frame,
            conf=CONFIDENCE,
            iou=IOU_THRESHOLD,
            imgsz=IMAGE_SIZE,
            verbose=False
        )

        frame_height, frame_width = frame.shape[:2]

        for result in results:

            if result.boxes is None:
                continue

            for box in result.boxes:

                x1, y1, x2, y2 = map(
                    int,
                    box.xyxy[0].tolist()
                )

                confidence = float(box.conf[0])

                # Expand the box before clamping, so a tight
                # YOLO detection doesn't clip an edge character
                # (e.g. the first letter of a two-line plate).
                box_width = x2 - x1
                box_height = y2 - y1

                pad_x = int(box_width * CROP_PADDING_RATIO)
                pad_y = int(box_height * CROP_PADDING_RATIO)

                x1 -= pad_x
                x2 += pad_x

                y1 -= pad_y
                y2 += pad_y

                x1 = max(0, x1)
                y1 = max(0, y1)

                x2 = min(frame_width, x2)
                y2 = min(frame_height, y2)

                if x2 <= x1 or y2 <= y1:
                    continue

                crop = frame[y1:y2, x1:x2].copy()

                if crop.size == 0:
                    continue

                self.detection_id_counter += 1

                debug_id = self.detection_id_counter

                debug_saved = self.debug_logger.save_crop(
                    crop,
                    debug_id
                )

                detections.append({

                    "box": (x1, y1, x2, y2),

                    "crop": crop,

                    "confidence": confidence,

                    "debug_id": debug_id,

                    "debug_saved": debug_saved

                })

        return detections
