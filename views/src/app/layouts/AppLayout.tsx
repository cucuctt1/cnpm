import { Link, Outlet } from "react-router-dom";
import { useAuth } from "../../shared/store/authStore";

export const AppLayout = () => {
  const { user, logout, hasRole } = useAuth();

  const canViewStudents = hasRole(["ADMIN", "LECTURER"]);
  const canManageLecturers = hasRole(["ADMIN"]);
  const canOpenRegistrations = hasRole(["ADMIN", "STUDENT"]);
  const canOpenSystem = hasRole(["ADMIN"]);

  return (
    <div className="app-shell">
      <header className="topbar">
        <div className="brand-wrap">
          <h1>StudentAPI Portal</h1>
          <small>
            {user?.username ?? "Unknown user"} · {user?.role ?? "Unknown role"}
          </small>
        </div>
        <button className="secondary btn-logout" onClick={logout}>
          Logout
        </button>
      </header>

      <nav className="sidebar">
        <Link to="/dashboard" className="nav-link">
          Dashboard
        </Link>
        {canViewStudents && (
          <Link to="/students" className="nav-link">
            Students
          </Link>
        )}
        {canManageLecturers && (
          <Link to="/lecturers" className="nav-link">
            Lecturers
          </Link>
        )}
        <Link to="/subjects" className="nav-link">
          Subjects
        </Link>
        {canOpenRegistrations && (
          <Link to="/registrations" className="nav-link">
            Registrations
          </Link>
        )}
        <Link to="/grades" className="nav-link">
          Grades
        </Link>
        <Link to="/reports" className="nav-link">
          Reports
        </Link>
        {canOpenSystem && (
          <Link to="/system" className="nav-link">
            System
          </Link>
        )}
        <Link to="/account" className="nav-link">
          Account
        </Link>
      </nav>

      <main className="content">
        <Outlet />
      </main>
    </div>
  );
};
