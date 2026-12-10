import { Navigate, Outlet } from "react-router-dom";
import { useAuth } from "../hooks/useAuth";
import { LoaderCircle } from "lucide-react";

export default function ProtectedRoute() {

  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading) {
    return (
      <div className="min-h-screen flex
        items-center justify-center gap-3">

        <LoaderCircle
          className="animate-spin text-blue-600"
        />

        Checking session...

      </div>
    );
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  return <Outlet />;
}