import { Navigate, createBrowserRouter } from "react-router-dom";
import { AppLayout } from "./layouts/AppLayout";
import { LoginPage } from "../features/auth/pages/LoginPage";
import { StudentsPage } from "../features/students/pages/StudentsPage";
import { ProtectedRoute } from "../shared/components/ProtectedRoute";
import { DashboardPage } from "../features/dashboard/pages/DashboardPage";
import { LecturersPage } from "../features/lecturers/pages/LecturersPage";
import { SubjectsPage } from "../features/subjects/pages/SubjectsPage";
import { RegistrationsPage } from "../features/registrations/pages/RegistrationsPage";
import { GradesPage } from "../features/grades/pages/GradesPage";
import { ReportsPage } from "../features/reports/pages/ReportsPage";
import { SystemPage } from "../features/system/pages/SystemPage";
import { AccountPage } from "../features/account/pages/AccountPage";

export const router = createBrowserRouter([
  {
    path: "/login",
    element: <LoginPage />
  },
  {
    path: "/",
    element: (
      <ProtectedRoute>
        <AppLayout />
      </ProtectedRoute>
    ),
    children: [
      { index: true, element: <Navigate to="/dashboard" replace /> },
      {
        path: "dashboard",
        element: <DashboardPage />
      },
      {
        path: "students",
        element: (
          <ProtectedRoute requiredRoles={["ADMIN", "LECTURER"]}>
            <StudentsPage />
          </ProtectedRoute>
        )
      },
      {
        path: "lecturers",
        element: (
          <ProtectedRoute requiredRoles={["ADMIN"]}>
            <LecturersPage />
          </ProtectedRoute>
        )
      },
      {
        path: "subjects",
        element: <SubjectsPage />
      },
      {
        path: "registrations",
        element: (
          <ProtectedRoute requiredRoles={["ADMIN", "STUDENT"]}>
            <RegistrationsPage />
          </ProtectedRoute>
        )
      },
      {
        path: "grades",
        element: <GradesPage />
      },
      {
        path: "reports",
        element: <ReportsPage />
      },
      {
        path: "system",
        element: (
          <ProtectedRoute requiredRoles={["ADMIN"]}>
            <SystemPage />
          </ProtectedRoute>
        )
      },
      {
        path: "account",
        element: <AccountPage />
      }
    ]
  },
  {
    path: "*",
    element: <Navigate to="/" replace />
  }
]);
