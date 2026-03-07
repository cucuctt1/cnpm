import { FormEvent, useState } from "react";
import { reportsService } from "../services/reports.service";
import { TranscriptItem } from "../../../shared/types/report";
import { getApiError } from "../../../shared/utils/errors";

export const ReportsPage = () => {
  const [mssv, setMssv] = useState("");
  const [items, setItems] = useState<TranscriptItem[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const onSubmit = async (event: FormEvent) => {
    event.preventDefault();
    setError(null);
    setIsLoading(true);

    try {
      const data = await reportsService.getTranscript(mssv.trim());
      setItems(data);
    } catch (err) {
      setError(getApiError(err, "Unable to load transcript."));
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <section className="card">
      <h2>Transcript Reports</h2>
      <form className="form-inline" onSubmit={onSubmit}>
        <input
          placeholder="Enter MSSV"
          value={mssv}
          onChange={(event) => setMssv(event.target.value)}
          required
        />
        <button type="submit">Load Transcript</button>
      </form>

      {isLoading && <p>Loading report...</p>}
      {error && <p className="error-text">{error}</p>}

      {!isLoading && !error && (
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>MLHP</th>
                <th>Subject</th>
                <th>Credits</th>
                <th>GK</th>
                <th>QT</th>
                <th>TK</th>
                <th>Result</th>
              </tr>
            </thead>
            <tbody>
              {items.map((item) => (
                <tr key={`${item.mlhp}-${item.subjectCode}`}>
                  <td>{item.mlhp}</td>
                  <td>{item.subjectName}</td>
                  <td>{item.credits}</td>
                  <td>{item.diemGK ?? "-"}</td>
                  <td>{item.diemQT ?? "-"}</td>
                  <td>{item.diemTK ?? "-"}</td>
                  <td>{item.ketQua ?? "-"}</td>
                </tr>
              ))}
              {items.length === 0 && (
                <tr>
                  <td colSpan={7}>No transcript records loaded.</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
};
