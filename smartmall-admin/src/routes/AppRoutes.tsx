import {
  Routes,
  Route,
  Navigate,
  Link,
} from "react-router-dom";

import LoginPage from "../pages/auth/LoginPage";
import TestDashboard from "../pages/shared/TestDashboard";

import TechnicalDashboard from "../pages/technical/TechnicalDashboard";

import ProtectedRoute from "./ProtectedRoute";
import RoleRoute from "./RoleRoute";

import ManagerLayout from "../layouts/ManagerLayout";
import ManagerDashboard from "../pages/manager/ManagerDashboard";

import CategoriesManagement from "../pages/manager/CategoriesManagement";
import ShopsManagement from "../pages/manager/ShopsManagement";
import FoodDiningManagement from "../pages/manager/FoodDiningManagement";
import EntertainmentManagement from "../pages/manager/EntertainmentManagement";
import FacilityManagement from "../pages/manager/FacilityManagement";


import { useAuth } from "../hooks/useAuth";
import { ROLE_DASHBOARDS } from "../constants/roles";



function LoginRoute() {
  const { user, isLoading } = useAuth();

  if (isLoading) {
    return <div className="p-10">Loading...</div>;
  }

  if (user) {
    return (
      <Navigate
        to={ROLE_DASHBOARDS[user.role]}
        replace
      />
    );
  }

  return <LoginPage />;
}

function UnauthorizedPage() {
  const { user } = useAuth();

  return (
    <div className="flex min-h-screen flex-col items-center justify-center gap-4">

      <h1 className="text-5xl font-bold text-red-600">
        403
      </h1>

      <h2 className="text-xl font-semibold">
        Access Denied
      </h2>

      <p>
        You do not have permission to access this page.
      </p>

      <Link
        className="text-blue-600 underline"
        to={
          user
            ? ROLE_DASHBOARDS[user.role]
            : "/login"
        }
      >
        Go Back
      </Link>

    </div>
  );
}

export default function AppRoutes() {
  return (
    <Routes>

      <Route
        path="/"
        element={<Navigate to="/login" replace />}
      />

      <Route
        path="/login"
        element={<LoginRoute />}
      />

      <Route
        path="/unauthorized"
        element={<UnauthorizedPage />}
      />

      <Route element={<ProtectedRoute />}>

        {/* Owner Routes */}

        <Route
          element={
            <RoleRoute allowedRoles={["Owner"]} />
          }
        >

          <Route
            path="/owner/dashboard"
            element={<TestDashboard />}
          />

        </Route>

        {/* Manager Routes */}

        <Route
          element={
            <RoleRoute allowedRoles={["Manager"]} />
          }
        >

          <Route
            path="/manager"
            element={<ManagerLayout />}
          >

            <Route
              index
              element={
                <Navigate to="dashboard" replace />
              }
            />

            {/* Manager Dashboard */}

            <Route
              path="dashboard"
              element={<ManagerDashboard />}
            />

            {/* Category Management */}

            <Route
              path="categories"
              element={<CategoriesManagement />}
            />

            {/* Shop Management */}

            <Route
              path="shops"
              element={<ShopsManagement />}
            />

            {/* Food & Dining Management */}

            <Route
              path="food-dining"
              element={<FoodDiningManagement />}
            />
            <Route
              path="food-dining"
               element={<FoodDiningManagement />}
            />

            <Route
            path="entertainment"
            element={<EntertainmentManagement />}
            />

            <Route
              path="facilities"
             element={<FacilityManagement />}
            />

            {/* Remaining Modules */}

            {[
              ["promotions", "Promotion Management"],
              ["reports", "Reports & Analytics"],
              ["profile", "My Profile"],
            ].map(([path, title]) => (

              <Route
                key={path}
                path={path}
                element={
                  <div className="rounded-xl bg-white p-5 shadow-sm sm:p-8">

                    <h1 className="text-2xl font-bold text-slate-800">
                      {title}
                    </h1>

                    <p className="mt-3 text-slate-500">
                      This module is under development.
                    </p>

                  </div>
                }
              />

            ))}

          </Route>

        </Route>

        {/* Technical Officer Routes */}

        <Route
          element={
            <RoleRoute
              allowedRoles={["TechnicalOfficer"]}
            />
          }
        >

          <Route
            path="/technical/dashboard"
            element={<TechnicalDashboard />}
          />  

        </Route>

      </Route>

      <Route
        path="*"
        element={<Navigate to="/login" replace />}
      />

    </Routes>
  );
}