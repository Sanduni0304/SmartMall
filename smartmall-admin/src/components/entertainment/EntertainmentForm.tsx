import { useState } from "react";
import type { FormEvent } from "react";
import { X, Save, Loader2 } from "lucide-react";

import ImageUploader from "../common/ImageUploader";

import type {
  Entertainment,
  CreateEntertainmentRequest,
} from "../../types/entertainment";

import type { Category } from "../../types/category";
import type { Floor } from "../../types/floor";
import type { MapNode } from "../../types/mapNode";

interface Props {
  entertainment: Entertainment | null;
  categories: Category[];
  floors: Floor[];
  mapNodes: MapNode[];
  saving: boolean;
  error: string;
  onClose: () => void;
  onSubmit: (
    data: CreateEntertainmentRequest,
    file: File | null
  ) => Promise<void>;
}

const inputClass =
  "w-full rounded-lg border border-slate-300 " +
  "bg-white px-4 py-3 text-base outline-none " +
  "focus:border-blue-500 focus:ring-2 focus:ring-blue-100 " +
  "disabled:bg-slate-100";

const labelClass =
  "mb-2 block text-sm font-semibold text-slate-700";

export default function EntertainmentForm({
  entertainment,
  categories,
  floors,
  mapNodes,
  saving,
  error,
  onClose,
  onSubmit,
}: Props) {
  const [form, setForm] =
    useState<CreateEntertainmentRequest>({
      name: entertainment?.name ?? "",
      description: entertainment?.description ?? "",
      imageUrl: entertainment?.imageUrl ?? null,
      unitNumber: entertainment?.unitNumber ?? "",
      floorId: entertainment?.floorId ?? 0,
      categoryId: entertainment?.categoryId ?? 0,
      mapNodeId: entertainment?.mapNodeId ?? null,
      openTime: entertainment?.openTime ?? "",
      closeTime: entertainment?.closeTime ?? "",
      hotline: entertainment?.hotline ?? "",
    });

  const [selectedFile, setSelectedFile] =
    useState<File | null>(null);

  const [validationError, setValidationError] =
    useState("");

  const entertainmentCategories = categories.filter(
    (category) =>
      category.categoryType === "Entertainment"
  );

  const availableNodes = mapNodes.filter(
    (node) => node.floorId === form.floorId
  );

  function updateField<
    K extends keyof CreateEntertainmentRequest
  >(key: K, value: CreateEntertainmentRequest[K]) {
    setForm((previous) => ({
      ...previous,
      [key]: value,
    }));

    setValidationError("");
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();

    if (saving) return;

    if (!form.name.trim()) {
      setValidationError(
        "Entertainment name is required."
      );
      return;
    }

    if (!form.unitNumber.trim()) {
      setValidationError("Unit number is required.");
      return;
    }

    if (
      !floors.some(
        (floor) => floor.id === form.floorId
      )
    ) {
      setValidationError("Please select a valid floor.");
      return;
    }

    if (
      !entertainmentCategories.some(
        (category) => category.id === form.categoryId
      )
    ) {
      setValidationError(
        "Please select an Entertainment category."
      );
      return;
    }

    if (
      form.mapNodeId !== null &&
      !availableNodes.some(
        (node) => node.id === form.mapNodeId
      )
    ) {
      setValidationError(
        "Please select a valid map node."
      );
      return;
    }

    setValidationError("");

    await onSubmit(
      {
        ...form,
        name: form.name.trim(),
        description: form.description.trim(),
        imageUrl: form.imageUrl?.trim() || null,
        unitNumber: form.unitNumber.trim(),
        openTime: form.openTime?.trim() || null,
        closeTime: form.closeTime?.trim() || null,
        hotline: form.hotline.trim(),
      },
      selectedFile
    );
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-3 sm:p-6">
      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="entertainment-form-title"
        className="max-h-[95dvh] w-full max-w-3xl overflow-y-auto rounded-2xl bg-white shadow-xl"
      >
        {/* Header */}

        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-6">
          <div>
            <h2
              id="entertainment-form-title"
              className="text-xl font-bold text-slate-900"
            >
              {entertainment
                ? "Edit Entertainment"
                : "Add New Entertainment"}
            </h2>

            <p className="mt-1 text-sm text-slate-500">
              {entertainment
                ? "Update the entertainment information."
                : "Enter the new entertainment information."}
            </p>
          </div>

          <button
            type="button"
            disabled={saving}
            onClick={onClose}
            aria-label="Close form"
            className="rounded-lg p-2 text-slate-500 hover:bg-slate-100"
          >
            <X size={22} />
          </button>
        </div>

        {/* Form */}

        <form onSubmit={handleSubmit}>
          <div className="p-6">
            {(validationError || error) && (
              <div
                role="alert"
                className="mb-4 rounded-lg border border-red-200 bg-red-50 p-3 text-sm text-red-700"
              >
                {validationError || error}
              </div>
            )}

            <fieldset
              disabled={saving}
              className="space-y-6"
            >
              {/* Image Upload */}

              <ImageUploader
                imageUrl={form.imageUrl ?? ""}
                selectedFile={selectedFile}
                disabled={saving}
                onFileSelect={setSelectedFile}
                onRemove={() => {
                  setSelectedFile(null);
                  updateField("imageUrl", null);
                }}
              />

              <div className="grid grid-cols-1 gap-x-5 gap-y-5 sm:grid-cols-2">

                {/* Entertainment Name */}

                <div>
                  <label
                    htmlFor="ent-name"
                    className={labelClass}
                  >
                    Entertainment Name *
                  </label>

                  <input
                    id="ent-name"
                    className={inputClass}
                    value={form.name}
                    maxLength={100}
                    required
                    placeholder="Enter entertainment name"
                    onChange={(e) =>
                      updateField("name", e.target.value)
                    }
                  />
                </div>

                {/* Unit Number */}

                <div>
                  <label
                    htmlFor="ent-unit"
                    className={labelClass}
                  >
                    Unit Number *
                  </label>

                  <input
                    id="ent-unit"
                    className={inputClass}
                    value={form.unitNumber}
                    maxLength={50}
                    required
                    placeholder="Example: E101"
                    onChange={(e) =>
                      updateField(
                        "unitNumber",
                        e.target.value
                      )
                    }
                  />
                </div>

                {/* Category */}

                <div>
                  <label
                    htmlFor="ent-category"
                    className={labelClass}
                  >
                    Category *
                  </label>

                  <select
                    id="ent-category"
                    className={inputClass}
                    value={form.categoryId}
                    onChange={(e) =>
                      updateField(
                        "categoryId",
                        Number(e.target.value)
                      )
                    }
                  >
                    <option value={0}>
                      Select category
                    </option>

                    {entertainmentCategories.map(
                      (category) => (
                        <option
                          key={category.id}
                          value={category.id}
                        >
                          {category.name}
                        </option>
                      )
                    )}
                  </select>
                </div>

                {/* Floor */}

                <div>
                  <label
                    htmlFor="ent-floor"
                    className={labelClass}
                  >
                    Floor *
                  </label>

                  <select
                    id="ent-floor"
                    className={inputClass}
                    value={form.floorId}
                    onChange={(e) => {
                      setForm((previous) => ({
                        ...previous,
                        floorId: Number(e.target.value),
                        mapNodeId: null,
                      }));

                      setValidationError("");
                    }}
                  >
                    <option value={0}>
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

                {/* Opening Time */}

                <div>
                  <label
                    htmlFor="ent-open"
                    className={labelClass}
                  >
                    Opening Time
                  </label>

                  <input
                    id="ent-open"
                    className={inputClass}
                    value={form.openTime ?? ""}
                    maxLength={50}
                    placeholder="09:00 AM"
                    onChange={(e) =>
                      updateField(
                        "openTime",
                        e.target.value
                      )
                    }
                  />
                </div>

                {/* Closing Time */}

                <div>
                  <label
                    htmlFor="ent-close"
                    className={labelClass}
                  >
                    Closing Time
                  </label>

                  <input
                    id="ent-close"
                    className={inputClass}
                    value={form.closeTime ?? ""}
                    maxLength={50}
                    placeholder="09:00 PM"
                    onChange={(e) =>
                      updateField(
                        "closeTime",
                        e.target.value
                      )
                    }
                  />
                </div>

                {/* Hotline Number */}

                <div>
                  <label
                    htmlFor="ent-hotline"
                    className={labelClass}
                  >
                    Hotline Number
                  </label>

                  <input
                    id="ent-hotline"
                    type="tel"
                    className={inputClass}
                    value={form.hotline}
                    maxLength={30}
                    placeholder="0771234567"
                    onChange={(e) =>
                      updateField(
                        "hotline",
                        e.target.value
                      )
                    }
                  />
                </div>

                {/* Map Node */}

                <div>
                  <label
                    htmlFor="ent-node"
                    className={labelClass}
                  >
                    Map Node
                  </label>

                  <select
                    id="ent-node"
                    className={inputClass}
                    value={form.mapNodeId ?? ""}
                    disabled={!form.floorId || saving}
                    onChange={(e) =>
                      updateField(
                        "mapNodeId",
                        e.target.value
                          ? Number(e.target.value)
                          : null
                      )
                    }
                  >
                    <option value="">
                      No map node assigned
                    </option>

                    {availableNodes.map((node) => (
                      <option
                        key={node.id}
                        value={node.id}
                      >
                        {node.name} (ID: {node.id})
                      </option>
                    ))}
                  </select>

                  <p className="mt-2 text-xs text-slate-500">
                    Select an existing navigation node
                    on the selected floor.
                  </p>
                </div>

                {/* Description */}

                <div className="sm:col-span-2">
                  <label
                    htmlFor="ent-description"
                    className={labelClass}
                  >
                    Description
                  </label>

                  <textarea
                    id="ent-description"
                    className={inputClass}
                    rows={4}
                    maxLength={2000}
                    value={form.description}
                    placeholder="Enter entertainment description"
                    onChange={(e) =>
                      updateField(
                        "description",
                        e.target.value
                      )
                    }
                  />
                </div>
              </div>
            </fieldset>
          </div>

          {/* Footer */}

          <div className="flex justify-end gap-3 border-t border-slate-200 px-6 py-4">
            <button
              type="button"
              disabled={saving}
              onClick={onClose}
              className="rounded-lg border border-slate-300 px-5 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50"
            >
              Cancel
            </button>

            <button
              type="submit"
              disabled={saving}
              className="flex items-center gap-2 rounded-lg bg-blue-600 px-5 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60"
            >
              {saving ? (
                <Loader2
                  size={18}
                  className="animate-spin"
                />
              ) : (
                <Save size={18} />
              )}

              {saving
                ? "Saving..."
                : entertainment
                  ? "Save Changes"
                  : "Add Entertainment"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}