import time

import cv2

from concurrent.futures import ThreadPoolExecutor

import app as anpr

from camera import Camera
from config import (
    CAMERA_ID,
    CAMERA_ZONE,
    OCR_INTERVAL,
    REQUIRED_MATCHES,
    VOTE_WINDOW
)
from debug_logger import DebugLogger
from detector import PlateDetector
from ocr_engine import OCREngine
from vehicle_matcher import VehicleMatcher
from tracking import MatchTracker
from visualizer import Visualizer


# ==========================================
# INITIALIZE ANPR
# ==========================================

def initialize_anpr():

    print("\nLoading YOLO model...")

    model = anpr.load_model()

    print("YOLO model loaded!")

    print("\nLoading EasyOCR...")

    reader = anpr.easyocr.Reader(
        anpr.OCR_LANGUAGES,
        gpu=anpr.USE_GPU
    )

    print("EasyOCR loaded!")

    return model, reader


# ==========================================
# PROCESS DETECTED PLATES
# ==========================================

def process_detected_plates(detections, ocr_engine):

    readings = []

    for detection in detections:

        result = ocr_engine.read_plate(
            detection["crop"],
            detection["debug_id"],
            detection["debug_saved"]
        )

        readings.append({

            "box": detection["box"],

            **result

        })

    return readings


# ==========================================
# DISPLAY OCR INFORMATION
# ==========================================

def print_ocr_result(reading):

    if not reading["plate"]:
        return

    print("\n------------------------------")

    print("OCR RAW:", reading["raw"])

    print("OCR RESULT:", reading["plate"])

    print("OCR ROWS:", reading["rows"])

    print(
        "OCR CONFIDENCE:",
        round(reading["confidence"], 3)
    )

    print("OCR METHOD:", reading["method"])

    for candidate in reading["candidates"]:

        print(
            "  Candidate:",
            candidate["plate"],
            "| Rows:",
            candidate["rows"],
            "| Confidence:",
            round(candidate["confidence"], 3),
            "| Method:",
            candidate["method"]
        )


# ==========================================
# MAIN SEARCH APPLICATION
# ==========================================

