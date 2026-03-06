import { FormEvent, useState } from "react";
import { Grade } from "../../../shared/types/grade";
import { gradesService } from "../services/grades.service";
import { getApiError } from "../../../shared/utils/errors";
import { useAuth } from "../../../shared/store/authStore";

export const GradesPage = () => {
  const { hasRole } = useAuth();
  const canUpsert = hasRole(["ADMIN", "LECTURER"]);
  const [mssv, setMssv] = useState("");
  const [mlhp, setMlhp] = useState("");
  const [diemGK, setDiemGK] = useState("");
  const [diemQT, setDiemQT] = useState("");
  const [diemTK, setDiemTK] = useState("");
  const [list, setList] = useState<Grade[]>([]);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const loadGrades = async (studentId: string) => {
    setError(null);

    try {
      const data = await gradesService.getByStudent(studentId);
      setList(data);
    } catch (err) {
      setError(getApiError(err, "Unable to load grades."));
    }
  };

  const onSearch = async (event: FormEvent) => {
    event.preventDefault();
    if (!mssv.trim()) {
      setError("MSSV is required.");
      return;
    }

    await loadGrades(mssv.trim());
  };

  const onUpsert = async (event: FormEvent) => {
    event.preventDefault();
    setError(null);
    setMessage(null);

    try {
      const saved = await gradesService.upsert({
        mssv: mssv.trim(),
        mlhp: mlhp.trim(),
        diemGK: diemGK ? Number(diemGK) : undefined,
        diemQT: diemQT ? Number(diemQT) : undefined,
        diemTK: diemTK ? Number(diemTK) : undefined
      });
      setMessage(`Grade saved for ${saved.mssv} / ${saved.mlhp}.`);
      await loadGrades(mssv.trim());
    } catch (err) {
      setError(getApiError(err, "Unable to save grade."));
    }
  };

  return (
    <section className="grid-two">
      <article className="card">
        <h2>Grades</h2>
        <form className="form-grid" onSubmit={onSearch}>
          <label htmlFor="grade-mssv">Student MSSV</label>
          <input
            id="grade-mssv"
            value={mssv}
            onChange={(event) => setMssv(event.target.value)}
            required
          />
          <button type="submit">Load Grades</button>
        </form>

        {canUpsert && (
          <form className="form-grid" onSubmit={onUpsert}>
            <label htmlFor="grade-mlhp">Class Section (MLHP)</label>
            <input
              id="grade-mlhp"
              value={mlhp}
              onChange={(event) => setMlhp(event.target.value)}
              required
            />

            <label htmlFor="diem-gk">Midterm (diemGK)</label>
            <input
              id="diem-gk"
              type="number"
              step="0.1"
              value={diemGK}
              onChange={(event) => setDiemGK(event.target.value)}
            />

            <label htmlFor="diem-qt">Continuous (diemQT)</label>
            <input
              id="diem-qt"
              type="number"
              step="0.1"
              value={diemQT}
              onChange={(event) => setDiemQT(event.target.value)}
            />

            <label htmlFor="diem-tk">Final (diemTK)</label>
            <input
              id="diem-tk"
              type="number"
              step="0.1"
              value={diemTK}
              onChange={(event) => setDiemTK(event.target.value)}
            />

            <button type="submit">Create / Update Grade</button>
          </form>
        )}

        {message && <p className="success-text">{message}</p>}
        {error && <p className="error-text">{error}</p>}
      </article>

      <article className="card">
        <h3>Student Grade List</h3>
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>MLHP</th>
                <th>GK</th>
                <th>QT</th>
                <th>TK</th>
                <th>Result</th>
              </tr>
            </thead>
            <tbody>
              {list.map((grade) => (
                <tr key={`${grade.mssv}-${grade.mlhp}`}>
                  <td>{grade.mlhp}</td>
                  <td>{grade.diemGK ?? "-"}</td>
                  <td>{grade.diemQT ?? "-"}</td>
                  <td>{grade.diemTK ?? "-"}</td>
                  <td>{grade.ketQua ?? "-"}</td>
                </tr>
              ))}
              {list.length === 0 && (
                <tr>
                  <td colSpan={5}>No grades loaded.</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </article>
    </section>
  );
};
