import {
  Pencil,
  Trash2,
  Layers,
} from "lucide-react";

import type { Category } from "../../types/category";

interface CategoryTableProps {
  categories: Category[];
  onEdit: (category: Category) => void;
  onDelete: (category: Category) => void;
}

function getTypeColor(type: string): string {
  switch (type) {
    case "Shop":
      return "bg-blue-100 text-blue-700";

    case "Food":
      return "bg-orange-100 text-orange-700";

    case "Entertainment":
      return "bg-purple-100 text-purple-700";

    default:
      return "bg-slate-100 text-slate-700";
  }
}

export default function CategoryTable({
  categories,
  onEdit,
  onDelete,
}: CategoryTableProps) {
  if (categories.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center px-4 py-16 text-center">

        <div className="rounded-full bg-slate-100 p-5">
          <Layers
            size={36}
            className="text-slate-400"
          />
        </div>

        <h3 className="mt-4 font-semibold text-slate-700">
          No categories found
        </h3>

        <p className="mt-2 text-sm text-slate-500">
          Try changing your search or filter.
        </p>

      </div>
    );
  }

  return (
    <>
      {/* Desktop and Tablet Table */}
      <div className="hidden overflow-x-auto md:block">

        <table className="w-full text-left text-sm">

          <thead className="border-y border-slate-200 bg-slate-50 text-xs uppercase tracking-wider text-slate-500">

            <tr>
              <th className="px-5 py-4">ID</th>

              <th className="px-5 py-4">
                Category Name
              </th>

              <th className="px-5 py-4">
                Category Type
              </th>

              <th className="px-5 py-4 text-right">
                Actions
              </th>
            </tr>

          </thead>

          <tbody className="divide-y divide-slate-100">

            {categories.map((category) => (
              <tr
                key={category.id}
                className="transition hover:bg-slate-50"
              >

                <td className="px-5 py-4 text-slate-500">
                  #{category.id}
                </td>

                <td className="px-5 py-4 font-semibold text-slate-800">
                  {category.name}
                </td>

                <td className="px-5 py-4">

                  <span
                    className={`inline-block rounded-full px-3 py-1 text-xs font-medium ${getTypeColor(
                      category.categoryType
                    )}`}
                  >
                    {category.categoryType}
                  </span>

                </td>

                <td className="px-5 py-4">

                  <div className="flex justify-end gap-2">

                    <button
                      type="button"
                      onClick={() => onEdit(category)}
                      aria-label={`Edit ${category.name}`}
                      title="Edit category"
                      className="rounded-lg bg-blue-50 p-2.5 text-blue-600 hover:bg-blue-100"
                    >
                      <Pencil size={17} />
                    </button>

                    <button
                      type="button"
                      onClick={() => onDelete(category)}
                      aria-label={`Delete ${category.name}`}
                      title="Delete category"
                      className="rounded-lg bg-red-50 p-2.5 text-red-600 hover:bg-red-100"
                    >
                      <Trash2 size={17} />
                    </button>

                  </div>

                </td>

              </tr>
            ))}

          </tbody>

        </table>

      </div>

      {/* Mobile Cards */}
      <div className="space-y-3 p-3 md:hidden">

        {categories.map((category) => (
          <div
            key={category.id}
            className="min-w-0 rounded-xl border border-slate-200 bg-white p-4"
          >

            <div className="flex items-start justify-between gap-3">

              <div className="min-w-0">

                <p className="text-xs text-slate-400">
                  Category #{category.id}
                </p>

                <h3 className="mt-1 break-words font-semibold text-slate-800">
                  {category.name}
                </h3>

              </div>

              <span
                className={`shrink-0 rounded-full px-2.5 py-1 text-xs font-medium ${getTypeColor(
                  category.categoryType
                )}`}
              >
                {category.categoryType}
              </span>

            </div>

            <div className="mt-4 grid grid-cols-2 gap-2 border-t border-slate-100 pt-3">

              <button
                type="button"
                onClick={() => onEdit(category)}
                className="flex items-center justify-center gap-2 rounded-lg bg-blue-50 px-3 py-2.5 text-sm font-medium text-blue-600 hover:bg-blue-100"
              >
                <Pencil size={16} />
                Edit
              </button>

              <button
                type="button"
                onClick={() => onDelete(category)}
                className="flex items-center justify-center gap-2 rounded-lg bg-red-50 px-3 py-2.5 text-sm font-medium text-red-600 hover:bg-red-100"
              >
                <Trash2 size={16} />
                Delete
              </button>

            </div>

          </div>
        ))}

      </div>

    </>
  );
}