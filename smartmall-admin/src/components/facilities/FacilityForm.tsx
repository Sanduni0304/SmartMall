import { useState } from "react";
import type { FormEvent } from "react";

import {
    X,
    Save,
    Loader2,
} from "lucide-react";

import ImageUploader from "../common/ImageUploader";

import type {
    Facility,
    CreateFacilityRequest,
} from "../../types/facility";

import type { Floor } from "../../types/floor";
import type { MapNode } from "../../types/mapNode";

interface FacilityFormProps {
    facility: Facility | null;
    floors: Floor[];
    mapNodes: MapNode[];
    saving: boolean;
    error: string;
    onClose: () => void;

    onSubmit: (
        data: CreateFacilityRequest,
        file: File | null
    ) => Promise<void>;
}

export default function FacilityForm({
    facility,
    floors,
    mapNodes,
    saving,
    error,
    onClose,
    onSubmit,
}: FacilityFormProps) {

    const isEditing = facility !== null;

    const [formData, setFormData] =
        useState<CreateFacilityRequest>({
            name: facility?.name ?? "",
            iconUrl: facility?.iconUrl ?? "",
            floorId: facility?.floorId ?? 0,
            mapNodeId: facility?.mapNodeId ?? null,
        });

    const [selectedFile, setSelectedFile] =
        useState<File | null>(null);

    const [validationError, setValidationError] =
        useState("");

    // FILTER MAP NODES BY SELECTED FLOOR

    const availableMapNodes = mapNodes.filter(
        (node) => node.floorId === formData.floorId
    );

    // UPDATE FORM FIELD

    const updateField = <
        K extends keyof CreateFacilityRequest
    >(
        field: K,
        value: CreateFacilityRequest[K]
    ) => {
        setFormData((previous) => ({
            ...previous,
            [field]: value,
        }));

        setValidationError("");
    };

    // FORM SUBMISSION

    const handleSubmit = async (
        event: FormEvent<HTMLFormElement>
    ) => {
        event.preventDefault();

        if (saving) return;

        setValidationError("");

        if (!formData.name.trim()) {
            setValidationError(
                "Facility name is required."
            );
            return;
        }

        if (formData.floorId <= 0) {
            setValidationError(
                "Please select a floor."
            );
            return;
        }

        if (
            formData.mapNodeId !== null &&
            !availableMapNodes.some(
                (node) =>
                    node.id === formData.mapNodeId
            )
        ) {
            setValidationError(
                "Please select a valid map node."
            );
            return;
        }

        const request: CreateFacilityRequest = {
            name: formData.name.trim(),
            iconUrl: formData.iconUrl.trim(),
            floorId: formData.floorId,
            mapNodeId: formData.mapNodeId,
        };

        await onSubmit(request, selectedFile);
    };

    const inputClass =
        "w-full rounded-lg border border-slate-300 " +
        "bg-white px-4 py-3 text-base outline-none " +
        "focus:border-blue-500 focus:ring-2 " +
        "focus:ring-blue-100 disabled:bg-slate-100";

    const labelClass =
        "mb-2 block text-sm font-semibold text-slate-700";

    return (
        <div
            className="fixed inset-0 z-50 flex items-center
                       justify-center bg-black/50 p-3 sm:p-6"
        >
            <div
                role="dialog"
                aria-modal="true"
                aria-labelledby="facility-form-title"
                className="max-h-[95dvh] w-full max-w-3xl
                           overflow-y-auto rounded-2xl
                           bg-white shadow-xl"
            >

                {/* HEADER */}

                <div
                    className="flex items-start justify-between
                               border-b border-slate-200 px-6 py-6"
                >
                    <div>
                        <h2
                            id="facility-form-title"
                            className="text-xl font-bold text-slate-900"
                        >
                            {isEditing
                                ? "Edit Facility"
                                : "Add New Facility"}
                        </h2>

                        <p className="mt-1 text-sm text-slate-500">
                            {isEditing
                                ? "Update the facility information."
                                : "Enter the new facility information."}
                        </p>
                    </div>

                    <button
                        type="button"
                        aria-label="Close"
                        disabled={saving}
                        onClick={onClose}
                        className="rounded-lg p-2 text-slate-500
                                   hover:bg-slate-100"
                    >
                        <X size={20} />
                    </button>
                </div>

                {/* FORM */}

                <form onSubmit={handleSubmit}>

                    <fieldset
                        disabled={saving}
                        className="space-y-6 p-6"
                    >

                        {/* ERROR MESSAGE */}

                        {(validationError || error) && (
                            <div
                                role="alert"
                                className="rounded-lg border
                                           border-red-200 bg-red-50
                                           p-3 text-sm text-red-700"
                            >
                                {validationError || error}
                            </div>
                        )}

                        {/* FACILITY ICON */}

                        <ImageUploader
                            imageUrl={formData.iconUrl}
                            selectedFile={selectedFile}
                            disabled={saving}
                            onFileSelect={(file) => {
                                setSelectedFile(file);
                            }}
                            onRemove={() => {
                                setSelectedFile(null);
                                updateField("iconUrl", "");
                            }}
                        />

                        <div
                            className="grid grid-cols-1
                                       gap-x-5 gap-y-5
                                       sm:grid-cols-2"
                        >

                            {/* FACILITY NAME */}

                            <div>
                                <label
                                    htmlFor="facility-name"
                                    className={labelClass}
                                >
                                    Facility Name
                                    <span className="ml-1 text-red-500">
                                        *
                                    </span>
                                </label>

                                <input
                                    id="facility-name"
                                    type="text"
                                    value={formData.name}
                                    maxLength={100}
                                    required
                                    placeholder="Enter facility name"
                                    onChange={(event) =>
                                        updateField(
                                            "name",
                                            event.target.value
                                        )
                                    }
                                    className={inputClass}
                                />
                            </div>

                            {/* FLOOR */}

                            <div>
                                <label
                                    htmlFor="facility-floor"
                                    className={labelClass}
                                >
                                    Floor
                                    <span className="ml-1 text-red-500">
                                        *
                                    </span>
                                </label>

                                <select
                                    id="facility-floor"
                                    value={formData.floorId || ""}
                                    required
                                    onChange={(event) => {
                                        setFormData((previous) => ({
                                            ...previous,
                                            floorId: Number(
                                                event.target.value
                                            ),
                                            mapNodeId: null,
                                        }));

                                        setValidationError("");
                                    }}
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

                            {/* MAP NODE */}

                            <div className="sm:col-span-2">
                                <label
                                    htmlFor="facility-node"
                                    className={labelClass}
                                >
                                    Map Node
                                </label>

                                <select
                                    id="facility-node"
                                    value={formData.mapNodeId ?? ""}
                                    disabled={!formData.floorId}
                                    onChange={(event) =>
                                        updateField(
                                            "mapNodeId",
                                            event.target.value
                                                ? Number(
                                                    event.target.value
                                                )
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
                                            {node.name} (ID: {node.id})
                                        </option>
                                    ))}
                                </select>

                                <p className="mt-2 text-xs text-slate-500">
                                    Select an existing navigation node
                                    on the selected floor.
                                </p>
                            </div>

                        </div>
                    </fieldset>

                    {/* FOOTER */}

                    <div
                        className="flex justify-end gap-3
                                   border-t border-slate-200
                                   px-6 py-4"
                    >
                        <button
                            type="button"
                            disabled={saving}
                            onClick={onClose}
                            className="rounded-lg border
                                       border-slate-300 px-5 py-3
                                       text-sm font-semibold
                                       text-slate-700
                                       hover:bg-slate-50"
                        >
                            Cancel
                        </button>

                        <button
                            type="submit"
                            disabled={saving}
                            className="inline-flex items-center
                                       gap-2 rounded-lg bg-blue-600
                                       px-5 py-3 text-sm font-semibold
                                       text-white hover:bg-blue-700
                                       disabled:opacity-60"
                        >
                            {saving ? (
                                <Loader2
                                    size={17}
                                    className="animate-spin"
                                />
                            ) : (
                                <Save size={17} />
                            )}

                            {saving
                                ? "Saving..."
                                : isEditing
                                    ? "Save Changes"
                                    : "Add Facility"}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
}