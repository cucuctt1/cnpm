import { useEffect, useMemo, useState } from "react";
import { useAuth } from "../../../shared/store/authStore";
import { studentsService } from "../../students/services/students.service";
import { subjectsService } from "../../subjects/services/subjects.service";
import { lecturersService } from "../../lecturers/services/lecturers.service";
import { systemService } from "../../system/services/system.service";
import { getApiError } from "../../../shared/utils/errors";

interface DashboardCard {
  title: string;
  value: string;
  hint: string;
}

interface DashboardConfig {
  heading: string;
  description: string;
  cards: (metrics: DashboardMetrics) => DashboardCard[];
  todo: string[];
}

interface DashboardMetrics {
  students: number;
  subjects: number;
  lecturers: number;
  dbStatus: string;
}

const dashboardByRole: Record<"ADMIN" | "LECTURER" | "STUDENT", DashboardConfig> = {
  ADMIN: {
    heading: "Admin Control Dashboard",
    description:
      "Manage platform health, student records, and academic operations across departments.",
    cards: (metrics) => [
      {
        title: "Student Records",
        value: String(metrics.students),
        hint: "Total available student profiles"
      },
      {
        title: "Lecturer Access",
        value: String(metrics.lecturers),
        hint: "Total lecturer accounts"
      },
      {
        title: "Database Status",
        value: metrics.dbStatus,
        hint: "Live health from /api/health/db"
      }
    ],
    todo: [
      "Review latest enrollment updates",
      "Verify lecturer role assignments",
      "Run transcript report checks"
    ]
  },
  LECTURER: {
    heading: "Lecturer Teaching Dashboard",
    description:
      "Track classes, monitor student progress, and keep grades updated for active terms.",
    cards: (metrics) => [
      {
        title: "Student Pool",
        value: String(metrics.students),
        hint: "Students accessible by lecturer role"
      },
      {
        title: "Subject Catalog",
        value: String(metrics.subjects),
        hint: "Current offered subjects"
      },
      {
        title: "Database Status",
        value: metrics.dbStatus,
        hint: "Backend connectivity"
      }
    ],
    todo: [
      "Review students with low midterm scores",
      "Confirm attendance for this week",
      "Update grade entries before deadline"
    ]
  },
  STUDENT: {
    heading: "Student Learning Dashboard",
    description:
      "Check your subjects, monitor grades, and follow your registration timeline.",
    cards: (metrics) => [
      {
        title: "Subject Catalog",
        value: String(metrics.subjects),
        hint: "Subjects available for review"
      },
      {
        title: "Learning Status",
        value: "On Track",
        hint: "Use grades/reports tabs for details"
      },
      {
        title: "Database Status",
        value: metrics.dbStatus,
        hint: "Platform service availability"
      }
    ],
    todo: [
      "Review your weekly study plan",
      "Check newly posted grades",
      "Confirm upcoming registration windows"
    ]
  }
};

export const DashboardPage = () => {
  const { user } = useAuth();
  const [metrics, setMetrics] = useState<DashboardMetrics>({
    students: 0,
    subjects: 0,
    lecturers: 0,
    dbStatus: "Unknown"
  });
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const loadMetrics = async () => {
      setError(null);
      setIsLoading(true);

      try {
        const [subjectList, health] = await Promise.all([
          subjectsService.getAll(),
          systemService.healthDb()
        ]);

        let studentCount = 0;
        let lecturerCount = 0;

        if (user?.role === "ADMIN" || user?.role === "LECTURER") {
          const students = await studentsService.getAll();
          studentCount = students.length;
        }

        if (user?.role === "ADMIN") {
          const lecturers = await lecturersService.getAll();
          lecturerCount = lecturers.length;
        }

        setMetrics({
          students: studentCount,
          subjects: subjectList.length,
          lecturers: lecturerCount,
          dbStatus: health.status
        });
      } catch (err) {
        setError(getApiError(err, "Unable to load dashboard metrics."));
      } finally {
        setIsLoading(false);
      }
    };

    void loadMetrics();
  }, [user?.role]);

  const dashboard = useMemo(() => {
    if (!user) {
      return dashboardByRole.STUDENT;
    }

    return dashboardByRole[user.role];
  }, [user]);

  return (
    <section className="dashboard-grid">
      <article className="card dashboard-hero">
        <p className="badge">{user?.role ?? "GUEST"} DASHBOARD</p>
        <h2>{dashboard.heading}</h2>
        <p>{dashboard.description}</p>
      </article>

      <article className="card">
        <h3>Highlights</h3>
        {isLoading && <p>Loading dashboard metrics...</p>}
        {error && <p className="error-text">{error}</p>}
        <div className="metric-list">
          {dashboard.cards(metrics).map((item) => (
            <div key={item.title} className="metric-item">
              <p className="metric-title">{item.title}</p>
              <p className="metric-value">{item.value}</p>
              <p className="metric-hint">{item.hint}</p>
            </div>
          ))}
        </div>
      </article>

      <article className="card">
        <h3>Today Checklist</h3>
        <ul className="todo-list">
          {dashboard.todo.map((item) => (
            <li key={item}>{item}</li>
          ))}
        </ul>
      </article>
    </section>
  );
};
