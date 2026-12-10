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


