
import cv2

from config import (
    DEBUG_FOLDER,
    MAX_DEBUG_IMAGES,
    DEBUG_SAVE_INTERVAL
)


class DebugLogger:

    def __init__(self):

        DEBUG_FOLDER.mkdir(
            parents=True,
            exist_ok=True
        )

        self.image_count = 0
        self.last_save_time = 0

    def save_crop(self, crop, debug_id):

        import time

        current_time = time.time()

        if self.image_count >= MAX_DEBUG_IMAGES:
            return False

        if current_time - self.last_save_time < DEBUG_SAVE_INTERVAL:
            return False

        if crop is None or crop.size == 0:
            return False

        filename = DEBUG_FOLDER / f"plate_{debug_id:03d}.jpg"

        success = cv2.imwrite(str(filename), crop)

        if success:

            self.image_count += 1
            self.last_save_time = current_time

            print(f"Debug image saved: {filename}")

            return True

        return False

    def save_ocr_images(self, images, debug_id):

        for method, image in images:

            filename = (
                DEBUG_FOLDER /
                f"plate_{debug_id:03d}_{method}.jpg"
            )

            cv2.imwrite(str(filename), image)

    def get_image_count(self):

        return self.image_count

    def get_debug_folder(self):

        return str(DEBUG_FOLDER.resolve())
