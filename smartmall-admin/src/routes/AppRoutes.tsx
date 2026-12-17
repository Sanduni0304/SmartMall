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
    <div className="min-h-screen flex flex-col
      items-center justify-center gap-4">

      <h1 className="text-5xl font-bold text-red-600">
        403
      </h1>

      <h2 className="text-xl font-semibold">
        Access Denied
      </h2>

      <p>You do not have permission to access this page.</p>

      <Link
        className="text-blue-600 underline"
        to={user ? ROLE_DASHBOARDS[user.role] : "/login"}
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

        <Route element={
          <RoleRoute allowedRoles={["Owner"]} />
        }>

          <Route
            path="/owner/dashboard"
            element={<TestDashboard />}
          />

        </Route>

        <Route element={
          <RoleRoute allowedRoles={["Manager"]} />
        }>

          <Route
            path="/manager/dashboard"
            element={<TestDashboard />}
          />

        </Route>

        <Route element={
          <RoleRoute
            allowedRoles={["TechnicalOfficer"]}
          />
        }>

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