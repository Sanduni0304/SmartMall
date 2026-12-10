
import cv2
import time
import os
import sys

# Import your existing ANPR application
import app as anpr


# ==========================================
# CONFIGURATION
# ==========================================

CAMERA_INDEX = 1          # USB webcam
CONFIDENCE = 0.25
IOU_THRESHOLD = 0.50

# Avoid repeatedly displaying the same plate
DUPLICATE_COOLDOWN = 3

# Camera resolution
CAMERA_WIDTH = 1280
CAMERA_HEIGHT = 720


# ==========================================
# INITIALIZE ANPR
# ==========================================

def initialize_anpr():

    print("\n================================")
    print(" SMARTMALL LIVE ANPR SYSTEM")
    print("================================")

    print("\nLoading YOLOv8 model...")

    model = anpr.load_model()

    print("YOLOv8 model loaded successfully!")

    print("\nInitializing EasyOCR...")

    reader = anpr.easyocr.Reader(
        anpr.OCR_LANGUAGES,
        gpu=anpr.USE_GPU
    )

    print("EasyOCR initialized successfully!")

    return model, reader


# ==========================================
# CAMERA INITIALIZATION
# ==========================================

def initialize_camera():

    camera = cv2.VideoCapture(CAMERA_INDEX)

    if not camera.isOpened():
        raise RuntimeError(
            "USB webcam not detected. Check CAMERA_INDEX."
        )

    camera.set(cv2.CAP_PROP_FRAME_WIDTH, CAMERA_WIDTH)
    camera.set(cv2.CAP_PROP_FRAME_HEIGHT, CAMERA_HEIGHT)

    print("\nUSB webcam connected successfully!")

    return camera


# ==========================================
# PLATE DETECTION AND OCR
# ==========================================

def process_frame(frame, model, reader):

    results = model(
        frame,
        conf=CONFIDENCE,
        iou=IOU_THRESHOLD,
        verbose=False
    )

    detections = []

    for result in results:

        for box in result.boxes:

            # Get bounding box
            x1, y1, x2, y2 = map(
                int, box.xyxy[0].tolist()
            )

            confidence = float(box.conf[0])

            # Image dimensions
            height, width = frame.shape[:2]

            # Keep coordinates within image
            x1 = max(0, x1)
            y1 = max(0, y1)
            x2 = min(width, x2)
            y2 = min(height, y2)

            if x2 <= x1 or y2 <= y1:
                continue

            # Crop number plate
            cropped_plate = frame[y1:y2, x1:x2]

            if cropped_plate.size == 0:
                continue

            # Reuse your existing EasyOCR pipeline
            plate_number = anpr.read_plate_fast(
                cropped_plate,
                reader
            )

            detections.append({
                "number": plate_number,
                "confidence": confidence,
                "bbox": (x1, y1, x2, y2)
            })

    return detections


# ==========================================
# DRAW RESULTS
# ==========================================

def draw_results(frame, detections):

    for detection in detections:

        plate_number = detection["number"]
        confidence = detection["confidence"]

        x1, y1, x2, y2 = detection["bbox"]

        if plate_number != "UNKNOWN":
            color = (0, 255, 0)
        else:
            color = (0, 165, 255)

        # Draw bounding box
        cv2.rectangle(
            frame,
            (x1, y1),
            (x2, y2),
            color,
            3
        )

        # Display OCR result
        label = f"{plate_number} | {confidence:.2f}"

        cv2.putText(
            frame,
            label,
            (x1, max(y1 - 10, 25)),
            cv2.FONT_HERSHEY_SIMPLEX,
            0.7,
            color,
            2
        )

    return frame


# ==========================================
# PREVENT DUPLICATE PLATE OUTPUT
# ==========================================

def check_duplicate(plate_number, last_seen):

    if plate_number == "UNKNOWN":
        return False

    current_time = time.time()

    previous_time = last_seen.get(plate_number, 0)

    if current_time - previous_time >= DUPLICATE_COOLDOWN:

        last_seen[plate_number] = current_time

        return True

    return False


# ==========================================
# MAIN LIVE CAMERA APPLICATION
# ==========================================

def main():

    model, reader = initialize_anpr()

    camera = initialize_camera()

    last_seen = {}

    print("\n================================")
    print(" LIVE ANPR STARTED")
    print(" Press Q to stop")
    print("================================\n")

    try:

        while True:

            ret, frame = camera.read()

            if not ret:
                print("Unable to capture camera frame!")
                break

            # Detect plates and recognize text
            detections = process_frame(
                frame,
                model,
                reader
            )

            # Display detection results
            frame = draw_results(
                frame,
                detections
            )

            # Process recognized plates
            for detection in detections:

                plate_number = detection["number"]

                confidence = detection["confidence"]

                if check_duplicate(
                    plate_number,
                    last_seen
                ):

                    print("\n----------------------------")
                    print("VEHICLE NUMBER DETECTED")
                    print(f"Number: {plate_number}")
                    print(f"YOLO Confidence: {confidence:.2%}")
                    print("----------------------------")

            # Display camera
            cv2.imshow(
                "SmartMall - Live ANPR",
                frame
            )

            # Press Q to stop
            if cv2.waitKey(1) & 0xFF == ord("q"):
                break

    except KeyboardInterrupt:

        print("\nANPR stopped by user.")

    finally:

        camera.release()
        cv2.destroyAllWindows()

        print("\nCamera released successfully.")
        print("SmartMall ANPR stopped.")


# ==========================================
# APPLICATION ENTRY POINT
# ==========================================

if __name__ == "__main__":

    main()
