import {
  useEffect,
  useMemo,
  useRef,
  useState,
} from "react";

import axios from "axios";

import {
  Store,
  Layers,
  Building2,
  Navigation,
  Plus,
  Search,
  RefreshCw,
  LoaderCircle,
  AlertCircle,
  CheckCircle2,
  Trash2,
} from "lucide-react";

import StatCard from "../../components/dashboard/StatCard";

import ShopForm from "../../components/shops/ShopForm";
import ShopTable from "../../components/shops/ShopTable";
import ShopDetailsModal from "../../components/shops/ShopDetailsModal";

import { shopService } from "../../services/shopService";
import { categoryService } from "../../services/categoryService";
import { floorService } from "../../services/floorService";
import { mapNodeService } from "../../services/mapNodeService";
import { imageService } from "../../services/imageService";

import type {
  Shop,
  CreateShopRequest,
} from "../../types/shop";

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

    if (typeof data === "string" && data.trim()) {
      return data;
    }

    if (status === 409) {
      return "This operation conflicts with existing mall records.";
    }

    if (!error.response) {
      return "Unable to connect to the server.";
    }
  }

  return fallback;
}

export default function ShopsManagement() {

  // Database Records

  const [shops, setShops] = useState<Shop[]>([]);

  const [categories, setCategories] =
    useState<Category[]>([]);

  const [floors, setFloors] =
    useState<Floor[]>([]);

  const [mapNodes, setMapNodes] =
    useState<MapNode[]>([]);

  // Loading and Messages

  const [loading, setLoading] = useState(true);
  const [loaded, setLoaded] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  const [refreshKey, setRefreshKey] =
    useState(0);

  // Search and Filters

  const [search, setSearch] = useState("");

  const [categoryFilter, setCategoryFilter] =
    useState("All");

  const [floorFilter, setFloorFilter] =
    useState("All");

  // Add and Edit Form

  const [showForm, setShowForm] =
    useState(false);

  const [editingShop, setEditingShop] =
    useState<Shop | null>(null);

  const [saving, setSaving] = useState(false);
  const [formError, setFormError] = useState("");

  // Reuse uploaded image if shop saving fails

  const uploadedImageRef = useRef<{
    file: File;
    url: string;
  } | null>(null);

  const savingRef = useRef(false);
  const deletingRef = useRef(false);

  // View Shop Details

  const [viewingShop, setViewingShop] =
    useState<Shop | null>(null);

  // Delete Confirmation

  const [deletingShop, setDeletingShop] =
    useState<Shop | null>(null);

  const [deleting, setDeleting] =
    useState(false);

  const [deleteError, setDeleteError] =
    useState("");

  // Load All Data

  useEffect(() => {
    const controller = new AbortController();

    const loadData = async () => {
      try {
        setLoading(true);
        setError("");

        const [
          shopData,
          categoryData,
          floorData,
          nodeData,
        ] = await Promise.all([
          shopService.getAll(controller.signal),
          categoryService.getAll(controller.signal),
          floorService.getAll(controller.signal),
          mapNodeService.getAll(controller.signal),
        ]);

        if (!controller.signal.aborted) {
          setShops(shopData);
          setCategories(categoryData);
          setFloors(floorData);
          setMapNodes(nodeData);
          setLoaded(true);
        }

      } catch (err) {
        if (!controller.signal.aborted) {
          setError(
            getErrorMessage(
              err,
              "Unable to load shop information."
            )
          );
        }

      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void loadData();

    return () => controller.abort();

  }, [refreshKey]);

  // Automatically clear success messages

  useEffect(() => {
    if (!success) return;

    const timeout = window.setTimeout(() => {
      setSuccess("");
    }, 4000);

    return () => window.clearTimeout(timeout);

  }, [success]);

  // Shop Categories Only

  const shopCategories = useMemo(
    () =>
      categories.filter(
        (category) =>
          category.categoryType === "Shop"
      ),
    [categories]
  );

  // Search and Filter Shops

  const filteredShops = useMemo(() => {

    const keyword = search.trim().toLowerCase();

    return shops.filter((shop) => {

      const matchesSearch =
        shop.name.toLowerCase().includes(keyword) ||
        shop.unitNumber.toLowerCase().includes(keyword) ||
        (shop.categoryName || "")
          .toLowerCase()
          .includes(keyword) ||
        String(shop.id).includes(keyword);

      const matchesCategory =
        categoryFilter === "All" ||
        String(shop.categoryId) === categoryFilter;

      const matchesFloor =
        floorFilter === "All" ||
        String(shop.floorId) === floorFilter;

      return (
        matchesSearch &&
        matchesCategory &&
        matchesFloor
      );
    });

  }, [
    shops,
    search,
    categoryFilter,
    floorFilter,
  ]);

  // Statistics

  const stats = [
    {
      title: "Total Shops",
      value: loaded ? shops.length : "—",
      icon: Store,
      iconColor: "text-blue-600",
      iconBackground: "bg-blue-100",
    },
    {
      title: "Shop Categories",
      value: loaded ? shopCategories.length : "—",
      icon: Layers,
      iconColor: "text-violet-600",
      iconBackground: "bg-violet-100",
    },
    {
      title: "Floors with Shops",
      value: loaded
        ? new Set(
            shops.map((shop) => shop.floorId)
          ).size
        : "—",
      icon: Building2,
      iconColor: "text-orange-600",
      iconBackground: "bg-orange-100",
    },
    {
      title: "Nodes Assigned",
      value: loaded
        ? shops.filter(
            (shop) => shop.mapNodeId !== null
          ).length
        : "—",
      icon: Navigation,
      iconColor: "text-emerald-600",
      iconBackground: "bg-emerald-100",
    },
  ];

  const refreshShops = () => {
    setRefreshKey((previous) => previous + 1);
  };

  // Add Shop

  const handleAdd = () => {
    uploadedImageRef.current = null;
    setEditingShop(null);
    setFormError("");
    setShowForm(true);
  };

  // Edit Shop

  const handleEdit = (shop: Shop) => {
    uploadedImageRef.current = null;
    setEditingShop(shop);
    setFormError("");
    setShowForm(true);
  };

  // Close Form

  const handleCloseForm = () => {
    if (savingRef.current) return;

    setShowForm(false);
    setEditingShop(null);
    setFormError("");
    uploadedImageRef.current = null;
  };

  // Create or Update Shop

  const handleSave = async (
    data: CreateShopRequest,
    imageFile: File | null
  ) => {
    if (savingRef.current) return;

    savingRef.current = true;

    try {
      setSaving(true);
      setFormError("");
      setSuccess("");

      let imageUrl = data.imageUrl;

      // Upload image to Supabase

      if (imageFile) {

        if (
          uploadedImageRef.current?.file === imageFile
        ) {
          imageUrl = uploadedImageRef.current.url;
        } else {
          const uploadedImage =
            await imageService.upload(
              imageFile,
              "shops"
            );

          imageUrl = uploadedImage.imageUrl;

          uploadedImageRef.current = {
            file: imageFile,
            url: imageUrl,
          };
        }

      }

      // Prepare shop data

      const shopData: CreateShopRequest = {
        ...data,
        imageUrl,
      };

      // Update Existing Shop

      if (editingShop) {

        await shopService.update(
          editingShop.id,
          {
            ...shopData,
            id: editingShop.id,
          }
        );

        setSuccess(
          "Shop updated successfully."
        );

      } else {

        // Create New Shop

        await shopService.create(shopData);

        setSuccess(
          "Shop created successfully."
        );

      }

      setShowForm(false);
      setEditingShop(null);

      uploadedImageRef.current = null;

      refreshShops();

    } catch (err) {

      setFormError(
        getErrorMessage(
          err,
          "Unable to save shop."
        )
      );

    } finally {
      savingRef.current = false;
      setSaving(false);
    }
  };

  // Delete Request

  const handleDeleteRequest = (shop: Shop) => {
    setDeletingShop(shop);
    setDeleteError("");
  };

  // Confirm Delete

  const handleConfirmDelete = async () => {

    if (!deletingShop || deletingRef.current) {
      return;
    }

    deletingRef.current = true;

    try {
      setDeleting(true);
      setDeleteError("");
      setSuccess("");

      await shopService.remove(deletingShop.id);

      setDeletingShop(null);

      setSuccess(
        "Shop deleted successfully."
      );

      refreshShops();

    } catch (err) {

      setDeleteError(
        getErrorMessage(
          err,
          "Unable to delete shop."
        )
      );

    } finally {
      deletingRef.current = false;
      setDeleting(false);
    }
  };

  return (
    <div className="min-w-0 space-y-5 sm:space-y-6">

      {/* Page Header */}

      <section className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">

        <div>

          <h1 className="text-2xl font-bold text-slate-900 sm:text-3xl">
            Shop Management
          </h1>

          <p className="mt-2 text-sm text-slate-500">
            Manage mall shops and their information.
          </p>

        </div>

        <button
          type="button"
          disabled={loading || !loaded || !!error}
          onClick={handleAdd}
          className="flex w-full shrink-0 items-center justify-center gap-2 rounded-xl bg-blue-600 px-5 py-3 text-sm font-semibold text-white shadow-sm hover:bg-blue-700 disabled:opacity-50 sm:w-auto"
        >
          <Plus size={20} />
          Add Shop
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
            disabled={loading}
            onClick={refreshShops}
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

      {/* Shop Records */}

      <section className="min-w-0 overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">

        {/* Search and Filters */}

        <div className="flex flex-col gap-3 p-4 xl:flex-row xl:items-center">

          <div className="relative min-w-0 flex-1">

            <Search
              size={19}
              className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"
            />

            <input
              type="search"
              value={search}
              onChange={(e) =>
                setSearch(e.target.value)
              }
              placeholder="Search shops..."
              aria-label="Search shops"
              className="w-full rounded-lg border border-slate-300 py-3 pl-10 pr-4 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100"
            />

          </div>

          <select
            value={categoryFilter}
            onChange={(e) =>
              setCategoryFilter(e.target.value)
            }
            aria-label="Filter by category"
            className="w-full rounded-lg border border-slate-300 bg-white px-4 py-3 text-sm text-slate-700 outline-none focus:border-blue-500 xl:w-48"
          >

            <option value="All">
              All Categories
            </option>

            {shopCategories.map((category) => (
              <option
                key={category.id}
                value={category.id}
              >
                {category.name}
              </option>
            ))}

          </select>

          <select
            value={floorFilter}
            onChange={(e) =>
              setFloorFilter(e.target.value)
            }
            aria-label="Filter by floor"
            className="w-full rounded-lg border border-slate-300 bg-white px-4 py-3 text-sm text-slate-700 outline-none focus:border-blue-500 xl:w-40"
          >

            <option value="All">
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

          <button
            type="button"
            disabled={loading}
            onClick={refreshShops}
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

        {/* Loading State and Table */}

        {loading ? (

          <div
            role="status"
            className="flex items-center justify-center gap-3 border-t border-slate-100 py-16 text-blue-600"
          >

            <LoaderCircle
              size={25}
              className="animate-spin"
            />

            Loading shops...

          </div>

        ) : !loaded ? (

          <div className="border-t border-slate-100 p-8 text-center text-sm text-slate-500">
            Shop data is unavailable.
          </div>

        ) : (

          <ShopTable
            shops={filteredShops}
            floors={floors}
            onView={setViewingShop}
            onEdit={(shop) => {
              if (!error) handleEdit(shop);
            }}
            onDelete={(shop) => {
              if (!error) handleDeleteRequest(shop);
            }}
          />

        )}

        {/* Table Footer */}

        <div className="border-t border-slate-200 px-4 py-4 text-sm text-slate-500">

          {loaded
            ? `Showing ${filteredShops.length} of ${shops.length} shops`
            : "Shop records unavailable"}

        </div>

      </section>

      {/* Add and Edit Modal */}

      {showForm && (
        <ShopForm
          key={editingShop?.id ?? "new"}
          shop={editingShop}
          categories={categories}
          floors={floors}
          mapNodes={mapNodes}
          saving={saving}
          error={formError}
          onClose={handleCloseForm}
          onSubmit={handleSave}
        />
      )}

      {/* View Details Modal */}

      {viewingShop && (
        <ShopDetailsModal
          key={viewingShop.id}
          shop={viewingShop}
          floors={floors}
          onClose={() => setViewingShop(null)}
        />
      )}

      {/* Delete Confirmation Modal */}

      {deletingShop && (

        <div className="fixed inset-0 z-[60] flex items-center justify-center bg-slate-950/50 p-3 backdrop-blur-sm">

          <div
            role="alertdialog"
            aria-modal="true"
            aria-labelledby="delete-shop-title"
            aria-describedby="delete-shop-description"
            className="max-h-[90dvh] w-full max-w-md overflow-y-auto rounded-2xl bg-white p-5 shadow-2xl sm:p-6"
          >

            <div className="mb-4 inline-flex rounded-full bg-red-100 p-4 text-red-600">
              <Trash2 size={28} />
            </div>

            <h2
              id="delete-shop-title"
              className="text-xl font-bold text-slate-900"
            >
              Delete Shop?
            </h2>

            <p
              id="delete-shop-description"
              className="mt-3 break-words text-sm leading-relaxed text-slate-600"
            >
              Are you sure you want to delete{" "}
              <strong>{deletingShop.name}</strong>?
              This action cannot be undone.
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
                  setDeletingShop(null)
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
                  : "Delete Shop"}

              </button>

            </div>

          </div>

        </div>

      )}

    </div>
  );
}