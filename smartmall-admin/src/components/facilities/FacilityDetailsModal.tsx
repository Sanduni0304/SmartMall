import {
    X,
    Building2,
    Layers,
    MapPin,
} from "lucide-react";

import type { Facility } from "../../types/facility";
import type { Floor } from "../../types/floor";
import type { MapNode } from "../../types/mapNode";

interface FacilityDetailsModalProps {
    facility: Facility;
    floors: Floor[];
    mapNodes: MapNode[];
    onClose: () => void;
}

export default function FacilityDetailsModal({
    facility,
    floors,
    mapNodes,
    onClose,
}: FacilityDetailsModalProps) {

    const floorName =
        floors.find(
            (floor) => floor.id === facility.floorId
        )?.name ?? "Not assigned";

    const mapNode = mapNodes.find(
        (node) => node.id === facility.mapNodeId
    );

    return (
        <div
            className="fixed inset-0 z-50 flex items-center
                       justify-center bg-black/50 p-4"
        >
            <div
                role="dialog"
                aria-modal="true"
                aria-labelledby="facility-details-title"
                className="max-h-[95dvh] w-full max-w-xl
                           overflow-y-auto rounded-2xl
                           bg-white shadow-xl"
            >

                {/* HEADER */}

                <div
                    className="flex items-start justify-between
                               border-b border-slate-200 p-6"
                >
                    <div>
                        <h2
                            id="facility-details-title"
                            className="text-xl font-bold text-slate-900"
                        >
                            Facility Details
                        </h2>

                        <p className="mt-1 text-sm text-slate-500">
                            View facility information.
                        </p>
                    </div>

                    <button
                        type="button"
                        aria-label="Close"
                        onClick={onClose}
                        className="rounded-lg p-2 text-slate-500
                                   hover:bg-slate-100"
                    >
                        <X size={20} />
                    </button>
                </div>

                {/* CONTENT */}

                <div className="space-y-6 p-6">

                    {/* FACILITY ICON */}

                    <div
                        className="relative flex h-48 items-center
                                   justify-center overflow-hidden
                                   rounded-xl bg-slate-50"
                    >
                        <Building2
                            size={65}
                            className="text-blue-300"
                        />

                        {facility.iconUrl && (
                            <img
                                src={facility.iconUrl}
                                alt={facility.name}
                                className="absolute inset-0 h-full
                                           w-full bg-slate-50
                                           object-contain p-5"
                                onError={(event) => {
                                    event.currentTarget.style.display =
                                        "none";
                                }}
                            />
                        )}
                    </div>

                    {/* NAME */}

                    <div>
                        <h3 className="text-2xl font-bold text-slate-900">
                            {facility.name}
                        </h3>

                        <p className="mt-1 text-sm text-slate-500">
                            Facility ID: {facility.id}
                        </p>
                    </div>

                    {/* DETAILS */}

                    <div className="grid gap-4 sm:grid-cols-2">

                        <div
                            className="rounded-xl border
                                       border-slate-200 p-4"
                        >
                            <Layers
                                size={20}
                                className="mb-3 text-blue-600"
                            />

                            <p className="text-sm text-slate-500">
                                Floor
                            </p>

                            <p className="mt-1 font-semibold text-slate-900">
                                {floorName}
                            </p>
                        </div>

                        <div
                            className="rounded-xl border
                                       border-slate-200 p-4"
                        >
                            <MapPin
                                size={20}
                                className="mb-3 text-blue-600"
                            />

                            <p className="text-sm text-slate-500">
                                Map Node
                            </p>

                            <p className="mt-1 font-semibold text-slate-900">
                                {facility.mapNodeId != null
                                    ? mapNode?.name ??
                                        `Node ${facility.mapNodeId}`
                                    : "Not assigned"}
                            </p>
                        </div>

                    </div>

                    <div
                        className="flex items-center justify-between
                                   rounded-xl bg-slate-50 p-4"
                    >
                        <span className="text-sm font-medium text-slate-700">
                            Navigation Status
                        </span>

                        <span
                            className={`rounded-full px-3 py-1
                                        text-xs font-medium ${
                                facility.mapNodeId != null
                                    ? "bg-emerald-100 text-emerald-700"
                                    : "bg-slate-200 text-slate-600"
                            }`}
                        >
                            {facility.mapNodeId != null
                                ? "Node Assigned"
                                : "Not assigned"}
                        </span>
                    </div>

                </div>

                {/* FOOTER */}

                <div
                    className="flex justify-end border-t
                               border-slate-200 px-6 py-4"
                >
                    <button
                        type="button"
                        onClick={onClose}
                        className="rounded-lg bg-blue-600
                                   px-5 py-3 text-sm font-semibold
                                   text-white hover:bg-blue-700"
                    >
                        Close
                    </button>
                </div>

            </div>
        </div>
    );
}