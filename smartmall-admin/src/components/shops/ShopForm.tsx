import { useState } from "react";
import type { FormEvent } from "react";

import {
  X,
  Save,
  LoaderCircle,
  AlertCircle,
} from "lucide-react";

import ImageUploader from "../common/ImageUploader";

import type {
  Shop,
  CreateShopRequest,
} from "../../types/shop";

import type { Category } from "../../types/category";
import type { Floor } from "../../types/floor";
import type { MapNode } from "../../types/mapNode";

interface ShopFormProps {
  shop: Shop | null;
  categories: Category[];
  floors: Floor[];
  mapNodes: MapNode[];
  saving: boolean;
  error: string;
  onClose: () => void;

  onSubmit: (
    data: CreateShopRequest,
    imageFile: File | null
  ) => Promise<void>;
}

const inputClass =
  "w-full rounded-lg border border-slate-300 bg-white px-4 py-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100 disabled:bg-slate-100";

const labelClass =
  "mb-2 block text-sm font-semibold text-slate-700";

export default function ShopForm({
  shop,
  categories,
  floors,
  mapNodes,
  saving,
  error,
  onClose,
  onSubmit,
}: ShopFormProps) {

  const [form, setForm] =
    useState<CreateShopRequest>({
      name: shop?.name ?? "",
      description: shop?.description ?? "",
      imageUrl: shop?.imageUrl ?? "",
      unitNumber: shop?.unitNumber ?? "",
      floorId: shop?.floorId ?? 0,
      categoryId: shop?.categoryId ?? 0,
      mapNodeId: shop?.mapNodeId ?? null,
      openTime: shop?.openTime ?? "",
      closeTime: shop?.closeTime ?? "",
      hotlineNumber: shop?.hotlineNumber ?? "",
    });

  const [imageFile, setImageFile] =
    useState<File | null>(null);

  const [validationError, setValidationError] =
    useState("");

  const availableCategories = categories.filter(
    (category) =>
      category.categoryType === "Shop"
  );

  const availableMapNodes = mapNodes.filter(
    (node) => node.floorId === form.floorId
  );

  const updateField = <
    K extends keyof CreateShopRequest
  >(
    key: K,
    value: CreateShopRequest[K]
  ) => {
    setForm((previous) => ({
      ...previous,
      [key]: value,
    }));
  };

  const handleSubmit = async (
    event: FormEvent<HTMLFormElement>
  ) => {
    event.preventDefault();

    if (saving) return;

    setValidationError("");

    if (!form.name.trim()) {
      setValidationError("Shop name is required.");
      return;
    }

    if (!form.unitNumber.trim()) {
      setValidationError("Unit number is required.");
      return;
    }

    if (!floors.some((f) => f.id === form.floorId)) {
      setValidationError("Please select a valid floor.");
      return;
    }

    if (
      !availableCategories.some(
        (c) => c.id === form.categoryId
      )
    ) {
      setValidationError(
        "Please select a valid shop category."
      );
      return;
    }

    if (
      form.mapNodeId !== null &&
      !availableMapNodes.some(
        (node) => node.id === form.mapNodeId
      )
    ) {
      setValidationError(
        "Please select a map node from the selected floor."
      );
      return;
    }

    await onSubmit(
      {
        ...form,
        name: form.name.trim(),
        description: form.description.trim(),
        unitNumber: form.unitNumber.trim(),
        openTime: form.openTime.trim(),
        closeTime: form.closeTime.trim(),
        hotlineNumber: form.hotlineNumber.trim(),
      },
      imageFile
    );
  };

  return (
    <div className="fixed inset-0 z-[60] flex items-center justify-center bg-slate-950/50 p-3 backdrop-blur-sm sm:p-6">

      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="shop-form-title"
        className="max-h-[92dvh] w-full max-w-3xl overflow-y-auto rounded-2xl bg-white shadow-2xl"
      >

        {/* Header */}

        <div className="flex items-center justify-between gap-3 border-b border-slate-200 p-4 sm:p-6">

          <div>
            <h2
              id="shop-form-title"
              className="text-xl font-bold text-slate-800"
            >
              {shop ? "Edit Shop" : "Add New Shop"}
            </h2>

            <p className="mt-1 text-sm text-slate-500">
              {shop
                ? "Update shop information."
                : "Enter the new shop information."}
            </p>
          </div>

          <button
            type="button"
            disabled={saving}
            onClick={onClose}
            aria-label="Close shop form"
            className="rounded-lg p-2 text-slate-500 hover:bg-slate-100 disabled:opacity-50"
          >
            <X size={22} />
          </button>

        </div>

        <form onSubmit={handleSubmit}>

          <div className="space-y-6 p-4 sm:p-6">

            {(error || validationError) && (
              <div
                role="alert"
                className="flex items-start gap-3 rounded-lg border border-red-200 bg-red-50 p-3 text-sm text-red-700"
              >
                <AlertCircle
                  size={20}
                  className="shrink-0"
                />

                {validationError || error}
              </div>
            )}

            {/* Image Upload */}

            <ImageUploader
              imageUrl={form.imageUrl}
              selectedFile={imageFile}
              disabled={saving}
              onFileSelect={setImageFile}
              onRemove={() => {
                setImageFile(null);
                updateField("imageUrl", "");
              }}
            />

            {/* Shop Information */}

            <fieldset
              disabled={saving}
              className="grid grid-cols-1 gap-5 sm:grid-cols-2"
            >

              <div>
                <label
                  htmlFor="shop-name"
                  className={labelClass}
                >
                  Shop Name *
                </label>

                <input
                  id="shop-name"
                  value={form.name}
                  onChange={(e) =>
                    updateField("name", e.target.value)
                  }
                  placeholder="Enter shop name"
                  required
                  maxLength={100}
                  className={inputClass}
                />
              </div>

              <div>
                <label
                  htmlFor="shop-unit"
                  className={labelClass}
                >
                  Unit Number *
                </label>

                <input
                  id="shop-unit"
                  value={form.unitNumber}
                  onChange={(e) =>
                    updateField(
                      "unitNumber",
                      e.target.value
                    )
                  }
                  placeholder="Example: S101"
                  required
                  className={inputClass}
                />
              </div>

              <div>
                <label
                  htmlFor="shop-category"
                  className={labelClass}
                >
                  Category *
                </label>

                <select
                  id="shop-category"
                  value={form.categoryId || ""}
                  onChange={(e) =>
                    updateField(
                      "categoryId",
                      Number(e.target.value)
                    )
                  }
                  required
                  className={inputClass}
                >
                  <option value="">
                    Select category
                  </option>

                  {availableCategories.map((category) => (
                    <option
                      key={category.id}
                      value={category.id}
                    >
                      {category.name}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label
                  htmlFor="shop-floor"
                  className={labelClass}
                >
                  Floor *
                </label>

                <select
                  id="shop-floor"
                  value={form.floorId || ""}
                  onChange={(e) =>
                    setForm((previous) => ({
                      ...previous,
                      floorId: Number(e.target.value),
                      mapNodeId: null,
                    }))
                  }
                  required
                  className={inputClass}
                >
                  <option value="">
                    Select floor
                  </option>

                  {floors.map((floor) => (
                    <option
                      key={floor.id}
                      value={floor.id}
                    >
                      {floor.name}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label
                  htmlFor="shop-open"
                  className={labelClass}
                >
                  Opening Time
                </label>

                <input
                  id="shop-open"
                  value={form.openTime}
                  onChange={(e) =>
                    updateField(
                      "openTime",
                      e.target.value
                    )
                  }
                  placeholder="09:00 AM"
                  className={inputClass}
                />
              </div>

              <div>
                <label
                  htmlFor="shop-close"
                  className={labelClass}
                >
                  Closing Time
                </label>

                <input
                  id="shop-close"
                  value={form.closeTime}
                  onChange={(e) =>
                    updateField(
                      "closeTime",
                      e.target.value
                    )
                  }
                  placeholder="09:00 PM"
                  className={inputClass}
                />
              </div>

              <div>
                <label
                  htmlFor="shop-hotline"
                  className={labelClass}
                >
                  Hotline Number
                </label>

                <input
                  id="shop-hotline"
                  type="tel"
                  value={form.hotlineNumber}
                  onChange={(e) =>
                    updateField(
                      "hotlineNumber",
                      e.target.value
                    )
                  }
                  placeholder="0771234567"
                  className={inputClass}
                />
              </div>

              <div>
                <label
                  htmlFor="shop-node"
                  className={labelClass}
                >
                  Map Node
                </label>

                <select
                  id="shop-node"
                  value={form.mapNodeId ?? ""}
                  disabled={saving || !form.floorId}
                  onChange={(e) =>
                    updateField(
                      "mapNodeId",
                      e.target.value
                        ? Number(e.target.value)
                        : null
                    )
                  }
                  className={inputClass}
                >
                  <option value="">
                    No map node assigned
                  </option>

                  {availableMapNodes.map((node) => (
                    <option
                      key={node.id}
                      value={node.id}
                    >
                      {node.name} (#{node.id})
                    </option>
                  ))}
                </select>

                <p className="mt-2 text-xs text-slate-500">
                  Select an existing navigation node
                  on the selected floor.
                </p>
              </div>

              <div className="sm:col-span-2">

                <label
                  htmlFor="shop-description"
                  className={labelClass}
                >
                  Description
                </label>

                <textarea
                  id="shop-description"
                  rows={4}
                  value={form.description}
                  onChange={(e) =>
                    updateField(
                      "description",
                      e.target.value
                    )
                  }
                  placeholder="Enter shop description..."
                  className={inputClass}
                />

              </div>

            </fieldset>

          </div>

          {/* Footer */}

          <div className="flex flex-col-reverse gap-3 border-t border-slate-200 p-4 sm:flex-row sm:justify-end sm:p-6">

            <button
              type="button"
              disabled={saving}
              onClick={onClose}
              className="rounded-lg border border-slate-300 px-5 py-3 text-sm font-medium text-slate-700 hover:bg-slate-50 disabled:opacity-50"
            >
              Cancel
            </button>

            <button
              type="submit"
              disabled={saving}
              className="flex items-center justify-center gap-2 rounded-lg bg-blue-600 px-5 py-3 text-sm font-medium text-white hover:bg-blue-700 disabled:opacity-50"
            >
              {saving ? (
                <LoaderCircle
                  size={18}
                  className="animate-spin"
                />
              ) : (
                <Save size={18} />
              )}

              {saving
                ? "Saving..."
                : shop
                  ? "Update Shop"
                  : "Create Shop"}
            </button>

          </div>

        </form>

      </div>

    </div>
  );
}