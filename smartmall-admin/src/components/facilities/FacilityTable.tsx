import {
    Building2,
    Eye,
    Pencil,
    Trash2,
} from "lucide-react";

import type { Facility } from "../../types/facility";
import type { Floor } from "../../types/floor";

interface FacilityTableProps {
    facilities: Facility[];
    floors: Floor[];
    onView: (facility: Facility) => void;
    onEdit: (facility: Facility) => void;
    onDelete: (facility: Facility) => void;
}

function FacilityIcon({
    facility,
}: {
    facility: Facility;
}) {
    return (
        <div
            className="relative flex h-12 w-12 shrink-0
                       items-center justify-center overflow-hidden
                       rounded-lg bg-blue-50"
        >
            <Building2
                size={23}
                className="text-blue-600"
            />

            {facility.iconUrl && (
                <img
                    src={facility.iconUrl}
                    alt={facility.name}
                    loading="lazy"
                    className="absolute inset-0 h-full w-full
                               bg-white object-contain p-1"
                    onError={(event) => {
                        event.currentTarget.style.display = "none";
                    }}
                />
            )}
        </div>
    );
}

function NavigationStatus({
    assigned,
}: {
    assigned: boolean;
}) {
    return (
        <span
            className={`inline-flex items-center
                        whitespace-nowrap rounded-full
                        px-3 py-1 text-xs font-medium ${
                assigned
                    ? "bg-emerald-50 text-emerald-700"
                    : "bg-slate-100 text-slate-600"
            }`}
        >
            {assigned
                ? "Node Assigned"
                : "Not assigned"}
        </span>
    );
}

export default function FacilityTable({
    facilities,
    floors,
    onView,
    onEdit,
    onDelete,
}: FacilityTableProps) {

    const getFloorName = (
        floorId: number | null
    ) => {
        return (
            floors.find((floor) => floor.id === floorId)
                ?.name ?? "Not assigned"
        );
    };

    const renderActions = (facility: Facility) => (
        <div className="flex items-center justify-end gap-2">

            <button
                type="button"
                title="View facility"
                aria-label={`View ${facility.name}`}
                onClick={() => onView(facility)}
                className="rounded-lg p-2 text-slate-600
                           hover:bg-slate-100"
            >
                <Eye size={18} />
            </button>

            <button
                type="button"
                title="Edit facility"
                aria-label={`Edit ${facility.name}`}
                onClick={() => onEdit(facility)}
                className="rounded-lg p-2 text-blue-600
                           hover:bg-blue-50"
            >
                <Pencil size={17} />
            </button>

            <button
                type="button"
                title="Delete facility"
                aria-label={`Delete ${facility.name}`}
                onClick={() => onDelete(facility)}
                className="rounded-lg p-2 text-red-600
                           hover:bg-red-50"
            >
                <Trash2 size={17} />
            </button>

        </div>
    );

    if (facilities.length === 0) {
        return (
            <div className="px-6 py-14 text-center">

                <Building2
                    size={42}
                    className="mx-auto mb-4 text-slate-300"
                />

                <h3 className="font-semibold text-slate-700">
                    No facilities found
                </h3>

                <p className="mt-1 text-sm text-slate-500">
                    Try changing your search or floor filter.
                </p>

            </div>
        );
    }

    return (
        <>

            {/* DESKTOP TABLE */}

            <div className="hidden overflow-x-auto lg:block">

                <table className="w-full text-left text-sm">

                    <thead
                        className="border-y border-slate-200
                                   bg-slate-50 text-xs font-semibold
                                   uppercase tracking-wide
                                   text-slate-500"
                    >
                        <tr>
                            <th className="px-5 py-4">
                                Facility
                            </th>

                            <th className="px-5 py-4">
                                Floor
                            </th>

                            <th className="px-5 py-4">
                                Navigation
                            </th>

                            <th className="px-5 py-4 text-right">
                                Actions
                            </th>
                        </tr>
                    </thead>

                    <tbody className="divide-y divide-slate-100">

                        {facilities.map((facility) => (
                            <tr
                                key={facility.id}
                                className="hover:bg-slate-50"
                            >

                                <td className="px-5 py-4">
                                    <div className="flex items-center gap-3">

                                        <FacilityIcon
                                            facility={facility}
                                        />

                                        <div>
                                            <p
                                                className="font-semibold
                                                           text-slate-900"
                                            >
                                                {facility.name}
                                            </p>

                                            <p
                                                className="mt-1 text-xs
                                                           text-slate-500"
                                            >
                                                ID: {facility.id}
                                            </p>
                                        </div>

                                    </div>
                                </td>

                                <td className="px-5 py-4 text-slate-600">
                                    {getFloorName(facility.floorId)}
                                </td>

                                <td className="px-5 py-4">
                                    <NavigationStatus
                                        assigned={
                                            facility.mapNodeId != null
                                        }
                                    />
                                </td>

                                <td className="px-5 py-4">
                                    {renderActions(facility)}
                                </td>

                            </tr>
                        ))}

                    </tbody>
                </table>
            </div>

            {/* MOBILE AND TABLET CARDS */}

            <div className="grid gap-4 p-4 sm:grid-cols-2 lg:hidden">

                {facilities.map((facility) => (
                    <div
                        key={facility.id}
                        className="rounded-xl border
                                   border-slate-200 p-4"
                    >
                        <div className="flex items-center gap-3">

                            <FacilityIcon facility={facility} />

                            <div className="min-w-0">
                                <h3
                                    className="break-words font-semibold
                                               text-slate-900"
                                >
                                    {facility.name}
                                </h3>

                                <p className="text-xs text-slate-500">
                                    ID: {facility.id}
                                </p>
                            </div>

                        </div>

                        <div className="mt-4 space-y-3 text-sm">

                            <div className="flex justify-between gap-2">
                                <span className="text-slate-500">
                                    Floor
                                </span>

                                <span className="font-medium text-slate-700">
                                    {getFloorName(facility.floorId)}
                                </span>
                            </div>

                            <div className="flex items-center justify-between">
                                <span className="text-slate-500">
                                    Navigation
                                </span>

                                <NavigationStatus
                                    assigned={
                                        facility.mapNodeId != null
                                    }
                                />
                            </div>

                        </div>

                        <div
                            className="mt-4 border-t
                                       border-slate-100 pt-3"
                        >
                            {renderActions(facility)}
                        </div>

                    </div>
                ))}

            </div>

        </>
    );
}