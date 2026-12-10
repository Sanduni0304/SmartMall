
import cv2
from ultralytics import YOLO

# Load your trained ANPR model
model = YOLO(
    "ANPR-Plate-Reader-Final/models/best.pt"
)

# Connect to USB webcam
camera = cv2.VideoCapture(1)

if not camera.isOpened():
    print("USB webcam not detected!")
    exit()

print("SmartMall ANPR camera started!")

while True:
    ret, frame = camera.read()

    if not ret:
        print("Camera frame failed!")
        break

    # Detect number plates
    results = model(frame, conf=0.40)

    # Draw detection results
    annotated_frame = results[0].plot()

    cv2.imshow(
        "SmartMall - Live ANPR Detection",
        annotated_frame
    )

    if cv2.waitKey(1) & 0xFF == ord("q"):
        break

camera.release()
cv2.destroyAllWindows()
