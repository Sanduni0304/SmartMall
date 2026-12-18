
import cv2

from config import (
    CAMERA_INDEX,
    CAMERA_WIDTH,
    CAMERA_HEIGHT,
    CAMERA_BUFFER_SIZE
)


class Camera:

    def __init__(self):
        self.capture = None

    def start(self):

        print("\nConnecting to USB camera...")

        self.capture = cv2.VideoCapture(
            CAMERA_INDEX,
            cv2.CAP_DSHOW
        )

        if not self.capture.isOpened():

            self.capture.release()
            self.capture = None

            raise RuntimeError(
                "Cannot open USB camera. Check CAMERA_INDEX."
            )

        self.capture.set(
            cv2.CAP_PROP_FRAME_WIDTH,
            CAMERA_WIDTH
        )

        self.capture.set(
            cv2.CAP_PROP_FRAME_HEIGHT,
            CAMERA_HEIGHT
        )

        self.capture.set(
            cv2.CAP_PROP_BUFFERSIZE,
            CAMERA_BUFFER_SIZE
        )

        print("Camera connected!")

        return self

    def read(self):

        if self.capture is None:
            return False, None

        return self.capture.read()

    def release(self):

        if self.capture is not None:

            self.capture.release()
            self.capture = None

            print("Camera released.")
