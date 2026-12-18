import type { LucideIcon } from "lucide-react";

interface StatCardProps {
  title: string;
  value: number | string;
  icon: LucideIcon;
  iconColor: string;
  iconBackground: string;
}

export default function StatCard({
  title,
  value,
  icon: Icon,
  iconColor,
  iconBackground,
}: StatCardProps) {
  return (
    <div className="min-w-0 rounded-2xl border border-slate-200 bg-white p-4 shadow-sm transition-shadow hover:shadow-md sm:p-5 xl:p-6">

      <div className="flex items-center justify-between gap-3">

        <div className="min-w-0">

          <p className="break-words text-xs font-medium text-slate-500 sm:text-sm">
            {title}
          </p>

          <h2 className="mt-2 break-words text-2xl font-bold text-slate-900 sm:mt-3 sm:text-3xl">
            {value}
          </h2>

        </div>

        <div
          className={`shrink-0 rounded-xl p-3 sm:p-4 ${iconBackground}`}
        >
          <Icon
            className={`h-5 w-5 sm:h-6 sm:w-6 ${iconColor}`}
          />
        </div>

      </div>

    </div>
  );
}