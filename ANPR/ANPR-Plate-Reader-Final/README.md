# ANPR Plate Reader

Fast & Accurate License Plate Recognition using YOLOv8 + EasyOCR

## Features

- Fast OCR (0.5-1 second per plate)
- Handles distant/blurry plates
- Auto-enlarge small plates
- Rotation correction for angled plates
- Professional Gradio web interface

## Installation

```bash
git clone https://github.com/YOUR_USERNAME/ANPR-Plate-Reader.git
cd ANPR-Plate-Reader
pip install -r requirements.txt
python src/app.py
```

## Usage

1. Upload vehicle image
2. Set confidence (0.15-0.25 for distant plates)
3. Enable Auto-enlarge
4. Click Detect

## License

MIT License


## Data set 

import kagglehub


path = kagglehub.dataset_download("fareselmenshawii/license-plate-dataset")

print("Path to dataset files:", path)

## DATA SET TRIAN

from google.colab import drive
import os
import shutil

print("Step 1: Connecting to Google Drive...")
drive.mount('/content/drive')


print("\nStep 2: Installing libraries...")
!pip install ultralytics kagglehub -q

import kagglehub
from ultralytics import YOLO


print("\nStep 3: Downloading dataset...")
path = kagglehub.dataset_download("fareselmenshawii/license-plate-dataset")


print("\nStep 4: Building custom_data.yaml...")
yaml_file_path = "custom_data.yaml"
yaml_content = f"""
train: {path}/images
val: {path}/images

nc: 1
names: ['license_plate']
"""
with open(yaml_file_path, "w") as f:
    f.write(yaml_content)


print("\nStep 5: Starting GPU Training (20 Epochs)...")
model = YOLO('yolov8n.pt')
results = model.train(data='custom_data.yaml', epochs=20, imgsz=640)


print("\nStep 6: Saving 'best.pt' permanently to your Google Drive...")


drive_folder = '/content/drive/MyDrive/PlateReader_Project'
os.makedirs(drive_folder, exist_ok=True)


source_model = 'runs/detect/train/weights/best.pt'
destination = os.path.join(drive_folder, 'best.pt')

try:
    shutil.copy(source_model, destination)
    print("\n" + "="*50)
    print(f" SUCCESS! Your AI brain is permanently saved at:")
    print(f" {destination}")
    print("="*50)
except Exception as e:
    print(f"\nOops! Couldn't copy the file automatically. Error: {e}")
    print("Check the 'runs/detect/' folder on the left to see if it saved under 'train2' instead!")



##after trained

20 epochs completed in 1.116 hours.
Optimizer stripped from /content/runs/detect/train/weights/last.pt, 6.2MB
Optimizer stripped from /content/runs/detect/train/weights/best.pt, 6.2MB

Validating /content/runs/detect/train/weights/best.pt...
Ultralytics 8.4.24 🚀 Python-3.12.12 torch-2.10.0+cu128 CUDA:0 (Tesla T4, 14913MiB)
Model summary (fused): 73 layers, 3,005,843 parameters, 0 gradients, 8.1 GFLOPs
                 Class     Images  Instances      Box(P          R      mAP50  mAP50-95): 100% ━━━━━━━━━━━━ 168/168 2.4it/s 1:09
                   all       5368       7852      0.877      0.841      0.885      0.507
Speed: 0.2ms preprocess, 2.0ms inference, 0.0ms loss, 2.4ms postprocess per image
Results saved to /content/runs/detect/train

Step 6: Saving 'best.pt' permanently to your Google Drive...







## install Ultralytics

!pip install ultralytics kagglehub opencv-python matplotlib scikit-image easyocr -q




from google.colab import drive
import os, shutil, kagglehub
from ultralytics import YOLO
import cv2
import numpy as np
import matplotlib.pyplot as plt
from skimage.restoration import unsupervised_wiener
import easyocr


drive.mount('/content/drive')


path = kagglehub.dataset_download("fareselmenshawii/license-plate-dataset")
print(" Dataset path:", path)


yaml_path = "custom_data.yaml"
with open(yaml_path, "w") as f:
    f.write(f"""
train: {path}/images
val: {path}/images
nc: 1
names: ['license_plate']
""")
print("custom_data.yaml created")

# ====================================================================================================================

# SmartMall — Find My Car (ANPR Plate Reader)

Automatic Number Plate Recognition (ANPR) module for SmartMall's **Find My
Car** feature. Point a camera at parked vehicles, enter the registration
number you're looking for, and the system searches the live feed, reads
plates in real time, and highlights the matching vehicle on screen.

## How it works

