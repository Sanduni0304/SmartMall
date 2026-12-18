import { useEffect, useState } from "react";

import {
  Store,
  Utensils,
  Layers,
  Gamepad2,
  Building2,
  Tags,
  Plus,
  ArrowRight,
  LoaderCircle,
  AlertCircle,
  RefreshCw,
  ChartColumn,
} from "lucide-react";

import {
    BarChart,
    Bar,
    XAxis,
    YAxis,
    CartesianGrid,
    Tooltip,
    Legend,
    ResponsiveContainer,
} from "recharts";
import { Link } from "react-router-dom";

import { useAuth } from "../../hooks/useAuth";

import StatCard from "../../components/dashboard/StatCard";

import { dashboardService } from "../../services/dashboardService";

import type {
  ManagerDashboardData,
} from "../../types/dashboard";

export default function ManagerDashboard() {
  const { user } = useAuth();

  const [dashboard, setDashboard] =
    useState<ManagerDashboardData | null>(null);

  const [loading, setLoading] = useState(true);

  const [error, setError] = useState("");

  const [refreshKey, setRefreshKey] = useState(0);

  // Load dashboard data from API
  useEffect(() => {
    const controller = new AbortController();

    const loadDashboard = async () => {
      try {
        setLoading(true);
        setError("");

        const data =
          await dashboardService.getManagerDashboard(
            controller.signal
          );

        if (!controller.signal.aborted) {
          setDashboard(data);
        }
      } catch {
        if (!controller.signal.aborted) {
          setError(
            "Unable to load dashboard data. Please try again."
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void loadDashboard();

    return () => controller.abort();
  }, [refreshKey]);

  // Refresh dashboard
  const handleRefresh = () => {
    setRefreshKey((previous) => previous + 1);
  };

  // Dashboard statistics
  const stats = [
    {
      title: "Total Shops",
      value: dashboard?.totalShops ?? "—",
      icon: Store,
      iconColor: "text-blue-600",
      iconBackground: "bg-blue-100",
    },
    {
      title: "Food & Dining",
      value: dashboard?.totalFoodDining ?? "—",
      icon: Utensils,
      iconColor: "text-orange-600",
      iconBackground: "bg-orange-100",
    },
    {
      title: "Total Categories",
      value: dashboard?.totalCategories ?? "—",
      icon: Layers,
      iconColor: "text-amber-600",
      iconBackground: "bg-amber-100",
    },
    {
      title: "Entertainment",
      value: dashboard?.totalEntertainment ?? "—",
      icon: Gamepad2,
      iconColor: "text-purple-600",
      iconBackground: "bg-purple-100",
    },
    {
      title: "Total Facilities",
      value: dashboard?.totalFacilities ?? "—",
      icon: Building2,
      iconColor: "text-cyan-600",
      iconBackground: "bg-cyan-100",
    },
    {
      title: "Active Promotions",
      value: dashboard?.activePromotions ?? "—",
      icon: Tags,
      iconColor: "text-emerald-600",
      iconBackground: "bg-emerald-100",
    },
  ];

  const quickActions = [
    {
      label: "Add New Shop",
      path: "/manager/shops",
      icon: Store,
    },
    {
      label: "Add Promotion",
      path: "/manager/promotions",
      icon: Tags,
    },
    {
      label: "Add Facility",
      path: "/manager/facilities",
      icon: Building2,
    },
    {
      label: "Add Category",
      path: "/manager/categories",
      icon: Layers,
    },
  ];

  return (
    <div className="space-y-8">

      {/* Welcome Section */}
      <section className="rounded-2xl bg-gradient-to-r from-[#10213b] to-blue-700 p-8 text-white">

        <div className="flex flex-wrap items-center justify-between gap-4">

          <div>
            <p className="mb-2 text-sm text-blue-200">
              SMARTMALL MANAGEMENT
            </p>

            <h1 className="text-3xl font-bold">
              Welcome, {user?.fullName || "Manager"}!
            </h1>

            <p className="mt-3 text-blue-100">
              Manage your mall operations and monitor
              business information from one place.
            </p>
          </div>

          <button
            onClick={handleRefresh}
            disabled={loading}
            className="flex items-center gap-2 rounded-lg bg-white/15 px-4 py-3 text-sm font-medium transition hover:bg-white/25 disabled:opacity-50"
          >
            <RefreshCw
              size={18}
              className={loading ? "animate-spin" : ""}
            />

            Refresh Data
          </button>

        </div>

      </section>

      {/* Error Message */}
      {error && (
        <div
          role="alert"
          className="flex flex-wrap items-center gap-3 rounded-xl border border-red-200 bg-red-50 p-4 text-red-700"
        >
          <AlertCircle size={22} />

          <div className="flex-1">
            <p className="font-medium">{error}</p>

            {dashboard && (
              <p className="mt-1 text-sm">
                Showing previously loaded data.
              </p>
            )}
          </div>

          <button
            onClick={handleRefresh}
            disabled={loading}
            className="rounded-lg bg-red-600 px-4 py-2 text-sm text-white hover:bg-red-700 disabled:opacity-50"
          >
            Try Again
          </button>
        </div>
      )}

      {/* Loading State */}
      {loading && (
        <div
          role="status"
          className="flex items-center justify-center gap-3 rounded-xl border border-blue-100 bg-blue-50 p-5 text-blue-700"
        >
          <LoaderCircle
            size={22}
            className="animate-spin"
          />

          Loading dashboard data...
        </div>
      )}

      {/* Statistics Section */}
      <section>

        <div className="mb-4 flex items-center justify-between">

          <h2 className="text-xl font-semibold text-slate-800">
            Mall Overview
          </h2>

          {dashboard && !error && !loading && (
            <span className="flex items-center gap-2 text-sm text-emerald-600">

              <span className="h-2 w-2 rounded-full bg-emerald-500" />

              Data loaded

            </span>
          )}

        </div>

        <div className="grid grid-cols-1 gap-5 md:grid-cols-2 xl:grid-cols-3">

          {stats.map((stat) => (
            <StatCard
              key={stat.title}
              {...stat}
            />
          ))}

        </div>

      </section>

      {/* Chart and Quick Actions */}
      <div className="grid grid-cols-1 gap-6 xl:grid-cols-3">

        {/* Mall Distribution Chart */}

<section className="min-w-0 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm xl:col-span-2">

    {/* Chart Header */}

    <div className="mb-6 flex flex-wrap items-center justify-between gap-3">

        <div>

            <h2 className="text-lg font-semibold text-slate-800">
                Mall Distribution by Floor
            </h2>

            <p className="mt-1 text-sm text-slate-500">
                Distribution of mall services across each floor
            </p>

        </div>

        <Link
            to="/manager/reports"
            className="flex items-center gap-2 text-sm font-medium text-blue-600 hover:text-blue-800"
        >
            View Reports

            <ArrowRight size={16} />
        </Link>

    </div>

    {/* Chart */}

    {dashboard &&
    dashboard.floorDistribution.length > 0 ? (

        <div className="h-80 w-full">

            <ResponsiveContainer
                width="100%"
                height="100%"
            >

                <BarChart
                    data={dashboard.floorDistribution}
                    barGap={5}
                    barCategoryGap="20%"
                    margin={{
                        top: 10,
                        right: 10,
                        left: -15,
                        bottom: 10,
                    }}
                >

                    <CartesianGrid
                        strokeDasharray="3 3"
                        vertical={false}
                        stroke="#e2e8f0"
                    />

                    <XAxis
                        dataKey="floorName"
                        axisLine={false}
                        tickLine={false}
                        tick={{ fill: "#64748b" }}
                    />

                    <YAxis
                        allowDecimals={false}
                        axisLine={false}
                        tickLine={false}
                        tick={{ fill: "#64748b" }}
                    />

                    <Tooltip
                        cursor={{ fill: "#f1f5f9" }}
                        contentStyle={{
                            borderRadius: "12px",
                            border: "1px solid #e2e8f0",
                        }}
                    />

                    {/* Graph Legend */}

                    <Legend
                        verticalAlign="bottom"
                        iconType="circle"
                        iconSize={10}
                        wrapperStyle={{
                            paddingTop: "20px",
                            fontSize: "12px",
                        }}
                    />

                    {/* Shops */}

                    <Bar
                        dataKey="shopCount"
                        name="Shops"
                        fill="#2563eb"
                        radius={[5, 5, 0, 0]}
                        maxBarSize={35}
                    />

                    {/* Food & Dining */}

                    <Bar
                        dataKey="foodDiningCount"
                        name="Food & Dining"
                        fill="#ea580c"
                        radius={[5, 5, 0, 0]}
                        maxBarSize={35}
                    />

                    {/* Entertainment */}

                    <Bar
                        dataKey="entertainmentCount"
                        name="Entertainment"
                        fill="#9333ea"
                        radius={[5, 5, 0, 0]}
                        maxBarSize={35}
                    />

                    {/* Facilities */}

                    <Bar
                        dataKey="facilityCount"
                        name="Facilities"
                        fill="#0891b2"
                        radius={[5, 5, 0, 0]}
                        maxBarSize={35}
                    />

                </BarChart>

            </ResponsiveContainer>

        </div>

    ) : (

        <div className="flex h-80 flex-col items-center justify-center rounded-xl bg-slate-50 text-slate-400">

            <ChartColumn size={48} />

            <p className="mt-4 font-medium">

                {loading
                    ? "Loading chart data..."
                    : error
                        ? "Chart data unavailable"
                        : "No floor data available"}

            </p>

        </div>

    )}

</section>

        {/* Quick Actions */}
        <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">

          <h2 className="mb-6 text-lg font-semibold text-slate-800">
            Quick Actions
          </h2>

          <div className="space-y-3">

            {quickActions.map((action) => {
              const Icon = action.icon;

              return (
                <Link
                  key={action.path}
                  to={action.path}
                  className="flex items-center gap-3 rounded-xl border border-slate-200 p-4 transition hover:border-blue-300 hover:bg-blue-50"
                >

                  <Icon
                    size={20}
                    className="text-blue-600"
                  />

                  <span className="flex-1 text-sm font-medium text-slate-700">
                    {action.label}
                  </span>

                  <Plus
                    size={18}
                    className="text-slate-400"
                  />

                </Link>
              );
            })}

          </div>

        </section>

      </div>

    </div>
  );
}