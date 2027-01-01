import { Navigate, Outlet, useLocation } from "react-router";

import { useAuth } from "../features/auth/hooks/useAuth";
import Loading from "./Loading";

export default function ProtectedRoute() {
  const { isAuthenticated, isLoading } = useAuth();

  const location = useLocation();

  if (isLoading) {
    return <Loading />;
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace state={{ from: location }} />;
  }

  return <Outlet />;
}
