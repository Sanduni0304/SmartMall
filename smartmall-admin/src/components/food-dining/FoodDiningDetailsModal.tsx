import {
  X,
  Utensils,
  MapPin,
  Clock,
  Phone,
  Layers,
  Navigation,
  Building2,
} from "lucide-react";

import type { FoodDining } from "../../types/foodDining";

interface Props {
  foodOutlet: FoodDining;
  onClose: () => void;
}

export default function FoodDiningDetailsModal({
  foodOutlet,
  onClose,
}: Props) {
  const details = [
    {
      label: "Category",
      value: foodOutlet.categoryName || "Not specified",
      icon: Layers,
    },
    {
      label: "Location",
      value: foodOutlet.locationText || "Not specified",
      icon: MapPin,
    },
    {
      label: "Unit Number",
      value: foodOutlet.unitNumber || "Not specified",
      icon: Building2,
    },
    {
      label: "Opening Time",
      value: foodOutlet.openTime || "Not specified",
      icon: Clock,
    },
    {
      label: "Closing Time",
      value: foodOutlet.closeTime || "Not specified",
      icon: Clock,
    },
    {
      label: "Hotline Number",
      value: foodOutlet.hotlineNumber || "Not specified",
      icon: Phone,
    },
    {
      label: "Navigation Map Node",
      value:
        foodOutlet.mapNodeId != null
          ? `Node ID: ${foodOutlet.mapNodeId}`
          : "Not assigned",
      icon: Navigation,
    },
  ];

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-3 sm:p-6">
      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="food-details-title"
        className="max-h-[92dvh] w-full max-w-2xl overflow-y-auto rounded-2xl bg-white shadow-xl"
      >
        <div className="sticky top-0 z-10 flex items-center justify-between border-b border-slate-200 bg-white px-5 py-4">
          <h2
            id="food-details-title"
            className="text-xl font-bold text-slate-900"
          >
            Food Outlet Details
          </h2>

          <button
            onClick={onClose}
            aria-label="Close details"
            className="rounded-lg p-2 text-slate-500 hover:bg-slate-100"
          >
            <X size={22} />
          </button>
        </div>

        <div className="space-y-6 p-5">
          <div className="relative flex h-48 items-center justify-center overflow-hidden rounded-xl bg-orange-50 sm:h-60">
            <Utensils size={56} className="text-orange-300" />

            {foodOutlet.imageUrl && (
              <img
                src={foodOutlet.imageUrl}
                alt={foodOutlet.name}
                className="absolute inset-0 h-full w-full object-cover"
                onError={(e) => {
                  e.currentTarget.style.display = "none";
                }}
              />
            )}
          </div>

          <div>
            <h3 className="break-words text-2xl font-bold text-slate-900">
              {foodOutlet.name}
            </h3>

            <p className="mt-1 text-sm text-slate-500">
              Food Outlet ID: {foodOutlet.id}
            </p>
          </div>

          <div>
            <h4 className="mb-2 text-base font-semibold text-slate-800">
              Description
            </h4>

            <p className="whitespace-pre-wrap break-words text-base leading-relaxed text-slate-600">
              {foodOutlet.description ||
                "No description available."}
            </p>
          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            {details.map(({ label, value, icon: Icon }) => (
              <div
                key={label}
                className="flex items-start gap-3 rounded-xl bg-slate-50 p-4"
              >
                <div className="rounded-lg bg-blue-100 p-2 text-blue-600">
                  <Icon size={18} />
                </div>

                <div className="min-w-0">
                  <p className="text-xs text-slate-500">
                    {label}
                  </p>

                  <p className="mt-1 break-words text-sm font-semibold text-slate-800">
                    {value}
                  </p>
                </div>
              </div>
            ))}
          </div>
        </div>

        <div className="flex justify-end border-t border-slate-200 p-5">
          <button
            onClick={onClose}
            className="rounded-lg bg-blue-600 px-5 py-2.5 text-sm font-semibold text-white hover:bg-blue-700"
          >
            Close
          </button>
        </div>
      </div>
    </div>
  );
}