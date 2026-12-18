import {
  useEffect,
  useMemo,
  useRef,
  useState,
} from "react";

import axios from "axios";

import {
  Gamepad2,
  Layers,
  Building2,
  MapPin,
  Plus,
  Search,
  RefreshCw,
  AlertCircle,
  CheckCircle2,
  Loader2,
  Trash2,
  X,
} from "lucide-react";

import StatCard from "../../components/dashboard/StatCard";

import EntertainmentForm from "../../components/entertainment/EntertainmentForm";

import EntertainmentTable from "../../components/entertainment/EntertainmentTable";

import EntertainmentDetailsModal from "../../components/entertainment/EntertainmentDetailsModal";

import { entertainmentService } from "../../services/entertainmentService";
import { categoryService } from "../../services/categoryService";
import { floorService } from "../../services/floorService";
import { mapNodeService } from "../../services/mapNodeService";
import { imageService } from "../../services/imageService";

import type {
  Entertainment,
  CreateEntertainmentRequest,
} from "../../types/entertainment";

import type { Category } from "../../types/category";
import type { Floor } from "../../types/floor";
import type { MapNode } from "../../types/mapNode";

function getErrorMessage(
  error: unknown,
  fallback: string
): string {
  if (axios.isAxiosError(error)) {
    const status = error.response?.status;
    const data = error.response?.data;

    if (status === 401) {
      return "Your session has expired. Please log in again.";
    }

    if (status === 403) {
      return "You do not have permission to perform this action.";
    }

    if (data?.errors) {
      const messages = Object.values(data.errors)
        .flat()
        .filter(
          (message): message is string =>
            typeof message === "string"
        );

      if (messages.length > 0) {
        return messages.join(" ");
      }
    }

    if (typeof data?.message === "string") {
      return data.message;
    }

    if (status === 409) {
      return "This entertainment venue has related records.";
    }

    if (status && status >= 500) {
      return "A server error occurred. Please try again.";
    }

    if (typeof data === "string" && data.trim()) {
      return data;
    }

    if (!error.response) {
      return "Unable to connect to the server. Please check your connection.";
    }
  }

  return fallback;
}

