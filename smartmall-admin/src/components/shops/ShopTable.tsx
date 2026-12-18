import { useState } from "react";

import {
  Eye,
  Pencil,
  Trash2,
  Store,
  MapPin,
} from "lucide-react";

import type { Shop } from "../../types/shop";
import type { Floor } from "../../types/floor";

interface ShopTableProps {
  shops: Shop[];
  floors: Floor[];
  onView: (shop: Shop) => void;
  onEdit: (shop: Shop) => void;
  onDelete: (shop: Shop) => void;
}

function ShopImage({
  imageUrl,
  name,
}: {
  imageUrl: string;
  name: string;
}) {
  const [failed, setFailed] = useState(false);

  return (
    <div className="flex h-14 w-14 shrink-0 items-center justify-center overflow-hidden rounded-xl bg-slate-100">

      {imageUrl && !failed ? (
        <img
          src={imageUrl}
          alt={name}
          loading="lazy"
          onError={() => setFailed(true)}
          className="h-full w-full object-cover"
        />
      ) : (
        <Store
          size={25}
          className="text-slate-400"
        />
      )}

    </div>
  );
}

export default function ShopTable({
  shops,
  floors,
  onView,
  onEdit,
  onDelete,
}: ShopTableProps) {

  const getFloorName = (id: number) =>
    floors.find((floor) => floor.id === id)?.name
    ?? `Floor ${id}`;

  const actions = (shop: Shop) => (
    <div className="flex justify-end gap-2">

      <button
        type="button"
        title="View shop"
        aria-label={`View ${shop.name}`}
        onClick={() => onView(shop)}
        className="rounded-lg bg-slate-100 p-2.5 text-slate-600 hover:bg-slate-200"
      >
        <Eye size={17} />
      </button>

      <button
        type="button"
        title="Edit shop"
        aria-label={`Edit ${shop.name}`}
        onClick={() => onEdit(shop)}
        className="rounded-lg bg-blue-50 p-2.5 text-blue-600 hover:bg-blue-100"
      >
        <Pencil size={17} />
      </button>

      <button
        type="button"
        title="Delete shop"
        aria-label={`Delete ${shop.name}`}
        onClick={() => onDelete(shop)}
        className="rounded-lg bg-red-50 p-2.5 text-red-600 hover:bg-red-100"
      >
        <Trash2 size={17} />
      </button>

    </div>
  );

  if (shops.length === 0) {
    return (
      <div className="flex flex-col items-center px-4 py-16 text-center">

        <div className="rounded-full bg-slate-100 p-5">
          <Store
            size={36}
            className="text-slate-400"
          />
        </div>

        <h3 className="mt-4 font-semibold text-slate-700">
          No shops found
        </h3>

        <p className="mt-2 text-sm text-slate-500">
          Try changing your search or filters.
        </p>

      </div>
    );
  }

  return (
    <>

      {/* Desktop Table */}

      <div className="hidden overflow-x-auto md:block">

        <table className="w-full text-left text-sm">

          <thead className="border-y border-slate-200 bg-slate-50 text-xs uppercase tracking-wider text-slate-500">

            <tr>
              <th className="px-5 py-4">Shop</th>
              <th className="px-5 py-4">Category</th>
              <th className="px-5 py-4">Floor</th>
              <th className="px-5 py-4">Unit</th>
              <th className="px-5 py-4">Navigation</th>
              <th className="px-5 py-4 text-right">
                Actions
              </th>
            </tr>

          </thead>

          <tbody className="divide-y divide-slate-100">

            {shops.map((shop) => (
              <tr
                key={shop.id}
                className="hover:bg-slate-50"
              >

                <td className="px-5 py-4">

                  <div className="flex items-center gap-3">

                    <ShopImage
                      key={shop.imageUrl}
                      imageUrl={shop.imageUrl}
                      name={shop.name}
                    />

                    <div className="min-w-0">

                      <p className="font-semibold text-slate-800">
                        {shop.name}
                      </p>

                      <p className="mt-1 text-xs text-slate-400">
                        ID: {shop.id}
                      </p>

                    </div>

                  </div>

                </td>

                <td className="px-5 py-4">

                  <span className="rounded-full bg-blue-50 px-3 py-1 text-xs font-medium text-blue-700">
                    {shop.categoryName || "Uncategorized"}
                  </span>

                </td>

                <td className="whitespace-nowrap px-5 py-4 text-slate-600">
                  {getFloorName(shop.floorId)}
                </td>

                <td className="px-5 py-4 text-slate-600">
                  {shop.unitNumber}
                </td>

                <td className="px-5 py-4">

                  <span
                    className={`whitespace-nowrap rounded-full px-3 py-1 text-xs font-medium ${
                      shop.mapNodeId !== null
                        ? "bg-emerald-100 text-emerald-700"
                        : "bg-amber-100 text-amber-700"
                    }`}
                  >
                    {shop.mapNodeId !== null
                      ? "Node assigned"
                      : "Not assigned"}
                  </span>

                </td>

                <td className="px-5 py-4">
                  {actions(shop)}
                </td>

              </tr>
            ))}

          </tbody>

        </table>

      </div>

      {/* Mobile Cards */}

      <div className="space-y-3 p-3 md:hidden">

        {shops.map((shop) => (
          <div
            key={shop.id}
            className="min-w-0 rounded-xl border border-slate-200 bg-white p-4"
          >

            <div className="flex items-start gap-3">

              <ShopImage
                key={shop.imageUrl}
                imageUrl={shop.imageUrl}
                name={shop.name}
              />

              <div className="min-w-0 flex-1">

                <p className="text-xs text-slate-400">
                  Shop #{shop.id}
                </p>

                <h3 className="mt-1 break-words font-semibold text-slate-800">
                  {shop.name}
                </h3>

                <p className="mt-1 break-words text-sm text-blue-600">
                  {shop.categoryName}
                </p>

              </div>

            </div>

            <div className="mt-4 flex items-center gap-2 text-sm text-slate-500">

              <MapPin size={16} />

              {getFloorName(shop.floorId)}
              {" — "}
              {shop.unitNumber}

            </div>

            <p className="mt-2 text-xs text-slate-500">
              Navigation:{" "}
              {shop.mapNodeId !== null
                ? "Node assigned"
                : "Not assigned"}
            </p>

            <div className="mt-4 border-t border-slate-100 pt-3">
              {actions(shop)}
            </div>

          </div>
        ))}

      </div>

    </>
  );
}