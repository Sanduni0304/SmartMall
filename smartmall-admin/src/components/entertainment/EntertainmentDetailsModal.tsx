import { useState } from "react";

import {
  X,
  Gamepad2,
  Layers,
  MapPin,
  Clock,
  Phone,
  Building2,
  Hash,
} from "lucide-react";

import type { Entertainment } from "../../types/entertainment";

interface Props {
  entertainment: Entertainment;
  onClose: () => void;
}

export default function EntertainmentDetailsModal({
  entertainment,
  onClose,
}: Props) {
  const [imageFailed, setImageFailed] = useState(false);

  const details = [
    {
      label: "Category",
      value:
        entertainment.categoryName || "Uncategorized",
      icon: Layers,
    },
    {
      label: "Location",
      value:
        entertainment.locationText || "Not assigned",
      icon: MapPin,
    },
    {
      label: "Unit Number",
      value: entertainment.unitNumber || "Not specified",
      icon: Building2,
    },
    {
      label: "Opening Time",
      value: entertainment.openTime || "Not specified",
      icon: Clock,
    },
    {
      label: "Closing Time",
      value: entertainment.closeTime || "Not specified",
      icon: Clock,
    },
    {
      label: "Hotline",
      value: entertainment.hotline || "Not specified",
      icon: Phone,
    },
    {
      label: "Map Node",
      value:
        entertainment.mapNodeId != null
          ? `Node ${entertainment.mapNodeId}`
          : "Not assigned",
      icon: Hash,
    },
  ];

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-3 sm:p-6">
      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="ent-details-title"
        className="flex max-h-[92dvh] w-full max-w-2xl flex-col overflow-hidden rounded-2xl bg-white shadow-xl"
      >
        {/* Header */}

        <div className="flex items-center justify-between border-b border-slate-200 p-5">
          <h2
            id="ent-details-title"
            className="text-xl font-bold text-slate-900"
          >
            Entertainment Details
          </h2>

          <button
            type="button"
            aria-label="Close details"
            onClick={onClose}
            className="rounded-lg p-2 text-slate-500 hover:bg-slate-100"
          >
            <X size={22} />
          </button>
        </div>

        {/* Content */}

        <div className="space-y-6 overflow-y-auto p-5">
          {/* Image */}

          <div className="flex h-52 items-center justify-center overflow-hidden rounded-xl bg-slate-100 sm:h-64">
            {entertainment.imageUrl && !imageFailed ? (
              <img
                src={entertainment.imageUrl}
                alt={entertainment.name}
                onError={() => setImageFailed(true)}
                className="h-full w-full object-contain"
              />
            ) : (
              <div className="text-center text-slate-400">
                <Gamepad2
                  size={48}
                  className="mx-auto mb-2"
                />

                <p className="text-sm">
                  Image unavailable
                </p>
              </div>
            )}
          </div>

          {/* Name and Category */}

          <div>
            <h3 className="break-words text-2xl font-bold text-slate-900">
              {entertainment.name}
            </h3>

            <div className="mt-3 flex flex-wrap items-center gap-2">
              <span className="rounded-full bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700">
                {entertainment.categoryName ||
                  "Uncategorized"}
              </span>

              <span className="text-sm text-slate-500">
                ID: {entertainment.id}
              </span>
            </div>
          </div>

          {/* Information */}

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            {details.map((detail) => {
              const Icon = detail.icon;

              return (
                <div
                  key={detail.label}
                  className="flex items-start gap-3 rounded-xl border border-slate-200 p-4"
                >
                  <div className="rounded-lg bg-blue-50 p-2 text-blue-600">
                    <Icon size={19} />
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

          {/* Description */}

          <div>
            <h4 className="mb-2 font-semibold text-slate-800">
              Description
            </h4>

            <p className="whitespace-pre-wrap break-words text-sm leading-relaxed text-slate-600">
              {entertainment.description ||
                "No description available."}
            </p>
          </div>
        </div>

        {/* Footer */}

        <div className="flex justify-end border-t border-slate-200 p-5">
          <button
            type="button"
            onClick={onClose}
            className="rounded-lg bg-blue-600 px-6 py-2.5 text-sm font-semibold text-white hover:bg-blue-700"
          >
            Close
          </button>
        </div>
      </div>
    </div>
  );
}