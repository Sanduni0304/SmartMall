import cv2

from config import CAMERA_ID, CAMERA_ZONE


class Visualizer:
    
    @staticmethod
    def calculate_iou(box_a, box_b):

        ax1, ay1, ax2, ay2 = box_a
        bx1, by1, bx2, by2 = box_b

        x1 = max(ax1, bx1)
        y1 = max(ay1, by1)
        x2 = min(ax2, bx2)
        y2 = min(ay2, by2)

        intersection = max(0, x2 - x1) * max(0, y2 - y1)

        area_a = (ax2 - ax1) * (ay2 - ay1)
        area_b = (bx2 - bx1) * (by2 - by1)

        union = area_a + area_b - intersection

        if union <= 0:
            return 0.0

        return intersection / union

    def draw_results(
        self,
        frame,
        detections,
        matched_boxes,
        target_plate,
        vehicle_found
    ):

        matched_boxes = set(matched_boxes)

        for detection in detections:

            x1, y1, x2, y2 = detection["box"]

            confidence = detection["confidence"]

            if any(
                    self.calculate_iou(detection["box"], matched_box) >= 0.5
                     for matched_box in matched_boxes
                    ):

                color = (0, 255, 0)
                label = "TARGET VEHICLE"

            else:

                color = (0, 165, 255)
                label = f"Plate {confidence:.2f}"

            cv2.rectangle(
                frame,
                (x1, y1),
                (x2, y2),
                color,
                2
            )

            cv2.putText(
                frame,
                label,
                (x1, max(y1 - 10, 20)),
                cv2.FONT_HERSHEY_SIMPLEX,
                0.6,
                color,
                2
            )

        if vehicle_found:

            status = "VEHICLE FOUND"
            color = (0, 150, 0)

        else:

            status = "SEARCHING..."
            color = (0, 120, 255)

        cv2.rectangle(
            frame,
            (10, 10),
            (550, 105),
            color,
            -1
        )

        cv2.putText(
            frame,
            f"Target: {target_plate}",
            (20, 35),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.65,
            (255, 255, 255),
            2
        )

        cv2.putText(
            frame,
            status,
            (20, 65),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.65,
            (255, 255, 255),
            2
        )

        cv2.putText(
            frame,
            f"Camera: {CAMERA_ID} | {CAMERA_ZONE}",
            (20, 92),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.45,
            (255, 255, 255),
            1
        )

        return frame

    def draw_not_found(self, frame, target_plate):
        """
        Draws an end-of-search banner shown when the vehicle was
        never confirmed during the session. Shown briefly on the
        last camera frame before the window closes.
        """

        cv2.rectangle(
            frame,
            (10, 10),
            (660, 140),
            (0, 0, 180),
            -1
        )

        cv2.putText(
            frame,
            f"Target: {target_plate}",
            (20, 35),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.65,
            (255, 255, 255),
            2
        )

        cv2.putText(
            frame,
            "VEHICLE NOT FOUND",
            (20, 65),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.65,
            (255, 255, 255),
            2
        )

        cv2.putText(
            frame,
            "Please try again, or check with the security",
            (20, 95),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.5,
            (255, 255, 255),
            1
        )

        cv2.putText(
            frame,
            "officer at the parking area.",
            (20, 120),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.5,
            (255, 255, 255),
            1
        )

        return frame

    @staticmethod
    def show(frame, window_name="SmartMall - Find My Car"):

        cv2.imshow(window_name, frame)

    @staticmethod
    def should_exit():

        return (cv2.waitKey(1) & 0xFF) == ord("q")

    @staticmethod
    def close():

        cv2.destroyAllWindows()