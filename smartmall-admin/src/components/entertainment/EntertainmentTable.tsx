import {
  Eye,
  Pencil,
  Trash2,
  Gamepad2,
} from "lucide-react";

import type { Entertainment } from "../../types/entertainment";
import type { Floor } from "../../types/floor";

interface Props {
  entertainmentItems: Entertainment[];
  floors: Floor[];
  onView: (item: Entertainment) => void;
  onEdit: (item: Entertainment) => void;
  onDelete: (item: Entertainment) => void;
}

function EntertainmentImage({
  item,
}: {
  item: Entertainment;
}) {
  return (
    <div className="relative flex h-12 w-12 shrink-0 items-center justify-center overflow-hidden rounded-lg bg-purple-50 text-purple-500">
      <Gamepad2 size={24} />

      {item.imageUrl && (
        <img
          key={item.imageUrl}
          src={item.imageUrl}
          alt={item.name}
          loading="lazy"
          className="absolute inset-0 h-full w-full object-cover"
          onError={(e) => {
            e.currentTarget.style.display = "none";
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
      className={`inline-flex items-center whitespace-nowrap rounded-full px-3 py-1 text-xs font-medium ${
        assigned
          ? "bg-emerald-50 text-emerald-700"
          : "bg-slate-100 text-slate-600"
      }`}
    >
      {assigned ? "Node Assigned" : "Not assigned"}
    </span>
  );
}

function CategoryBadge({
  name,
}: {
  name: string;
}) {
  return (
    <span className="inline-flex items-center whitespace-nowrap rounded-full bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700">
      {name || "Uncategorized"}
    </span>
  );
}

export default function EntertainmentTable({
  entertainmentItems,
  floors,
  onView,
  onEdit,
  onDelete,
}: Props) {
  function getFloorName(floorId: number) {
    if (!floorId) return "Not assigned";

    return (
      floors.find((floor) => floor.id === floorId)
        ?.name ?? `Floor ${floorId}`
    );
  }

  function renderActions(item: Entertainment) {
    return (
      <div className="flex items-center gap-1">
        <button
          type="button"
          title="View details"
          aria-label={`View ${item.name}`}
          onClick={() => onView(item)}
          className="rounded-lg p-2 text-slate-600 hover:bg-slate-100"
        >
          <Eye size={18} />
        </button>

        <button
          type="button"
          title="Edit"
          aria-label={`Edit ${item.name}`}
          onClick={() => onEdit(item)}
          className="rounded-lg p-2 text-blue-600 hover:bg-blue-50"
        >
          <Pencil size={18} />
        </button>

        <button
          type="button"
          title="Delete"
          aria-label={`Delete ${item.name}`}
          onClick={() => onDelete(item)}
          className="rounded-lg p-2 text-red-600 hover:bg-red-50"
        >
          <Trash2 size={18} />
        </button>
      </div>
    );
  }

  if (entertainmentItems.length === 0) {
    return (
      <div className="flex flex-col items-center px-5 py-16 text-center">
        <div className="mb-4 rounded-full bg-slate-100 p-5">
          <Gamepad2
            size={32}
            className="text-slate-400"
          />
        </div>

        <h3 className="text-lg font-semibold text-slate-800">
          No entertainment venues found
        </h3>

        <p className="mt-1 text-sm text-slate-500">
          Try changing your filters or add a new venue.
        </p>
      </div>
    );
  }

  return (
    <>
      {/* Desktop Table */}

      <div className="hidden overflow-x-auto lg:block">
        <table className="w-full text-left text-sm">
          <thead className="border-y border-slate-200 bg-slate-50 text-xs uppercase text-slate-600">
            <tr>
              {[
                "Entertainment",
                "Category",
                "Floor",
                "Unit",
                "Navigation",
                "Actions",
              ].map((heading) => (
                <th
                  key={heading}
                  scope="col"
                  className="whitespace-nowrap px-5 py-4 font-semibold"
                >
                  {heading}
                </th>
              ))}
            </tr>
          </thead>

          <tbody className="divide-y divide-slate-100">
            {entertainmentItems.map((item) => (
              <tr
                key={item.id}
                className="hover:bg-slate-50"
              >
                <td className="px-5 py-4">
                  <div className="flex items-center gap-3">
                    <EntertainmentImage item={item} />

                    <div className="min-w-0">
                      <p className="font-semibold text-slate-900">
                        {item.name}
                      </p>

                      <p className="mt-1 text-xs text-slate-500">
                        ID: {item.id}
                      </p>
                    </div>
                  </div>
                </td>

                <td className="px-5 py-4">
                  <CategoryBadge
                    name={item.categoryName}
                  />
                </td>

                <td className="whitespace-nowrap px-5 py-4 text-slate-600">
                  {getFloorName(item.floorId)}
                </td>

                <td className="px-5 py-4 text-slate-600">
                  {item.unitNumber || "—"}
                </td>

                <td className="whitespace-nowrap px-5 py-4">
                  <NavigationStatus
                    assigned={item.mapNodeId != null}
                  />
                </td>

                <td className="px-5 py-4">
                  {renderActions(item)}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Mobile and Tablet Cards */}

      <div className="grid grid-cols-1 gap-3 p-4 sm:grid-cols-2 lg:hidden">
        {entertainmentItems.map((item) => (
          <div
            key={item.id}
            className="min-w-0 rounded-xl border border-slate-200 p-4"
          >
            <div className="flex items-center gap-3">
              <EntertainmentImage item={item} />

              <div className="min-w-0">
                <h3 className="break-words font-semibold text-slate-900">
                  {item.name}
                </h3>

                <div className="mt-1">
                  <CategoryBadge
                    name={item.categoryName}
                  />
                </div>
              </div>
            </div>

            <div className="mt-4 grid grid-cols-2 gap-3 text-sm">
              <div>
                <p className="text-xs text-slate-500">
                  Floor
                </p>

                <p className="font-medium">
                  {getFloorName(item.floorId)}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">
                  Unit
                </p>

                <p className="font-medium">
                  {item.unitNumber || "—"}
                </p>
              </div>
            </div>

            <div className="mt-4 flex flex-wrap items-center justify-between gap-2 border-t border-slate-100 pt-3">
              <NavigationStatus
                assigned={item.mapNodeId != null}
              />

              {renderActions(item)}
            </div>
          </div>
        ))}
      </div>
    </>
  );
}