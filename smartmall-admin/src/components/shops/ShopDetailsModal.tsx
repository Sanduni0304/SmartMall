import { useState } from "react";

import {
  X,
  Store,
  MapPin,
  Clock,
  Phone,
  Layers,
  Navigation,
} from "lucide-react";

import type { Shop } from "../../types/shop";
import type { Floor } from "../../types/floor";

interface ShopDetailsModalProps {
  shop: Shop;
  floors: Floor[];
  onClose: () => void;
}

export default function ShopDetailsModal({
  shop,
  floors,
  onClose,
}: ShopDetailsModalProps) {

  const [imageFailed, setImageFailed] =
    useState(false);

  const floorName =
    floors.find((floor) => floor.id === shop.floorId)
      ?.name ?? `Floor ${shop.floorId}`;

  const details = [
    {
      label: "Category",
      value: shop.categoryName || "Uncategorized",
      icon: Layers,
    },
    {
      label: "Location",
      value: `${floorName} — ${shop.unitNumber}`,
      icon: MapPin,
    },
    {
      label: "Opening Hours",
      value:
        `${shop.openTime || "Not set"} — ${shop.closeTime || "Not set"}`,
      icon: Clock,
    },
    {
      label: "Hotline",
      value: shop.hotlineNumber || "Not available",
      icon: Phone,
    },
    {
      label: "Map Node",
      value:
        shop.mapNodeId !== null
          ? `Node #${shop.mapNodeId}`
          : "Not assigned",
      icon: Navigation,
    },
  ];

  return (
    <div className="fixed inset-0 z-[60] flex items-center justify-center bg-slate-950/50 p-3 backdrop-blur-sm sm:p-6">

      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="shop-details-title"
        className="max-h-[92dvh] w-full max-w-2xl overflow-y-auto rounded-2xl bg-white shadow-2xl"
      >

        <div className="flex items-center justify-between border-b border-slate-200 p-4 sm:p-6">

          <div>
            <h2
              id="shop-details-title"
              className="text-xl font-bold text-slate-800"
            >
              Shop Details
            </h2>

            <p className="mt-1 text-sm text-slate-500">
              Shop #{shop.id}
            </p>
          </div>

          <button
            type="button"
            onClick={onClose}
            aria-label="Close shop details"
            className="rounded-lg p-2 text-slate-500 hover:bg-slate-100"
          >
            <X size={22} />
          </button>

        </div>

        <div className="space-y-6 p-4 sm:p-6">

          <div className="flex h-56 items-center justify-center overflow-hidden rounded-xl bg-slate-100 sm:h-72">

            {shop.imageUrl && !imageFailed ? (
              <img
                src={shop.imageUrl}
                alt={shop.name}
                onError={() => setImageFailed(true)}
                className="h-full w-full object-contain"
              />
            ) : (
              <Store
                size={64}
                className="text-slate-300"
              />
            )}

          </div>

          <div>

            <h3 className="break-words text-2xl font-bold text-slate-900">
              {shop.name}
            </h3>

            <p className="mt-2 whitespace-pre-wrap break-words text-sm leading-relaxed text-slate-600">
              {shop.description ||
                "No description available."}
            </p>

          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">

            {details.map((detail) => {
              const Icon = detail.icon;

              return (
                <div
                  key={detail.label}
                  className="flex items-start gap-3 rounded-xl border border-slate-200 p-4"
                >

                  <div className="rounded-lg bg-blue-50 p-2 text-blue-600">
                    <Icon size={20} />
                  </div>

                  <div className="min-w-0">

                    <p className="text-xs text-slate-500">
                      {detail.label}
                    </p>

                    <p className="mt-1 break-words text-sm font-semibold text-slate-800">
                      {detail.value}
                    </p>

                  </div>

                </div>
              );
            })}

          </div>

        </div>

        <div className="flex justify-end border-t border-slate-200 p-4 sm:p-6">

          <button
            type="button"
            onClick={onClose}
            className="rounded-lg bg-slate-100 px-5 py-3 text-sm font-medium text-slate-700 hover:bg-slate-200"
          >
            Close
          </button>

        </div>

      </div>

    </div>
  );
}