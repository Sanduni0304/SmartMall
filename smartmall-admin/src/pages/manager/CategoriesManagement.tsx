import {
  useEffect,
  useMemo,
  useState,
} from "react";

import axios from "axios";

import {
  Layers,
  Store,
  Utensils,
  Gamepad2,
  Plus,
  Search,
  RefreshCw,
  LoaderCircle,
  AlertCircle,
  CheckCircle2,
  Trash2,
} from "lucide-react";

import CategoryForm from "../../components/categories/CategoryForm";

import CategoryTable from "../../components/categories/CategoryTable";

import StatCard from "../../components/dashboard/StatCard";

import { categoryService } from "../../services/categoryService";

import { CATEGORY_TYPES } from "../../constants/categoryTypes";

import type {
  Category,
  CreateCategoryRequest,
} from "../../types/category";

function getErrorMessage(
  error: unknown,
  fallback: string
): string {
  if (axios.isAxiosError(error)) {
    const status = error.response?.status;
    const data = error.response?.data;

    if (status === 401) {
      return "Your session is invalid or expired. Please log in again.";
    }

    if (status === 403) {
      return "You do not have permission to perform this action.";
    }

    if (data?.errors) {
      const messages = Object.values(
        data.errors
      ).flat();

      if (messages.length > 0) {
        return messages.join(" ");
      }
    }

    if (typeof data?.message === "string") {
      return data.message;
    }

    if (!error.response) {
      return "Unable to connect to the server.";
    }
  }

  return fallback;
}

