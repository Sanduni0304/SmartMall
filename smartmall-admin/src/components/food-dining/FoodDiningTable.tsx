import {
  Eye,
  Pencil,
  Trash2,
  Utensils,
} from "lucide-react";

import type { FoodDining } from "../../types/foodDining";
import type { Floor } from "../../types/floor";

interface Props {
  foodOutlets: FoodDining[];
  floors: Floor[];
  onView: (foodOutlet: FoodDining) => void;
  onEdit: (foodOutlet: FoodDining) => void;
  onDelete: (foodOutlet: FoodDining) => void;
}

function FoodImage({ foodOutlet }: { foodOutlet: FoodDining }) {
  return (
    <div className="relative flex h-12 w-12 shrink-0 items-center justify-center overflow-hidden rounded-lg bg-orange-50 text-orange-500">
      <Utensils size={22} />

      {foodOutlet.imageUrl && (
        <img
          src={foodOutlet.imageUrl}
          alt={foodOutlet.name}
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

function NavigationStatus({ assigned }: { assigned: boolean }) {
  return (
    <span
      className={`inline-flex items-center gap-1 rounded-full px-2.5 py-1 text-xs font-medium ${
       assigned
          ? "bg-emerald-50 text-emerald-700"
          : "bg-slate-100 text-slate-600"
      }`}
    >
      

      {assigned ? "Node Assigned" : "Not assigned"}
    </span>
  );
}

export default function FoodDiningTable({
  foodOutlets,
  floors,
  onView,
  onEdit,
  onDelete,
}: Props) {
  function getFloorName(floorId: number) {
    return (
      floors.find((floor) => floor.id === floorId)?.name ??
      `Floor ${floorId}`
    );
  }

  function renderActions(foodOutlet: FoodDining) {
    return (
      <div className="flex items-center gap-1">
        <button
          type="button"
          title="View details"
          aria-label={`View ${foodOutlet.name}`}
          onClick={() => onView(foodOutlet)}
          className="rounded-lg p-2 text-slate-600 hover:bg-slate-100"
        >
          <Eye size={18} />
        </button>

        <button
          type="button"
          title="Edit"
          aria-label={`Edit ${foodOutlet.name}`}
          onClick={() => onEdit(foodOutlet)}
          className="rounded-lg p-2 text-blue-600 hover:bg-blue-50"
        >
          <Pencil size={18} />
        </button>

        <button
          type="button"
          title="Delete"
          aria-label={`Delete ${foodOutlet.name}`}
          onClick={() => onDelete(foodOutlet)}
          className="rounded-lg p-2 text-red-600 hover:bg-red-50"
        >
          <Trash2 size={18} />
        </button>
      </div>
    );
  }

  if (foodOutlets.length === 0) {
    return (
      <div className="flex flex-col items-center px-5 py-16 text-center">
        <div className="mb-4 rounded-full bg-slate-100 p-5">
          <Utensils size={32} className="text-slate-400" />
        </div>

        <h3 className="text-lg font-semibold text-slate-800">
          No food outlets found
        </h3>

        <p className="mt-1 text-sm text-slate-500">
          Try changing your filters or add a new food outlet.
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
                "Food Outlet",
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
            {foodOutlets.map((foodOutlet) => (
              <tr
                key={foodOutlet.id}
                className="hover:bg-slate-50"
              >
                <td className="px-5 py-4">
                  <div className="flex items-center gap-3">
                    <FoodImage foodOutlet={foodOutlet} />

                    <div className="min-w-0">
                      <p className="font-semibold text-slate-900">
                        {foodOutlet.name}
                      </p>

                      <p className="mt-1 text-xs text-slate-500">
                        ID: {foodOutlet.id}
                      </p>
                    </div>
                  </div>
                </td>

               <td className="px-5 py-4">
                 <span className="inline-flex items-center whitespace-nowrap rounded-full bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700">
                 {foodOutlet.categoryName || "Uncategorized"}
             </span>
             </td>

                <td className="whitespace-nowrap px-5 py-4 text-slate-600">
                  {getFloorName(foodOutlet.floorId)}
                </td>

                <td className="px-5 py-4 text-slate-600">
                  {foodOutlet.unitNumber}
                </td>

                <td className="whitespace-nowrap px-5 py-4">
                  <NavigationStatus
                    assigned={foodOutlet.mapNodeId != null}
                  />
                </td>

                <td className="px-5 py-4">
                  {renderActions(foodOutlet)}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Mobile and Tablet Cards */}

      <div className="grid grid-cols-1 gap-3 p-4 sm:grid-cols-2 lg:hidden">
        {foodOutlets.map((foodOutlet) => (
          <div
            key={foodOutlet.id}
            className="min-w-0 rounded-xl border border-slate-200 p-4"
          >
            <div className="flex items-center gap-3">
              <FoodImage foodOutlet={foodOutlet} />

              <div className="min-w-0">
                <h3 className="break-words font-semibold text-slate-900">
                  {foodOutlet.name}
                </h3>

                <p className="text-sm text-slate-500">
                  {foodOutlet.categoryName}
                </p>
              </div>
            </div>

            <div className="mt-4 grid grid-cols-2 gap-3 text-sm">
              <div>
                <p className="text-xs text-slate-500">Floor</p>

                <p className="font-medium">
                  {getFloorName(foodOutlet.floorId)}
                </p>
              </div>

              <div>
                <p className="text-xs text-slate-500">Unit</p>

                <p className="font-medium">
                  {foodOutlet.unitNumber}
                </p>
              </div>
            </div>

            <div className="mt-4 flex flex-wrap items-center justify-between gap-2 border-t border-slate-100 pt-3">
              <NavigationStatus
                assigned={foodOutlet.mapNodeId != null}
              />

              {renderActions(foodOutlet)}
            </div>
          </div>
        ))}
      </div>
    </>
  );
}