def main():

    entered_plate = input(
        "\nEnter vehicle number to search: "
    )

    matcher = VehicleMatcher()

    target_plate = matcher.normalize_plate(entered_plate)

    if not target_plate:
        print("Invalid vehicle number.")
        return

    target_info = matcher.parse_vehicle_number(target_plate)

    print("\nVehicle search started.")
    print("Full registration:", target_plate)
    print("Matching: COMPLETE REGISTRATION")

    print("\nPlate layout support:")
    print("Single-line: Left to right")
    print("Two-line: Top row followed by bottom row")

    # --------------------------------------
    # INITIALIZE COMPONENTS
    # --------------------------------------

    print("\nInitializing ANPR components...")

    model, reader = initialize_anpr()

    debug_logger = DebugLogger()

    camera = Camera()

    detector = PlateDetector(
        model,
        debug_logger
    )

    ocr_engine = OCREngine(
        reader,
        debug_logger
    )

    tracker = MatchTracker()

    visualizer = Visualizer()

    executor = ThreadPoolExecutor(
        max_workers=1
    )

    camera_started = False

    ocr_future = None

    last_ocr_time = 0

    vehicle_found = False

    # Stays True for the rest of the session once the vehicle
    # has been confirmed even once, so a later vote drop can't
    # make the end-of-search "not found" message show up
    # after it was actually found.
    vehicle_ever_found = False

    # Last frame drawn, kept so a "not found" banner can be
    # shown on it if the search ends without a confirmed match.
    last_frame = None

    match_message_printed = False

    # Matched bounding boxes from the completed OCR batch.
    matched_boxes = set()

    print("\n===================================")
    print(" SMARTMALL FIND MY CAR")
    print("===================================")

    print("Target:", target_plate)

    print("Camera:", CAMERA_ID)

    print("Zone:", CAMERA_ZONE)

    print("Matching: COMPLETE REGISTRATION")

    print(
        "Match confirmation:",
        REQUIRED_MATCHES,
        "of",
        VOTE_WINDOW
    )

    print(
        "\nDebug folder:",
        debug_logger.get_debug_folder()
    )

    print("\nPress Q to stop searching.\n")

    try:

        camera.start()

        camera_started = True

        # ==================================
        # MAIN CAMERA LOOP
        # ==================================

        while True:

            success, frame = camera.read()

            if not success:

                print(
                    "Camera frame unavailable. Retrying..."
                )

                time.sleep(0.1)

                continue

            current_time = time.time()

            # ----------------------------------
            # YOLO DETECTION
            # ----------------------------------

            detections = detector.detect(frame)

            # ----------------------------------
            # PROCESS COMPLETED OCR
            # ----------------------------------

            if (
                ocr_future is not None
                and ocr_future.done()
            ):

                try:

                    readings = ocr_future.result()

                    batch_matched = False

                    matched_boxes = set()

                    for reading in readings:

                        print_ocr_result(reading)

                        detected_plate = reading["plate"]

                        if not detected_plate:
                            continue

                        match_result = matcher.match(
                            reading,
                            target_plate
                        )

                        if match_result["matched"]:

                            batch_matched = True

                            matched_boxes.add(
                                reading["box"]
                            )

                        elif matcher.check_partial_match(
                            detected_plate,
                            target_info
                        ):

                            print(
                                "Partial match only - not confirmed."
                            )

                        else:

                            print(
                                "Not an exact vehicle match."
                            )

                    # One vote per completed OCR batch.
                    vote_result = tracker.add_vote(
                        batch_matched
                    )

                    vehicle_found = vote_result["vehicle_found"]

                    print(
                        f"Match votes: "
                        f"{vote_result['match_count']}/"
                        f"{vote_result['vote_window']}"
                    )

                    # ----------------------------------
                    # VEHICLE CONFIRMATION
                    # ----------------------------------

                    if (
                        vehicle_found
                        and not match_message_printed
                    ):

                        print("\n==============================")
                        print(" VEHICLE FOUND!")
                        print("==============================")

                        print("Number:", target_plate)

                        print("Camera:", CAMERA_ID)

                        print("Zone:", CAMERA_ZONE)

                        print("==============================\n")

                        match_message_printed = True
                        vehicle_ever_found = True

                    if not vehicle_found:

                        match_message_printed = False

                except Exception as error:

                    print(
                        "OCR processing error:",
                        error
                    )

                finally:

                    ocr_future = None

            # ----------------------------------
            # START NEW OCR BATCH
            # ----------------------------------

            if (
                detections
                and ocr_future is None
                and current_time - last_ocr_time >= OCR_INTERVAL
            ):

                detection_copies = []

                for detection in detections:

                    detection_copies.append({

                        "crop": detection["crop"].copy(),

                        "box": detection["box"],

                        "debug_id": detection["debug_id"],

                        "debug_saved": detection["debug_saved"]

                    })

                ocr_future = executor.submit(
                    process_detected_plates,
                    detection_copies,
                    ocr_engine
                )

                last_ocr_time = current_time

            # ----------------------------------
            # DRAW RESULTS
            # ----------------------------------

            frame = visualizer.draw_results(
                frame,
                detections,
                matched_boxes,
                target_plate,
                vehicle_found
            )

            last_frame = frame

            visualizer.show(frame)

            # ----------------------------------
            # EXIT
            # ----------------------------------

            if visualizer.should_exit():

                break

    except KeyboardInterrupt:

        print("\nSearch interrupted by user.")

    except Exception as error:

        print("\nApplication error:", error)

        raise

    finally:

        print("\nStopping vehicle search...")

        # ----------------------------------
        # VEHICLE NOT FOUND
        # ----------------------------------

        if not vehicle_ever_found:

            print("\n==============================")
            print(" VEHICLE NOT FOUND")
            print("==============================")

            print("Sorry, we could not find your vehicle.")
            print("Please try again, or go to the parking")
            print("area and check with the security officer.")

            print("==============================\n")

            if last_frame is not None:

                not_found_frame = visualizer.draw_not_found(
                    last_frame,
                    target_plate
                )

                visualizer.show(not_found_frame)

                cv2.waitKey(3000)

        # Stop camera first.
        if camera_started:
            camera.release()

        visualizer.close()

        # Wait for any active OCR task to finish safely.
        executor.shutdown(
            wait=True,
            cancel_futures=True
        )

        print("Search stopped.")

        print(
            "Debug images saved:",
            debug_logger.get_image_count()
        )

        print(
            "Debug folder:",
            debug_logger.get_debug_folder()
        )


# ==========================================
# RUN APPLICATION
# ==========================================

if __name__ == "__main__":

    main()