import { useEffect, useState } from "react";
import { subjectsService } from "../services/subjects.service";
import { Subject } from "../../../shared/types/subject";
import { getApiError } from "../../../shared/utils/errors";

export const SubjectsPage = () => {
  const [subjects, setSubjects] = useState<Subject[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const load = async () => {
      try {
        const data = await subjectsService.getAll();
        setSubjects(data);
      } catch (err) {
        setError(getApiError(err, "Unable to load subjects."));
      } finally {
        setIsLoading(false);
      }
    };

    void load();
  }, []);

  return (
    <section className="card">
      <h2>Subjects</h2>
      {isLoading && <p>Loading subjects...</p>}
      {error && <p className="error-text">{error}</p>}
      {!isLoading && !error && (
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>Code</th>
                <th>Name</th>
                <th>Credits</th>
                <th>Description</th>
                <th>Department</th>
              </tr>
            </thead>
            <tbody>
              {subjects.map((subject) => (
                <tr key={subject.maMonHoc}>
                  <td>{subject.maMonHoc}</td>
                  <td>{subject.name}</td>
                  <td>{subject.credits}</td>
                  <td>{subject.description || "-"}</td>
                  <td>{subject.maKhoa || "-"}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
};