export default function EntertainmentManagement() {
  const [entertainmentItems, setEntertainmentItems] =
    useState<Entertainment[]>([]);

  const [categories, setCategories] =
    useState<Category[]>([]);

  const [floors, setFloors] =
    useState<Floor[]>([]);

  const [mapNodes, setMapNodes] =
    useState<MapNode[]>([]);

  const [loading, setLoading] = useState(true);
  const [loaded, setLoaded] = useState(false);

  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  const [refreshKey, setRefreshKey] = useState(0);

  const [search, setSearch] = useState("");

  const [categoryFilter, setCategoryFilter] =
    useState("all");

  const [floorFilter, setFloorFilter] =
    useState("all");

  const [showForm, setShowForm] = useState(false);

  const [editingItem, setEditingItem] =
    useState<Entertainment | null>(null);

  const [viewingItem, setViewingItem] =
    useState<Entertainment | null>(null);

  const [deletingItem, setDeletingItem] =
    useState<Entertainment | null>(null);

  const [saving, setSaving] = useState(false);
  const [deleting, setDeleting] = useState(false);

  const [formError, setFormError] = useState("");
  const [deleteError, setDeleteError] = useState("");

  const savingRef = useRef(false);
  const deletingRef = useRef(false);

  const uploadedImageRef = useRef<{
    file: File;
    imageUrl: string;
  } | null>(null);

  // Load entertainment and related data

  useEffect(() => {
    const controller = new AbortController();

    async function loadData() {
      setLoading(true);
      setError("");

      try {
        const [
          entertainmentData,
          categoryData,
          floorData,
          mapNodeData,
        ] = await Promise.all([
          entertainmentService.getAll(controller.signal),
          categoryService.getAll(controller.signal),
          floorService.getAll(controller.signal),
          mapNodeService.getAll(controller.signal),
        ]);

        if (controller.signal.aborted) return;

        setEntertainmentItems(entertainmentData);
        setCategories(categoryData);
        setFloors(floorData);
        setMapNodes(mapNodeData);

        setLoaded(true);
      } catch (err) {
        if (controller.signal.aborted) return;

        setError(
          getErrorMessage(
            err,
            "Unable to load entertainment information."
          )
        );
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    void loadData();

    return () => controller.abort();
  }, [refreshKey]);

  // Entertainment categories

  const entertainmentCategories = useMemo(
    () =>
      categories.filter(
        (category) =>
          category.categoryType === "Entertainment"
      ),
    [categories]
  );

  // Search and filters

  const filteredEntertainment = useMemo(() => {
    const query = search.trim().toLowerCase();

    return entertainmentItems.filter((item) => {
      const matchesSearch =
        !query ||
        [
          item.name,
          item.unitNumber,
          item.categoryName,
          String(item.id),
        ].some((value) =>
          (value ?? "").toLowerCase().includes(query)
        );

      const matchesCategory =
        categoryFilter === "all" ||
        item.categoryId === Number(categoryFilter);

      const matchesFloor =
        floorFilter === "all" ||
        item.floorId === Number(floorFilter);

      return (
        matchesSearch &&
        matchesCategory &&
        matchesFloor
      );
    });
  }, [
    entertainmentItems,
    search,
    categoryFilter,
    floorFilter,
  ]);

  // Statistics

  const floorsWithEntertainment = new Set(
    entertainmentItems
      .map((item) => item.floorId)
      .filter((floorId) =>
        floors.some((floor) => floor.id === floorId)
      )
  ).size;

  const assignedNodes = entertainmentItems.filter(
    (item) => item.mapNodeId != null
  ).length;

  const canManage = loaded && !loading && !error;

  // Add entertainment

  function handleAdd() {
    if (!canManage) return;

    setEditingItem(null);
    setFormError("");
    setSuccess("");

    uploadedImageRef.current = null;

    setShowForm(true);
  }

  // Edit entertainment

  function handleEdit(item: Entertainment) {
    if (!canManage) return;

    setEditingItem(item);
    setFormError("");
    setSuccess("");

    uploadedImageRef.current = null;

    setShowForm(true);
  }

  function handleCloseForm() {
    if (savingRef.current) return;

    setShowForm(false);
    setEditingItem(null);
    setFormError("");

    uploadedImageRef.current = null;
  }

  // Create or update entertainment

  async function handleSave(
    data: CreateEntertainmentRequest,
    file: File | null
  ) {
    if (savingRef.current) return;

    savingRef.current = true;
    setSaving(true);
    setFormError("");

    try {
      let imageUrl = data.imageUrl;

      if (file) {
        if (uploadedImageRef.current?.file === file) {
          imageUrl =
            uploadedImageRef.current.imageUrl;
        } else {
          const uploadResult =
            await imageService.upload(
              file,
              "entertainment"
            );

          imageUrl = uploadResult.imageUrl;

          uploadedImageRef.current = {
            file,
            imageUrl,
          };
        }
      }

      const payload: CreateEntertainmentRequest = {
        ...data,
        imageUrl,
      };

      if (editingItem) {
        await entertainmentService.update(
          editingItem.id,
          payload
        );

        setSuccess(
          "Entertainment venue updated successfully."
        );
      } else {
        await entertainmentService.create(payload);

        setSuccess(
          "Entertainment venue added successfully."
        );
      }

      setShowForm(false);
      setEditingItem(null);

      uploadedImageRef.current = null;

      setLoading(true);
      setRefreshKey((previous) => previous + 1);
    } catch (err) {
      setFormError(
        getErrorMessage(
          err,
          "Unable to save entertainment venue."
        )
      );
    } finally {
      savingRef.current = false;
      setSaving(false);
    }
  }

  // Delete entertainment

  function handleDeleteRequest(item: Entertainment) {
    if (!canManage) return;

    setDeletingItem(item);
    setDeleteError("");
    setSuccess("");
  }

  async function handleDelete() {
    if (!deletingItem || deletingRef.current) return;

    deletingRef.current = true;
    setDeleting(true);
    setDeleteError("");

    try {
      await entertainmentService.remove(
        deletingItem.id
      );

      setSuccess(
        "Entertainment venue deleted successfully."
      );

      setDeletingItem(null);

      setLoading(true);
      setRefreshKey((previous) => previous + 1);
    } catch (err) {
      setDeleteError(
        getErrorMessage(
          err,
          "Unable to delete entertainment venue."
        )
      );
    } finally {
      deletingRef.current = false;
      setDeleting(false);
    }
  }

  return (
    <div className="min-w-0 space-y-6">
      {/* Page Header */}

      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 sm:text-3xl">
            Entertainment Management
          </h1>

          <p className="mt-2 text-base text-slate-500">
            Manage cinemas, gaming zones and
            entertainment venues.
          </p>
        </div>

        <button
          onClick={handleAdd}
          disabled={!canManage}
          className="flex shrink-0 items-center justify-center gap-2 rounded-lg bg-blue-600 px-5 py-3 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-50"
        >
          <Plus size={20} />

          Add Entertainment
        </button>
      </div>

      {/* Statistics */}

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <StatCard
          title="Total Entertainment"
          value={
            loaded ? entertainmentItems.length : "—"
          }
          icon={Gamepad2}
          iconColor="text-blue-600"
          iconBackground="bg-blue-100"
        />

        <StatCard
          title="Entertainment Categories"
          value={
            loaded
              ? entertainmentCategories.length
              : "—"
          }
          icon={Layers}
          iconColor="text-purple-600"
          iconBackground="bg-purple-100"
        />

        <StatCard
          title="Floors with Entertainment"
          value={
            loaded ? floorsWithEntertainment : "—"
          }
          icon={Building2}
          iconColor="text-orange-600"
          iconBackground="bg-orange-100"
        />

        <StatCard
          title="Nodes Assigned"
          value={loaded ? assignedNodes : "—"}
          icon={MapPin}
          iconColor="text-emerald-600"
          iconBackground="bg-emerald-100"
        />
      </div>

      {/* Success Message */}

      {success && (
        <div
          role="status"
          className="flex items-center gap-3 rounded-xl border border-emerald-200 bg-emerald-50 p-4 text-sm text-emerald-700"
        >
          <CheckCircle2
            size={20}
            className="shrink-0"
          />

          <span className="flex-1">{success}</span>

          <button
            aria-label="Dismiss success message"
            onClick={() => setSuccess("")}
          >
            <X size={18} />
          </button>
        </div>
      )}

      {/* Error Message */}

      {error && (
        <div
          role="alert"
          className="flex flex-wrap items-center gap-3 rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700"
        >
          <AlertCircle
            size={20}
            className="shrink-0"
          />

          <span className="flex-1">{error}</span>

          <button
            onClick={() =>
              setRefreshKey((previous) => previous + 1)
            }
            className="rounded-lg border border-red-300 px-3 py-2 font-medium hover:bg-red-100"
          >
            Try Again
          </button>
        </div>
      )}

      {/* Entertainment Section */}

      <section className="min-w-0 overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div className="space-y-4 p-4 sm:p-5">
          <div className="flex items-center justify-between gap-3">
            <div>
              <h2 className="text-lg font-bold text-slate-900">
                All Entertainment
              </h2>

              <p className="mt-1 text-sm text-slate-500">
                View and manage entertainment records.
              </p>
            </div>

            <button
              title="Refresh"
              aria-label="Refresh entertainment"
              disabled={loading}
              onClick={() =>
                setRefreshKey(
                  (previous) => previous + 1
                )
              }
              className="rounded-lg border border-slate-200 p-2.5 text-slate-600 hover:bg-slate-50"
            >
              <RefreshCw
                size={18}
                className={
                  loading ? "animate-spin" : ""
                }
              />
            </button>
          </div>

          {/* Search and Filters */}

          <div className="grid grid-cols-1 gap-3 md:grid-cols-2 xl:grid-cols-4">
            <div className="relative md:col-span-2">
              <Search
                size={19}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
              />

              <input
                aria-label="Search entertainment"
                value={search}
                onChange={(e) =>
                  setSearch(e.target.value)
                }
                placeholder="Search entertainment..."
                className="w-full rounded-lg border border-slate-300 py-2.5 pl-10 pr-4 text-base outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
              />
            </div>

            <select
              aria-label="Filter by category"
              value={categoryFilter}
              onChange={(e) =>
                setCategoryFilter(e.target.value)
              }
              className="min-w-0 rounded-lg border border-slate-300 bg-white px-3 py-2.5 text-base outline-none focus:border-blue-500"
            >
              <option value="all">
                All Categories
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

            <select
              aria-label="Filter by floor"
              value={floorFilter}
              onChange={(e) =>
                setFloorFilter(e.target.value)
              }
              className="min-w-0 rounded-lg border border-slate-300 bg-white px-3 py-2.5 text-base outline-none focus:border-blue-500"
            >
              <option value="all">
                All Floors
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

          {(search ||
            categoryFilter !== "all" ||
            floorFilter !== "all") && (
            <button
              onClick={() => {
                setSearch("");
                setCategoryFilter("all");
                setFloorFilter("all");
              }}
              className="text-sm font-medium text-blue-600 hover:underline"
            >
              Clear filters
            </button>
          )}
        </div>

        {/* Loading State */}

        {loading ? (
          <div className="flex flex-col items-center justify-center gap-3 py-16">
            <Loader2
              size={32}
              className="animate-spin text-blue-600"
            />

            <p className="text-sm text-slate-500">
              Loading entertainment...
            </p>
          </div>
        ) : error ? (
          <div className="border-t border-slate-100 px-5 py-12 text-center text-sm text-slate-500">
            Entertainment records are currently
            unavailable.
          </div>
        ) : (
          <EntertainmentTable
            entertainmentItems={filteredEntertainment}
            floors={floors}
            onView={setViewingItem}
            onEdit={handleEdit}
            onDelete={handleDeleteRequest}
          />
        )}

        {!loading && !error && (
          <div className="border-t border-slate-200 px-5 py-4 text-sm text-slate-500">
            Showing {filteredEntertainment.length} of{" "}
            {entertainmentItems.length} entertainment
            venues
          </div>
        )}
      </section>

      {/* Add and Edit Modal */}

      {showForm && (
        <EntertainmentForm
          key={editingItem?.id ?? "new"}
          entertainment={editingItem}
          categories={categories}
          floors={floors}
          mapNodes={mapNodes}
          saving={saving}
          error={formError}
          onClose={handleCloseForm}
          onSubmit={handleSave}
        />
      )}

      {/* Details Modal */}

      {viewingItem && (
        <EntertainmentDetailsModal
          key={viewingItem.id}
          entertainment={viewingItem}
          onClose={() => setViewingItem(null)}
        />
      )}

      {/* Delete Confirmation Modal */}

      {deletingItem && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4">
          <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="delete-entertainment-title"
            className="w-full max-w-md rounded-2xl bg-white p-6 shadow-xl"
          >
            <div className="mb-4 flex h-12 w-12 items-center justify-center rounded-full bg-red-100 text-red-600">
              <Trash2 size={24} />
            </div>

            <h2
              id="delete-entertainment-title"
              className="text-xl font-bold text-slate-900"
            >
              Delete Entertainment?
            </h2>

            <p className="mt-3 break-words text-base text-slate-600">
              Are you sure you want to delete{" "}
              <strong>{deletingItem.name}</strong>?
              This action cannot be undone.
            </p>

            {deleteError && (
              <div
                role="alert"
                className="mt-4 rounded-lg bg-red-50 p-3 text-sm text-red-700"
              >
                {deleteError}
              </div>
            )}

            <div className="mt-6 flex justify-end gap-3">
              <button
                disabled={deleting}
                onClick={() => setDeletingItem(null)}
                className="rounded-lg border border-slate-300 px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
              >
                Cancel
              </button>

              <button
                disabled={deleting}
                onClick={handleDelete}
                className="flex items-center gap-2 rounded-lg bg-red-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-red-700 disabled:opacity-60"
              >
                {deleting && (
                  <Loader2
                    size={17}
                    className="animate-spin"
                  />
                )}

                {deleting ? "Deleting..." : "Delete"}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}