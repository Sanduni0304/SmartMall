# ANPR Plate Reader - Final Version
import cv2
import numpy as np
import os
import re
from ultralytics import YOLO
import easyocr
import gradio as gr

MODEL_PATH = 'models/best.pt'
OCR_LANGUAGES = ['en']
USE_GPU = False

def load_model():
    if not os.path.exists(MODEL_PATH):
        raise FileNotFoundError('Model not found')
    return YOLO(MODEL_PATH)

def pre_enhance_image(img):
    lab = cv2.cvtColor(img, cv2.COLOR_BGR2LAB)
    l, a, b = cv2.split(lab)
    clahe = cv2.createCLAHE(clipLimit=5.0, tileGridSize=(32,32))
    cl = clahe.apply(l)
    enhanced_lab = cv2.merge((cl, a, b))
    enhanced = cv2.cvtColor(enhanced_lab, cv2.COLOR_LAB2BGR)
    kernel = np.array([[-1,-1,-1], [-1,9,-1], [-1,-1,-1]])
    sharpened = cv2.filter2D(enhanced, -1, kernel)
    return sharpened

def enhance_plate_fast(cropped):
    if len(cropped.shape) == 3:
        gray = cv2.cvtColor(cropped, cv2.COLOR_BGR2GRAY)
    else:
        gray = cropped.copy()
    h, w = gray.shape[:2]
    scale = max(3.0, 150/w)
    enlarged = cv2.resize(gray, (0, 0), fx=scale, fy=scale, interpolation=cv2.INTER_CUBIC)
    denoised = cv2.fastNlMeansDenoising(enlarged, h=10)
    clahe = cv2.createCLAHE(clipLimit=3.0, tileGridSize=(8,8))
    enhanced = clahe.apply(denoised)
    kernel = np.array([[-1,-1,-1], [-1,9,-1], [-1,-1,-1]])
    sharpened = cv2.filter2D(enhanced, -1, kernel)
    _, binary = cv2.threshold(sharpened, 0, 255, cv2.THRESH_BINARY + cv2.THRESH_OTSU)
    return sharpened, binary, scale

def rotate_image(image, angle):
    image_center = tuple(np.array(image.shape[1::-1]) / 2.0)
    rot_mat = cv2.getRotationMatrix2D(image_center, -angle, 1.0)
    result = cv2.warpAffine(image, rot_mat, image.shape[1::-1], flags=cv2.INTER_LINEAR)
    return result

def clean_plate_text(text):
    text = text.upper().strip()
    text = re.sub(r'[^A-Z0-9]', '', text)
    text = text.replace(' ', '')
    if len(text) > 1 and text[0] == '1' and text[1].isalpha():
        text = 'I' + text[1:]
    return text if 4 <= len(text) <= 12 else ''

def read_plate_fast(cropped, reader):
    enhanced, binary, scale = enhance_plate_fast(cropped)
    all_results = []
    angles = [0, -30, 30] if cropped.shape[1] < 100 else [0]
    for angle in angles:
        rot_enhanced = rotate_image(enhanced, angle) if angle != 0 else enhanced
        rot_binary = rotate_image(binary, angle) if angle != 0 else binary
        try:
            result = reader.readtext(rot_enhanced, detail=0, paragraph=True, min_size=5)
            if result:
                text = ' '.join(result).upper()
                cleaned = clean_plate_text(text)
                if cleaned:
                    all_results.append((cleaned, angle))
        except:
            pass
        try:
            result = reader.readtext(rot_binary, detail=0, paragraph=True, min_size=5)
            if result:
                text = ' '.join(result).upper()
                cleaned = clean_plate_text(text)
                if cleaned:
                    all_results.append((cleaned, angle))
        except:
            pass
    if all_results:
        all_results.sort(key=lambda x: (abs(x[1]), -len(x[0])))
        return all_results[0][0]
    return 'UNKNOWN'

def detect_plates(image, conf_threshold, iou_threshold, enlarge, pre_enhance=False):
    if image is None:
        return None, 'No image uploaded', []
    img = cv2.cvtColor(np.array(image), cv2.COLOR_RGB2BGR)
    original = img.copy()
    detection_img = pre_enhance_image(img) if pre_enhance else img
    results = model(detection_img, conf=conf_threshold, iou=iou_threshold)
    detections = []
    for r in results:
        for box in r.boxes:
            x1, y1, x2, y2 = map(int, box.xyxy[0])
            conf_val = float(box.conf[0])
            x1, y1 = max(0, x1), max(0, y1)
            x2, y2 = min(original.shape[1], x2), min(original.shape[0], y2)
            if x2 <= x1 or y2 <= y1:
                continue
            cropped = original[y1:y2, x1:x2]
            plate_width = x2 - x1
            text = read_plate_fast(cropped, reader)
            was_enlarged = plate_width < 150
            detections.append({'text': text, 'confidence': conf_val, 'bbox': (x1, y1, x2, y2), 'size': str(plate_width) + 'x' + str(y2-y1) + 'px', 'enlarged': was_enlarged})
            color = (0, 255, 0) if text != 'UNKNOWN' else (0, 165, 255)
            cv2.rectangle(original, (x1, y1), (x2, y2), color, 3)
            cv2.putText(original, text, (x1, y1-10), cv2.FONT_HERSHEY_SIMPLEX, 0.7, color, 2)
    if detections:
        result_text = 'Detected ' + str(len(detections)) + ' plate(s)!\n\n'
        for i, det in enumerate(detections, 1):
            result_text += 'PLATE #' + str(i) + '\n'
            result_text += 'Number: ' + det['text'] + '\n'
            result_text += 'Confidence: ' + str(round(det['confidence'] * 100, 1)) + '%\n'
            result_text += 'Size: ' + det['size'] + '\n\n'
            result_text += '-' * 50 + '\n\n'
    else:
        result_text = 'No plates detected.\n\nTry:\n1. Lower confidence to 0.10-0.15\n2. Enable Pre-enhance\n3. Enable Auto-enlarge'
    result_img = cv2.cvtColor(original, cv2.COLOR_BGR2RGB)
    return result_img, result_text, detections

def create_demo(model, reader):
    with gr.Blocks(title='ANPR Plate Reader', theme=gr.themes.Soft()) as demo:
        gr.Markdown('# ANPR Plate Reader\nFast & Accurate License Plate Detection')
        with gr.Row():
            with gr.Column():
                inp = gr.Image(type='pil', label='Upload Vehicle Image')
                conf = gr.Slider(0.1, 0.9, 0.25, 0.05, label='Confidence')
                iou = gr.Slider(0.3, 0.9, 0.5, 0.05, label='IoU')
                enlarge = gr.Checkbox(True, label='Auto-enlarge small plates')
                pre_enhance = gr.Checkbox(False, label='Pre-enhance full image')
                btn = gr.Button('Detect', variant='primary')
            with gr.Column():
                out_img = gr.Image(label='Result')
                out_txt = gr.Textbox(label='Results', lines=15)
        btn.click(fn=detect_plates, inputs=[inp, conf, iou, enlarge, pre_enhance], outputs=[out_img, out_txt])
    return demo

if __name__ == '__main__':
    print('Loading model...')
    model = load_model()
    print('Model loaded')
    print('Initializing OCR...')
    reader = easyocr.Reader(OCR_LANGUAGES, gpu=USE_GPU)
    print('OCR ready\n')
    demo = create_demo(model, reader)
    demo.launch(share=True)
