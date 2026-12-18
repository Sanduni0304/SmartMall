import {
    useEffect,
    useMemo,
    useRef,
    useState,
} from "react";

import axios from "axios";

import {
    Building2,
    Layers,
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

import FacilityForm from "../../components/facilities/FacilityForm";
import FacilityTable from "../../components/facilities/FacilityTable";
import FacilityDetailsModal from "../../components/facilities/FacilityDetailsModal";

import { facilityService } from "../../services/facilityService";
import { floorService } from "../../services/floorService";
import { mapNodeService } from "../../services/mapNodeService";
import { imageService } from "../../services/imageService";

import type {
    Facility,
    CreateFacilityRequest,
} from "../../types/facility";

import type { Floor } from "../../types/floor";
import type { MapNode } from "../../types/mapNode";

// API ERROR HANDLING

function getErrorMessage(error: unknown): string {

    if (axios.isAxiosError(error)) {

        const status = error.response?.status;
        const data = error.response?.data;

        if (status === 401) {
            return "Your session has expired. Please log in again.";
        }

        if (status === 403) {
            return "You do not have permission to perform this action.";
        }

        if (data?.errors && typeof data.errors === "object") {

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
            return "This facility cannot be modified because of related records.";
        }

        if (status && status >= 500) {
            return "A server error occurred. Please try again.";
        }

        if (!error.response) {
            return "Unable to connect to the server.";
        }
    }

    if (error instanceof Error) {
        return error.message;
    }

    return "Something went wrong. Please try again.";
}

export default function FacilityManagement() {

    // DATABASE DATA

    const [facilities, setFacilities] =
        useState<Facility[]>([]);

    const [floors, setFloors] =
        useState<Floor[]>([]);

    const [mapNodes, setMapNodes] =
        useState<MapNode[]>([]);

    // PAGE STATE

    const [loading, setLoading] = useState(true);
    const [loaded, setLoaded] = useState(false);

    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const [refreshKey, setRefreshKey] = useState(0);

    // SEARCH AND FILTERS

    const [searchTerm, setSearchTerm] = useState("");
    const [selectedFloor, setSelectedFloor] = useState("");

    // FORM STATE

    const [showForm, setShowForm] = useState(false);

    const [editingFacility, setEditingFacility] =
        useState<Facility | null>(null);

    const [viewingFacility, setViewingFacility] =
        useState<Facility | null>(null);

    const [deletingFacility, setDeletingFacility] =
        useState<Facility | null>(null);

    const [saving, setSaving] = useState(false);
    const [deleting, setDeleting] = useState(false);

    const [formError, setFormError] = useState("");
    const [deleteError, setDeleteError] = useState("");

    // PREVENT DUPLICATE REQUESTS

    const savingRef = useRef(false);
    const deletingRef = useRef(false);

    // CACHE UPLOADED IMAGE IF SAVE FAILS

    const uploadedImageRef = useRef<{
        file: File;
        url: string;
    } | null>(null);

    // LOAD FACILITIES, FLOORS AND MAP NODES

    useEffect(() => {

        const controller = new AbortController();

        const loadData = async () => {

            setLoading(true);
            setLoaded(false);
            setError("");

            try {

                const [
                    facilityData,
                    floorData,
                    mapNodeData,
                ] = await Promise.all([
                    facilityService.getAll(controller.signal),
                    floorService.getAll(controller.signal),
                    mapNodeService.getAll(controller.signal),
                ]);

                if (controller.signal.aborted) return;

                setFacilities(facilityData);
                setFloors(floorData);
                setMapNodes(mapNodeData);
                setLoaded(true);

            } catch (error) {

                if (controller.signal.aborted) return;

                setError(getErrorMessage(error));

            } finally {

                if (!controller.signal.aborted) {
                    setLoading(false);
                }
            }
        };

        void loadData();

        return () => controller.abort();

    }, [refreshKey]);

    // AUTOMATICALLY HIDE SUCCESS MESSAGE

    useEffect(() => {

        if (!success) return;

        const timer = window.setTimeout(
            () => setSuccess(""),
            4000
        );

        return () => window.clearTimeout(timer);

    }, [success]);

    // SEARCH AND FILTER

    const filteredFacilities = useMemo(() => {

        const search = searchTerm.trim().toLowerCase();

        return facilities.filter((facility) => {

            const floorName =
                floors.find(
                    (floor) => floor.id === facility.floorId
                )?.name ?? "";

            const matchesSearch =
                facility.name.toLowerCase().includes(search) ||
                String(facility.id).includes(search) ||
                floorName.toLowerCase().includes(search);

            const matchesFloor =
                selectedFloor === "" ||
                facility.floorId === Number(selectedFloor);

            return matchesSearch && matchesFloor;

        });

    }, [facilities, floors, searchTerm, selectedFloor]);

    // STATISTICS

    const totalFacilities = facilities.length;

    const floorsWithFacilities = new Set(
        facilities
            .map((facility) => facility.floorId)
            .filter((id) => id != null)
    ).size;

    const nodesAssigned = facilities.filter(
        (facility) => facility.mapNodeId != null
    ).length;

    const canManage = loaded && !loading && !error;

    // REFRESH DATA

    const refreshData = () => {
        setRefreshKey((previous) => previous + 1);
    };

    // OPEN ADD FORM

    const handleAdd = () => {

        if (!canManage) return;

        setEditingFacility(null);
        setFormError("");
        uploadedImageRef.current = null;
        setShowForm(true);
    };

    // OPEN EDIT FORM

    const handleEdit = (facility: Facility) => {

        if (!canManage) return;

        setEditingFacility(facility);
        setFormError("");
        uploadedImageRef.current = null;
        setShowForm(true);
    };

    // CLOSE FORM

    const handleCloseForm = () => {

        if (savingRef.current) return;

        setShowForm(false);
        setEditingFacility(null);
        setFormError("");
        uploadedImageRef.current = null;
    };

    // CREATE OR UPDATE FACILITY

    const handleSave = async (
        data: CreateFacilityRequest,
        file: File | null
    ): Promise<void> => {

        if (savingRef.current) return;

        savingRef.current = true;
        setSaving(true);
        setFormError("");

        try {

            let iconUrl = data.iconUrl;

            // UPLOAD IMAGE TO SUPABASE

            if (file) {

                if (uploadedImageRef.current?.file === file) {

                    iconUrl = uploadedImageRef.current.url;

                } else {

                    const uploaded = await imageService.upload(
                        file,
                        "facilities"
                    );

                    iconUrl = uploaded.imageUrl;

                    uploadedImageRef.current = {
                        file,
                        url: iconUrl,
                    };
                }
            }

            const request: CreateFacilityRequest = {
                ...data,
                iconUrl,
            };

            // UPDATE FACILITY

            if (editingFacility) {

                await facilityService.update(
                    editingFacility.id,
                    request
                );

                setSuccess(
                    "Facility updated successfully."
                );

            } else {

                // CREATE FACILITY

                await facilityService.create(request);

                setSuccess(
                    "Facility added successfully."
                );
            }

            setShowForm(false);
            setEditingFacility(null);
            uploadedImageRef.current = null;

            refreshData();

        } catch (error) {

            setFormError(getErrorMessage(error));

        } finally {

            savingRef.current = false;
            setSaving(false);
        }
    };

    // OPEN DELETE CONFIRMATION

    const handleDeleteClick = (facility: Facility) => {

        if (!canManage) return;

        setDeletingFacility(facility);
        setDeleteError("");
    };

    // DELETE FACILITY

    const handleDelete = async () => {

        if (!deletingFacility || deletingRef.current) return;

        deletingRef.current = true;
        setDeleting(true);
        setDeleteError("");

        try {

            await facilityService.remove(
                deletingFacility.id
            );

            setDeletingFacility(null);

            setSuccess(
                "Facility deleted successfully."
            );

            refreshData();

        } catch (error) {

            setDeleteError(getErrorMessage(error));

        } finally {

            deletingRef.current = false;
            setDeleting(false);
        }
    };

    return (
        <div className="space-y-6">

            {/* PAGE HEADER */}

            <div
                className="flex flex-col gap-4
                           sm:flex-row sm:items-center
                           sm:justify-between"
            >
                <div>
                    <h1 className="text-2xl font-bold text-slate-900">
                        Facility Management
                    </h1>

                    <p className="mt-1 text-sm text-slate-500">
                        Manage mall facilities and navigation locations.
                    </p>
                </div>

                <button
                    type="button"
                    disabled={!canManage}
                    onClick={handleAdd}
                    className="inline-flex items-center
                               justify-center gap-2 rounded-lg
                               bg-blue-600 px-5 py-3
                               text-sm font-semibold text-white
                               hover:bg-blue-700
                               disabled:opacity-50"
                >
                    <Plus size={19} />
                    Add Facility
                </button>
            </div>

            {/* STATISTICS */}

           {/* STATISTICS */}

{/* STATISTICS */}

<div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">

        <StatCard
        title="Total Facilities"
        value={loaded ? totalFacilities : "—"}
        icon={Building2}
        iconColor="text-blue-600"
        iconBackground="bg-blue-100"
         />

        <StatCard
        title="Floors with Facilities"
        value={loaded ? floorsWithFacilities : "—"}
        icon={Layers}
        iconColor="text-orange-600"
        iconBackground="bg-orange-100"
       />

        <StatCard
        title="Nodes Assigned"
        value={loaded ? nodesAssigned : "—"}
        icon={MapPin}
        iconColor="text-emerald-600"
        iconBackground="bg-emerald-100"
        />

</div>
            {/* SUCCESS MESSAGE */}

            {success && (
                <div
                    role="status"
                    className="flex items-center gap-3
                               rounded-xl border border-emerald-200
                               bg-emerald-50 p-4 text-sm
                               text-emerald-700"
                >
                    <CheckCircle2 size={20} />

                    <span className="flex-1">
                        {success}
                    </span>

                    <button
                        type="button"
                        aria-label="Dismiss success message"
                        onClick={() => setSuccess("")}
                    >
                        <X size={18} />
                    </button>
                </div>
            )}

            {/* ERROR MESSAGE */}

            {error && (
                <div
                    role="alert"
                    className="flex items-center gap-3
                               rounded-xl border border-red-200
                               bg-red-50 p-4 text-sm text-red-700"
                >
                    <AlertCircle size={20} />

                    <span className="flex-1">
                        {error}
                    </span>

                    <button
                        type="button"
                        onClick={refreshData}
                        className="font-semibold underline"
                    >
                        Retry
                    </button>
                </div>
            )}

            {/* FACILITIES SECTION */}

            <div
                className="overflow-hidden rounded-xl border
                           border-slate-200 bg-white shadow-sm"
            >

                {/* TABLE HEADER */}

                <div className="space-y-4 p-5">

                    <div className="flex items-center justify-between">

                        <div>
                            <h2 className="text-lg font-bold text-slate-900">
                                All Facilities
                            </h2>

                            <p className="mt-1 text-sm text-slate-500">
                                View and manage facility records.
                            </p>
                        </div>

                        <button
                            type="button"
                            disabled={loading}
                            title="Refresh facilities"
                            aria-label="Refresh facilities"
                            onClick={refreshData}
                            className="rounded-lg border
                                       border-slate-300 p-3
                                       text-slate-600
                                       hover:bg-slate-50
                                       disabled:opacity-50"
                        >
                            <RefreshCw
                                size={18}
                                className={
                                    loading ? "animate-spin" : ""
                                }
                            />
                        </button>

                    </div>

                    {/* SEARCH AND FLOOR FILTER */}

                    <div className="flex flex-col gap-3 sm:flex-row">

                        <div className="relative flex-1">

                            <Search
                                size={19}
                                className="absolute left-3 top-1/2
                                           -translate-y-1/2
                                           text-slate-400"
                            />

                            <input
                                type="search"
                                aria-label="Search facilities"
                                value={searchTerm}
                                placeholder="Search facilities..."
                                onChange={(event) =>
                                    setSearchTerm(event.target.value)
                                }
                                className="w-full rounded-lg border
                                           border-slate-300 py-3
                                           pl-10 pr-4 text-sm
                                           outline-none
                                           focus:border-blue-500
                                           focus:ring-2
                                           focus:ring-blue-100"
                            />

                        </div>

                        <select
                            aria-label="Filter by floor"
                            value={selectedFloor}
                            onChange={(event) =>
                                setSelectedFloor(event.target.value)
                            }
                            className="rounded-lg border
                                       border-slate-300 bg-white
                                       px-4 py-3 text-sm
                                       text-slate-700 outline-none
                                       focus:border-blue-500
                                       sm:min-w-44"
                        >
                            <option value="">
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
                </div>

                {/* LOADING / TABLE */}

                {loading ? (

                    <div className="flex flex-col items-center py-16">

                        <Loader2
                            size={32}
                            className="animate-spin text-blue-600"
                        />

                        <p className="mt-3 text-sm text-slate-500">
                            Loading facilities...
                        </p>

                    </div>

                ) : error ? (

                    <div className="p-10 text-center text-sm text-slate-500">
                        Unable to load facilities.
                        Please refresh and try again.
                    </div>

                ) : (

                    <FacilityTable
                        facilities={filteredFacilities}
                        floors={floors}
                        onView={setViewingFacility}
                        onEdit={handleEdit}
                        onDelete={handleDeleteClick}
                    />

                )}

                {/* TABLE FOOTER */}

                {!loading && loaded && !error && (
                    <div
                        className="border-t border-slate-200
                                   px-5 py-4 text-sm text-slate-500"
                    >
                        Showing {filteredFacilities.length} of{" "}
                        {facilities.length} facilities
                    </div>
                )}

            </div>

            {/* ADD / EDIT MODAL */}

            {showForm && (
                <FacilityForm
                    key={editingFacility?.id ?? "new"}
                    facility={editingFacility}
                    floors={floors}
                    mapNodes={mapNodes}
                    saving={saving}
                    error={formError}
                    onClose={handleCloseForm}
                    onSubmit={handleSave}
                />
            )}

            {/* DETAILS MODAL */}

            {viewingFacility && (
                <FacilityDetailsModal
                    facility={viewingFacility}
                    floors={floors}
                    mapNodes={mapNodes}
                    onClose={() => setViewingFacility(null)}
                />
            )}

            {/* DELETE CONFIRMATION MODAL */}

            {deletingFacility && (
                <div
                    className="fixed inset-0 z-50 flex
                               items-center justify-center
                               bg-black/50 p-4"
                >
                    <div
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="delete-facility-title"
                        className="w-full max-w-md rounded-2xl
                                   bg-white p-6 shadow-xl"
                    >

                        <div
                            className="mb-4 flex h-12 w-12
                                       items-center justify-center
                                       rounded-full bg-red-100"
                        >
                            <Trash2
                                size={23}
                                className="text-red-600"
                            />
                        </div>

                        <h2
                            id="delete-facility-title"
                            className="text-xl font-bold text-slate-900"
                        >
                            Delete Facility
                        </h2>

                        <p className="mt-2 text-sm text-slate-600">
                            Are you sure you want to delete{" "}
                            <strong>
                                {deletingFacility.name}
                            </strong>
                            ? This action cannot be undone.
                        </p>

                        {deleteError && (
                            <div
                                role="alert"
                                className="mt-4 rounded-lg
                                           bg-red-50 p-3
                                           text-sm text-red-700"
                            >
                                {deleteError}
                            </div>
                        )}

                        <div className="mt-6 flex justify-end gap-3">

                            <button
                                type="button"
                                disabled={deleting}
                                onClick={() => {
                                    setDeletingFacility(null);
                                    setDeleteError("");
                                }}
                                className="rounded-lg border
                                           border-slate-300 px-4 py-2.5
                                           text-sm font-semibold
                                           text-slate-700
                                           hover:bg-slate-50"
                            >
                                Cancel
                            </button>

                            <button
                                type="button"
                                disabled={deleting}
                                onClick={handleDelete}
                                className="inline-flex items-center
                                           gap-2 rounded-lg bg-red-600
                                           px-4 py-2.5 text-sm
                                           font-semibold text-white
                                           hover:bg-red-700
                                           disabled:opacity-60"
                            >
                                {deleting ? (
                                    <Loader2
                                        size={17}
                                        className="animate-spin"
                                    />
                                ) : (
                                    <Trash2 size={17} />
                                )}

                                {deleting
                                    ? "Deleting..."
                                    : "Delete Facility"}
                            </button>

                        </div>

                    </div>
                </div>
            )}

        </div>
    );
}