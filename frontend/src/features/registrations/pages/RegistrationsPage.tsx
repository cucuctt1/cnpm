import { FormEvent, useState } from "react";
import { registrationsService } from "../services/registrations.service";
import { Registration } from "../../../shared/types/registration";
import { getApiError } from "../../../shared/utils/errors";

export const RegistrationsPage = () => {
  const [mssv, setMssv] = useState("");
  const [mlhp, setMlhp] = useState("");
  const [list, setList] = useState<Registration[]>([]);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const loadList = async (studentId: string) => {
    setError(null);
    setMessage(null);

    try {
      const data = await registrationsService.getByStudent(studentId);
      setList(data);
    } catch (err) {
      setError(getApiError(err, "Unable to load registrations."));
    }
  };

  const onSearch = async (event: FormEvent) => {
    event.preventDefault();
    if (!mssv.trim()) {
      setError("MSSV is required.");
      return;
    }
    await loadList(mssv.trim());
  };

  const onCreate = async (event: FormEvent) => {
    event.preventDefault();
    setError(null);
    setMessage(null);

    try {
      const response = await registrationsService.create({
        mssv: mssv.trim(),
        mlhp: mlhp.trim()
      });
      setMessage(response.message || "Registration created.");
      await loadList(mssv.trim());
    } catch (err) {
      setError(getApiError(err, "Unable to create registration."));
    }
  };

  const onDelete = async (item: Registration) => {
    setError(null);
    setMessage(null);

    try {
      await registrationsService.remove(item.mssv, item.mlhp);
      setMessage("Registration removed.");
      await loadList(item.mssv);
    } catch (err) {
      setError(getApiError(err, "Unable to delete registration."));
    }
  };

  return (
    <section className="grid-two">
      <article className="card">
        <h2>Registrations</h2>
        <form className="form-grid" onSubmit={onSearch}>
          <label htmlFor="search-mssv">Student MSSV</label>
          <input
            id="search-mssv"
            value={mssv}
            onChange={(event) => setMssv(event.target.value)}
            required
          />
          <button type="submit">Load Registrations</button>
        </form>

        <form className="form-grid" onSubmit={onCreate}>
          <label htmlFor="new-mlhp">Class Section (MLHP)</label>
          <input
            id="new-mlhp"
            value={mlhp}
            onChange={(event) => setMlhp(event.target.value)}
            required
          />
          <button type="submit">Create Registration</button>
        </form>
        {message && <p className="success-text">{message}</p>}
        {error && <p className="error-text">{error}</p>}
      </article>

      <article className="card">
        <h3>Student Registration List</h3>
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>MSSV</th>
                <th>MLHP</th>
                <th>Action</th>
              </tr>
            </thead>
            <tbody>
              {list.map((item) => (
                <tr key={`${item.mssv}-${item.mlhp}`}>
                  <td>{item.mssv}</td>
                  <td>{item.mlhp}</td>
                  <td>
                    <button className="secondary" onClick={() => onDelete(item)}>
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
              {list.length === 0 && (
                <tr>
                  <td colSpan={3}>No registrations loaded.</td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </article>
    </section>
  );
};
