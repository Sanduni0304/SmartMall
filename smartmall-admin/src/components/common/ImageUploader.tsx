import { useEffect, useRef, useState } from "react";

import {
  ImagePlus,
  Upload,
  Trash2,
  AlertCircle,
} from "lucide-react";

interface ImageUploaderProps {
  imageUrl: string;
  selectedFile: File | null;
  disabled?: boolean;
  onFileSelect: (file: File | null) => void;
  onRemove: () => void;
}

const MAX_FILE_SIZE = 5_000_000;

const ALLOWED_TYPES = [
  "image/jpeg",
  "image/png",
  "image/webp",
];

export default function ImageUploader({
  imageUrl,
  selectedFile,
  disabled = false,
  onFileSelect,
  onRemove,
}: ImageUploaderProps) {
  const inputRef = useRef<HTMLInputElement>(null);

  const [preview, setPreview] = useState("");
  const [error, setError] = useState("");
  const [imageFailed, setImageFailed] = useState(false);

  useEffect(() => {
    setImageFailed(false);

    if (!selectedFile) {
      setPreview(imageUrl);
      return;
    }

    const objectUrl =
      URL.createObjectURL(selectedFile);

    setPreview(objectUrl);

    return () => URL.revokeObjectURL(objectUrl);
  }, [selectedFile, imageUrl]);

  const handleFile = (file?: File) => {
    if (!file || disabled) return;

    setError("");

    if (!ALLOWED_TYPES.includes(file.type)) {
      setError(
        "Only JPG, JPEG, PNG and WebP images are allowed."
      );
      return;
    }

    if (file.size > MAX_FILE_SIZE) {
      setError("Image size must not exceed 5 MB.");
      return;
    }

    onFileSelect(file);
  };

  const handleRemove = () => {
    setError("");
    onRemove();

    if (inputRef.current) {
      inputRef.current.value = "";
    }
  };

  return (
    <div className="space-y-3">

      <label className="block text-sm font-semibold text-slate-700">
        Image
      </label>

      <input
        ref={inputRef}
        type="file"
        accept=".jpg,.jpeg,.png,.webp"
        disabled={disabled}
        className="hidden"
        onChange={(event) => {
          handleFile(event.target.files?.[0]);
          event.target.value = "";
        }}
      />

      {preview ? (
        <div className="overflow-hidden rounded-xl border border-slate-200">

          <div className="flex h-52 items-center justify-center bg-slate-100 sm:h-64">

            {imageFailed ? (
              <div className="text-center text-sm text-slate-500">
                <ImagePlus
                  size={36}
                  className="mx-auto mb-2"
                />
                Image unavailable
              </div>
            ) : (
              <img
                src={preview}
                alt="Selected image preview"
                onError={() => setImageFailed(true)}
                className="h-full w-full object-contain"
              />
            )}

          </div>

          <div className="flex flex-col gap-2 border-t border-slate-200 p-3 sm:flex-row">

            <button
              type="button"
              disabled={disabled}
              onClick={() => inputRef.current?.click()}
              className="flex flex-1 items-center justify-center gap-2 rounded-lg bg-blue-50 px-4 py-2.5 text-sm font-medium text-blue-600 hover:bg-blue-100 disabled:opacity-50"
            >
              <Upload size={17} />
              Change Image
            </button>

            <button
              type="button"
              disabled={disabled}
              onClick={handleRemove}
              className="flex flex-1 items-center justify-center gap-2 rounded-lg bg-red-50 px-4 py-2.5 text-sm font-medium text-red-600 hover:bg-red-100 disabled:opacity-50"
            >
              <Trash2 size={17} />
              Remove Image
            </button>

          </div>

        </div>
      ) : (
        <button
          type="button"
          disabled={disabled}
          onClick={() => inputRef.current?.click()}
          className="flex w-full flex-col items-center justify-center rounded-xl border-2 border-dashed border-slate-300 bg-slate-50 px-4 py-10 transition hover:border-blue-500 hover:bg-blue-50 disabled:opacity-50"
        >
          <div className="rounded-full bg-blue-100 p-4">
            <ImagePlus
              size={32}
              className="text-blue-600"
            />
          </div>

          <span className="mt-3 font-semibold text-slate-700">
            Click to upload image
          </span>

          <span className="mt-2 text-xs text-slate-500">
            JPG, JPEG, PNG or WebP — Max 5 MB
          </span>
        </button>
      )}

      {selectedFile && (
        <p className="break-all text-xs text-slate-500">
          Selected: {selectedFile.name}
          {" — "}
          {(selectedFile.size / 1024 / 1024).toFixed(2)} MB
        </p>
      )}

      {error && (
        <div
          role="alert"
          className="flex items-center gap-2 rounded-lg bg-red-50 p-3 text-sm text-red-600"
        >
          <AlertCircle size={18} />
          {error}
        </div>
      )}

    </div>
  );
}