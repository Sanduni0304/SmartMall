
import cv2

camera = cv2.VideoCapture(1)

if not camera.isOpened():
    print("Camera not detected!")
    exit()

print("Camera connected successfully!")

while True:
    ret, frame = camera.read()

    if not ret:
        print("Failed to capture frame")
        break

    cv2.imshow("SmartMall ANPR Camera Test", frame)

    if cv2.waitKey(1) & 0xFF == ord('q'):
        break

camera.release()
cv2.destroyAllWindows()
