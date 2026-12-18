import { useState } from "react";
import type { FormEvent } from "react";

import {
  X,
  Save,
  LoaderCircle,
  AlertCircle,
} from "lucide-react";

import { CATEGORY_TYPES } from "../../constants/categoryTypes";

import type {
  Category,
  CreateCategoryRequest,
} from "../../types/category";

interface CategoryFormProps {
  category: Category | null;
  saving: boolean;
  error: string;
  onClose: () => void;
  onSubmit: (
    data: CreateCategoryRequest
  ) => Promise<void>;
}

export default function CategoryForm({
  category,
  saving,
  error,
  onClose,
  onSubmit,
}: CategoryFormProps) {
  const [name, setName] = useState(
    category?.name ?? ""
  );

  const [categoryType, setCategoryType] = useState(
    category?.categoryType ?? ""
  );

  const [validationError, setValidationError] =
    useState("");

  const availableTypes = Array.from(
    new Set([
      ...CATEGORY_TYPES,
      ...(category?.categoryType
        ? [category.categoryType]
        : []),
    ])
  );

  const handleSubmit = async (
    event: FormEvent<HTMLFormElement>
  ) => {
    event.preventDefault();

    setValidationError("");

    if (!name.trim()) {
      setValidationError(
        "Category name is required."
      );
      return;
    }

    if (!categoryType) {
      setValidationError(
        "Please select a category type."
      );
      return;
    }

    await onSubmit({
      name: name.trim(),
      categoryType,
    });
  };

  return (
    <div className="fixed inset-0 z-[60] flex items-center justify-center bg-slate-950/50 p-3 backdrop-blur-sm sm:p-6">

      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="category-form-title"
        className="max-h-[90dvh] w-full max-w-lg overflow-y-auto rounded-2xl bg-white shadow-2xl"
      >

        {/* Modal Header */}
        <div className="flex items-center justify-between gap-3 border-b border-slate-200 p-4 sm:p-6">

          <div>
            <h2
              id="category-form-title"
              className="text-lg font-bold text-slate-800 sm:text-xl"
            >
              {category
                ? "Edit Category"
                : "Add New Category"}
            </h2>

            <p className="mt-1 text-sm text-slate-500">
              {category
                ? "Update category information."
                : "Create a new mall category."}
            </p>
          </div>

          <button
            type="button"
            onClick={onClose}
            disabled={saving}
            aria-label="Close form"
            className="rounded-lg p-2 text-slate-500 hover:bg-slate-100 disabled:opacity-50"
          >
            <X size={22} />
          </button>

        </div>

        <form onSubmit={handleSubmit}>

          <div className="space-y-5 p-4 sm:p-6">

            {/* Error Message */}
            {(error || validationError) && (
              <div
                role="alert"
                className="flex items-start gap-3 rounded-lg border border-red-200 bg-red-50 p-3 text-sm text-red-700"
              >
                <AlertCircle
                  size={20}
                  className="shrink-0"
                />

                <span>
                  {validationError || error}
                </span>
              </div>
            )}

            {/* Category Name */}
            <div>

              <label
                htmlFor="category-name"
                className="mb-2 block text-sm font-semibold text-slate-700"
              >
                Category Name
                <span className="text-red-500"> *</span>
              </label>

              <input
                id="category-name"
                type="text"
                value={name}
                onChange={(event) =>
                  setName(event.target.value)
                }
                placeholder="Enter category name"
                maxLength={100}
                disabled={saving}
                autoFocus
                required
                className="w-full rounded-lg border border-slate-300 px-4 py-3 text-sm outline-none transition focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
              />

            </div>

            {/* Category Type */}
            <div>

              <label
                htmlFor="category-type"
                className="mb-2 block text-sm font-semibold text-slate-700"
              >
                Category Type
                <span className="text-red-500"> *</span>
              </label>

              <select
                id="category-type"
                value={categoryType}
                onChange={(event) =>
                  setCategoryType(event.target.value)
                }
                disabled={saving}
                required
                className="w-full rounded-lg border border-slate-300 bg-white px-4 py-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
              >
                <option value="">
                  Select category type
                </option>

                {availableTypes.map((type) => (
                  <option key={type} value={type}>
                    {type}
                  </option>
                ))}
              </select>

              <p className="mt-2 text-xs text-slate-500">
                Select the business type associated
                with this category.
              </p>

            </div>

          </div>

          {/* Form Buttons */}
          <div className="flex flex-col-reverse gap-3 border-t border-slate-200 p-4 sm:flex-row sm:justify-end sm:p-6">

            <button
              type="button"
              onClick={onClose}
              disabled={saving}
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
                : category
                  ? "Update Category"
                  : "Create Category"}
            </button>

          </div>

        </form>

      </div>

    </div>
  );
}