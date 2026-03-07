import { useEffect, useState } from "react";
import { lecturersService } from "../services/lecturers.service";
import { Lecturer } from "../../../shared/types/lecturer";
import { getApiError } from "../../../shared/utils/errors";

export const LecturersPage = () => {
  const [lecturers, setLecturers] = useState<Lecturer[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const load = async () => {
      try {
        const data = await lecturersService.getAll();
        setLecturers(data);
      } catch (err) {
        setError(getApiError(err, "Unable to load lecturers."));
      } finally {
        setIsLoading(false);
      }
    };

    void load();
  }, []);

  return (
    <section className="card">
      <h2>Lecturers</h2>
      {isLoading && <p>Loading lecturers...</p>}
      {error && <p className="error-text">{error}</p>}
      {!isLoading && !error && (
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Full Name</th>
                <th>Email</th>
                <th>Phone</th>
                <th>Department</th>
                <th>Department Code</th>
              </tr>
            </thead>
            <tbody>
              {lecturers.map((lecturer) => (
                <tr key={lecturer.maGiangVien}>
                  <td>{lecturer.maGiangVien}</td>
                  <td>{lecturer.fullName}</td>
                  <td>{lecturer.email || "-"}</td>
                  <td>{lecturer.phone || "-"}</td>
                  <td>{lecturer.department || "-"}</td>
                  <td>{lecturer.maKhoa || "-"}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
};