```
Camera frame
     │
     ▼
YOLO detector (detector.py)        → finds plate bounding boxes
     │
     ▼
OCR engine (ocr_engine.py)         → reads text from each plate crop,
                                      using 3 preprocessing methods
                                      (original / enhanced / binary)
     │
     ▼
Plate matcher (plate_parser.py,    → compares OCR reading against the
vehicle_matcher.py)                  target plate (exact, then fuzzy)
     │
     ▼
Match tracker (tracking.py)        → requires several consistent matches
                                      across frames before confirming
     │
     ▼
Visualizer (visualizer.py)         → draws boxes + "VEHICLE FOUND" banner
```

The pipeline runs on a background thread per OCR batch (via
`ThreadPoolExecutor`) so the camera feed doesn't freeze while OCR is
processing.

## Project structure

| File | Responsibility |
|---|---|
| `live_camera.py` | Entry point — camera loop, OCR scheduling, match voting, display |
| `camera.py` | USB camera connection/read/release |
| `config.py` | All tunable settings (see below) |
| `detector.py` | YOLO plate detection + padded cropping |
| `ocr_engine.py` | EasyOCR reading across 3 image variants, row arrangement |
| `plate_parser.py` | Plate normalization, candidate generation, exact + fuzzy matching |
| `vehicle_matcher.py` | Wraps `plate_parser` for the main loop; partial-match check |
| `tracking.py` | `MatchTracker` — sliding-window vote confirmation |
| `visualizer.py` | Draws bounding boxes, labels, and status banner |
| `debug_logger.py` | Saves debug crops/images for inspection |
| `app.py` | Model loading, image enhancement, fallback OCR helpers |

## Setup

```bash
# from the ANPR-Plate-Reader-Final/ directory
python -m venv .venv
.venv\Scripts\activate          # Windows
pip install -r requirements.txt
```

Make sure a trained YOLO plate-detection model is at the path configured
in `config.py` (`MODEL_PATH`, default `models/best.pt`).

## Running it

```bash
python src/live_camera.py
```

You'll be prompted for the vehicle's registration number:

```
Enter vehicle number to search: SP ND-4957
```

Spaces/dashes are stripped automatically — only the alphanumeric
characters are compared. Press **Q** in the camera window to stop
searching.

## Configuration (`config.py`)

| Setting | Meaning |
|---|---|
| `CAMERA_INDEX` | Which camera device to open |
| `CONFIDENCE`, `IOU_THRESHOLD`, `IMAGE_SIZE` | YOLO detection thresholds |
| `CROP_PADDING_RATIO` | Expands each detected plate box by this fraction (per side) before cropping, so OCR isn't fed a tightly-clipped plate that cuts off an edge character |
| `OCR_INTERVAL` | Minimum seconds between OCR batches |
| `OCR_ALLOWLIST` | Characters EasyOCR is allowed to output (A-Z, 0-9) |
| `VOTE_WINDOW` / `REQUIRED_MATCHES` | A vehicle is confirmed "found" once `REQUIRED_MATCHES` out of the last `VOTE_WINDOW` OCR batches matched the target |
| `CAMERA_ID`, `CAMERA_ZONE` | Labels shown on screen / in logs |

## Matching logic

Each OCR reading is normalized (uppercase, alphanumeric only) and checked
against the target plate in this order:

1. **Exact match** — normalized strings are identical.
2. **Reversed-letter-pair correction** — for 8-character plates following
   the province-code pattern (e.g. OCR reads `QLSP9904` but the correct
   order is `SPQL9904`), only applied when the rearranged prefix is a
   known Sri Lankan province code.
3. **Fuzzy match** — if neither exact check passes, the candidate with
   the smallest Levenshtein edit distance to the target is accepted if
   that distance is within `max_distance` (default 2). This covers
   common OCR noise: a dropped/added/misread character.

A single fuzzy match on one frame is **not** enough to confirm a
vehicle — `MatchTracker` requires `REQUIRED_MATCHES` matching frames
within the last `VOTE_WINDOW` frames before "VEHICLE FOUND" is shown.
This is what keeps a stray fuzzy hit from confirming the wrong car.

## Known limitations

- **OCR can drop or misread characters**, especially at the edges of a
  plate or in poor lighting. `CROP_PADDING_RATIO` reduces (but doesn't
  eliminate) edge-clipping; the fuzzy matcher absorbs the rest.
- **Two-line plates** (province/series on top, number below) are
  supported via row arrangement in `ocr_engine.py`, but very close or
  overlapping rows can still be merged incorrectly.
- **Exact-length fuzzy matches are currently allowed to differ in
  length** (e.g. a correct plate with one extra trailing OCR artifact
  can still match at distance 1). Worth tightening if false positives
  show up with two similarly-numbered plates in frame.
- Single camera, single target plate per run — no multi-vehicle search
  queue yet.

## Debugging

Set the debug interval/count in `config.py` (`DEBUG_SAVE_INTERVAL`,
`MAX_DEBUG_IMAGES`). Saved crops and per-method OCR input images land in
the folder configured by `DEBUG_FOLDER`, printed at startup. Use these to
see exactly what EasyOCR was fed when a reading looks wrong.


