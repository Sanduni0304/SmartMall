
from pathlib import Path

# ==========================================
# PROJECT PATHS
# ==========================================

PROJECT_ROOT = Path(__file__).resolve().parent.parent

MODEL_PATH = PROJECT_ROOT / "models" / "best.pt"

DEBUG_FOLDER = PROJECT_ROOT / "debug_plates"


# ==========================================
# CAMERA SETTINGS
# ==========================================

CAMERA_INDEX = 1

CAMERA_WIDTH = 640
CAMERA_HEIGHT = 480

CAMERA_BUFFER_SIZE = 1


# ==========================================
# YOLO SETTINGS
# ==========================================

CONFIDENCE = 0.25

IOU_THRESHOLD = 0.50

IMAGE_SIZE = 640


# ==========================================
# PLATE CROP SETTINGS
# ==========================================

# Expand each detected plate box by this fraction (per side)
# before cropping, so a tight YOLO box doesn't clip the first
# or last character before OCR ever sees it.
CROP_PADDING_RATIO = 0.12


# ==========================================
# OCR SETTINGS
# ==========================================

OCR_INTERVAL = 0.3

OCR_ALLOWLIST = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"


# ==========================================
# VEHICLE MATCHING SETTINGS
# ==========================================

VOTE_WINDOW = 5

REQUIRED_MATCHES = 3


# ==========================================
# DEBUG SETTINGS
# ==========================================

MAX_DEBUG_IMAGES = 10
DEBUG_SAVE_INTERVAL = 2.0


# ==========================================
# CAMERA / PARKING ZONE
# ==========================================

CAMERA_ID = "CAM-001"

CAMERA_ZONE = "Ground Floor - Zone A"
