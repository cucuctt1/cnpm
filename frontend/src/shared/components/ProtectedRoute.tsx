import { PropsWithChildren } from "react";
import { Navigate, useLocation } from "react-router-dom";
import { useAuth } from "../store/authStore";
import { UserRole } from "../types/auth";

interface ProtectedRouteProps extends PropsWithChildren {
  requiredRoles?: UserRole[];
}

export const ProtectedRoute = ({
  children,
  requiredRoles
}: ProtectedRouteProps) => {
  const { isAuthenticated, hasRole } = useAuth();
  const location = useLocation();

  if (!isAuthenticated) {
    return <Navigate to="/login" replace state={{ from: location }} />;
  }

  if (requiredRoles && !hasRole(requiredRoles)) {
    return <Navigate to="/" replace />;
  }

  return <>{children}</>;
};