export default function CategoriesManagement() {
  const [categories, setCategories] =
    useState<Category[]>([]);

  const [loading, setLoading] = useState(true);

  const [loaded, setLoaded] = useState(false);

  const [error, setError] = useState("");

  const [success, setSuccess] = useState("");

  const [search, setSearch] = useState("");

  const [filterType, setFilterType] =
    useState("All");

  const [refreshKey, setRefreshKey] =
    useState(0);

  // Add / Edit Form
  const [showForm, setShowForm] =
    useState(false);

  const [editingCategory, setEditingCategory] =
    useState<Category | null>(null);

  const [saving, setSaving] = useState(false);

  const [formError, setFormError] =
    useState("");

  // Delete Confirmation
  const [deletingCategory, setDeletingCategory] =
    useState<Category | null>(null);

  const [deleting, setDeleting] =
    useState(false);

  const [deleteError, setDeleteError] =
    useState("");

  // Load categories
  useEffect(() => {
    const controller = new AbortController();

    const loadCategories = async () => {
      try {
        setLoading(true);
        setError("");

        const data = await categoryService.getAll(
          controller.signal
        );

        if (!controller.signal.aborted) {
          setCategories(data);
          setLoaded(true);
        }
      } catch (err) {
        if (!controller.signal.aborted) {
          setError(
            getErrorMessage(
              err,
              "Unable to load categories."
            )
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void loadCategories();

    return () => controller.abort();
  }, [refreshKey]);

  // Automatically clear success message
  useEffect(() => {
    if (!success) return;

    const timeout = window.setTimeout(() => {
      setSuccess("");
    }, 4000);

    return () => window.clearTimeout(timeout);
  }, [success]);

  // Available filter types
  const filterTypes = useMemo(
    () =>
      Array.from(
        new Set([
          ...CATEGORY_TYPES,
          ...categories.map(
            (category) => category.categoryType
          ),
        ])
      ),
    [categories]
  );

  // Search and Filter
  const filteredCategories = useMemo(() => {
    const keyword = search.trim().toLowerCase();

    return categories.filter((category) => {
      const matchesSearch =
        category.name.toLowerCase().includes(keyword) ||
        category.categoryType
          .toLowerCase()
          .includes(keyword) ||
        String(category.id).includes(keyword);

      const matchesType =
        filterType === "All" ||
        category.categoryType === filterType;

      return matchesSearch && matchesType;
    });
  }, [categories, search, filterType]);

  // Category Statistics
  const stats = [
    {
      title: "Total Categories",
      value: loaded ? categories.length : "—",
      icon: Layers,
      iconColor: "text-blue-600",
      iconBackground: "bg-blue-100",
    },
    {
      title: "Shop Categories",
      value: loaded
        ? categories.filter(
            (c) => c.categoryType === "Shop"
          ).length
        : "—",
      icon: Store,
      iconColor: "text-violet-600",
      iconBackground: "bg-violet-100",
    },
    {
      title: "Food Categories",
      value: loaded
        ? categories.filter(
            (c) => c.categoryType === "Food"
          ).length
        : "—",
      icon: Utensils,
      iconColor: "text-orange-600",
      iconBackground: "bg-orange-100",
    },
    {
      title: "Entertainment",
      value: loaded
        ? categories.filter(
            (c) =>
              c.categoryType === "Entertainment"
          ).length
        : "—",
      icon: Gamepad2,
      iconColor: "text-emerald-600",
      iconBackground: "bg-emerald-100",
    },
  ];

  const refreshCategories = () => {
    setRefreshKey((previous) => previous + 1);
  };

  // Open Add Form
  const handleAdd = () => {
    setEditingCategory(null);
    setFormError("");
    setShowForm(true);
  };

  // Open Edit Form
  const handleEdit = (category: Category) => {
    setEditingCategory(category);
    setFormError("");
    setShowForm(true);
  };

  // Close Form
  const handleCloseForm = () => {
    if (saving) return;

    setShowForm(false);
    setEditingCategory(null);
    setFormError("");
  };

  // Create or Update
  const handleSave = async (
    data: CreateCategoryRequest
  ) => {
    try {
      setSaving(true);
      setFormError("");
      setSuccess("");

      if (editingCategory) {
        await categoryService.update(
          editingCategory.id,
          data
        );

        setSuccess(
          "Category updated successfully."
        );
      } else {
        await categoryService.create(data);

        setSuccess(
          "Category created successfully."
        );
      }

      setShowForm(false);
      setEditingCategory(null);

      refreshCategories();
    } catch (err) {
      setFormError(
        getErrorMessage(
          err,
          "Unable to save category."
        )
      );
    } finally {
      setSaving(false);
    }
  };

  // Open Delete Confirmation
  const handleDeleteRequest = (
    category: Category
  ) => {
    setDeletingCategory(category);
    setDeleteError("");
  };

  // Delete Category
  const handleConfirmDelete = async () => {
    if (!deletingCategory) return;

    try {
      setDeleting(true);
      setDeleteError("");
      setSuccess("");

      await categoryService.remove(
        deletingCategory.id
      );

      setDeletingCategory(null);

      setSuccess(
        "Category deleted successfully."
      );

      refreshCategories();
    } catch (err) {
      setDeleteError(
        getErrorMessage(
          err,
          "Unable to delete category."
        )
      );
    } finally {
      setDeleting(false);
    }
  };

  return (
    <div className="min-w-0 space-y-5 sm:space-y-6">

      {/* Page Header */}
      <section className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">

        <div>
          <h1 className="text-2xl font-bold text-slate-900 sm:text-3xl">
            Category Management
          </h1>

          <p className="mt-2 text-sm text-slate-500">
            Manage and organize mall categories.
          </p>
        </div>

        <button
          type="button"
          onClick={handleAdd}
          disabled={loading}
          className="flex w-full shrink-0 items-center justify-center gap-2 rounded-xl bg-blue-600 px-5 py-3 text-sm font-semibold text-white shadow-sm hover:bg-blue-700 disabled:opacity-50 sm:w-auto"
        >
          <Plus size={20} />
          Add Category
        </button>

      </section>

      {/* Success Message */}
      {success && (
        <div
          role="status"
          className="flex items-center gap-3 rounded-xl border border-emerald-200 bg-emerald-50 p-4 text-sm text-emerald-700"
        >
          <CheckCircle2
            size={22}
            className="shrink-0"
          />

          {success}
        </div>
      )}

      {/* Error Message */}
      {error && (
        <div
          role="alert"
          className="flex flex-wrap items-center gap-3 rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700"
        >
          <AlertCircle size={22} />

          <div className="flex-1">
            <p>{error}</p>

            {loaded && (
              <p className="mt-1 text-xs">
                Showing previously loaded data.
              </p>
            )}
          </div>

          <button
            type="button"
            onClick={refreshCategories}
            disabled={loading}
            className="rounded-lg bg-red-600 px-4 py-2 text-white hover:bg-red-700 disabled:opacity-50"
          >
            Try Again
          </button>
        </div>
      )}

      {/* Statistics Cards */}
      <section className="grid grid-cols-1 gap-3 sm:grid-cols-2 2xl:grid-cols-4">

        {stats.map((stat) => (
          <StatCard
            key={stat.title}
            {...stat}
          />
        ))}

      </section>

      {/* Categories Section */}
      <section className="min-w-0 overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">

        {/* Search and Filter */}
        <div className="flex flex-col gap-3 p-4 lg:flex-row lg:items-center">

          {/* Search */}
          <div className="relative min-w-0 flex-1">

            <Search
              size={19}
              className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
            />

            <input
              type="search"
              value={search}
              onChange={(event) =>
                setSearch(event.target.value)
              }
              placeholder="Search categories..."
              aria-label="Search categories"
              className="w-full rounded-lg border border-slate-300 py-3 pl-10 pr-4 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
            />

          </div>

          {/* Type Filter */}
          <select
            value={filterType}
            onChange={(event) =>
              setFilterType(event.target.value)
            }
            aria-label="Filter category type"
            className="w-full rounded-lg border border-slate-300 bg-white px-4 py-3 text-sm text-slate-700 outline-none focus:border-blue-500 lg:w-48"
          >

            <option value="All">
              All Types
            </option>

            {filterTypes.map((type) => (
              <option key={type} value={type}>
                {type}
              </option>
            ))}

          </select>

          {/* Refresh */}
          <button
            type="button"
            onClick={refreshCategories}
            disabled={loading}
            className="flex items-center justify-center gap-2 rounded-lg border border-slate-300 px-4 py-3 text-sm font-medium text-slate-600 hover:bg-slate-50 disabled:opacity-50"
          >
            <RefreshCw
              size={18}
              className={
                loading ? "animate-spin" : ""
              }
            />

            Refresh
          </button>

        </div>

        {/* Loading / Category Records */}
        {loading ? (
          <div
            role="status"
            className="flex items-center justify-center gap-3 border-t border-slate-100 py-16 text-blue-600"
          >
            <LoaderCircle
              size={25}
              className="animate-spin"
            />

            Loading categories...
          </div>
        ) : !loaded ? (
          <div className="border-t border-slate-100 p-8 text-center text-sm text-slate-500">
            Category data is unavailable.
          </div>
        ) : (
          <CategoryTable
            categories={filteredCategories}
            onEdit={handleEdit}
            onDelete={handleDeleteRequest}
          />
        )}

        {/* Table Footer */}
        <div className="border-t border-slate-200 px-4 py-4 text-sm text-slate-500">

          {loaded
            ? `Showing ${filteredCategories.length} of ${categories.length} categories`
            : "Category records unavailable"}

        </div>

      </section>

      {/* Add / Edit Modal */}
      {showForm && (
        <CategoryForm
          key={editingCategory?.id ?? "new"}
          category={editingCategory}
          saving={saving}
          error={formError}
          onClose={handleCloseForm}
          onSubmit={handleSave}
        />
      )}

      {/* Delete Confirmation Modal */}
      {deletingCategory && (
        <div className="fixed inset-0 z-[60] flex items-center justify-center bg-slate-950/50 p-3 backdrop-blur-sm">

          <div
            role="alertdialog"
            aria-modal="true"
            aria-labelledby="delete-category-title"
            aria-describedby="delete-category-description"
            className="max-h-[90dvh] w-full max-w-md overflow-y-auto rounded-2xl bg-white p-5 shadow-2xl sm:p-6"
          >

            <div className="mb-4 inline-flex rounded-full bg-red-100 p-4 text-red-600">
              <Trash2 size={28} />
            </div>

            <h2
              id="delete-category-title"
              className="text-xl font-bold text-slate-900"
            >
              Delete Category?
            </h2>

            <p
              id="delete-category-description"
              className="mt-3 break-words text-sm leading-relaxed text-slate-600"
            >
              Are you sure you want to delete{" "}
              <strong>
                {deletingCategory.name}
              </strong>
              ? This action cannot be undone.
            </p>

            {deleteError && (
              <div
                role="alert"
                className="mt-4 flex items-start gap-2 rounded-lg border border-red-200 bg-red-50 p-3 text-sm text-red-700"
              >
                <AlertCircle
                  size={20}
                  className="shrink-0"
                />

                {deleteError}
              </div>
            )}

            <div className="mt-6 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">

              <button
                type="button"
                autoFocus
                disabled={deleting}
                onClick={() =>
                  setDeletingCategory(null)
                }
                className="rounded-lg border border-slate-300 px-5 py-3 text-sm font-medium text-slate-700 hover:bg-slate-50 disabled:opacity-50"
              >
                Cancel
              </button>

              <button
                type="button"
                disabled={deleting}
                onClick={handleConfirmDelete}
                className="flex items-center justify-center gap-2 rounded-lg bg-red-600 px-5 py-3 text-sm font-medium text-white hover:bg-red-700 disabled:opacity-50"
              >
                {deleting ? (
                  <LoaderCircle
                    size={18}
                    className="animate-spin"
                  />
                ) : (
                  <Trash2 size={18} />
                )}

                {deleting
                  ? "Deleting..."
                  : "Delete Category"}
              </button>

            </div>

          </div>

        </div>
      )}

    </div>
  );
}