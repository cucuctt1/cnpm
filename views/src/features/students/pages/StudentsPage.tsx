import { FormEvent, useEffect, useState } from "react";
import { studentsService } from "../services/students.service";
import { Student } from "../../../shared/types/student";
import { getApiError } from "../../../shared/utils/errors";
import { useAuth } from "../../../shared/store/authStore";

export const StudentsPage = () => {
  const { hasRole } = useAuth();
  const isAdmin = hasRole(["ADMIN"]);
  const [students, setStudents] = useState<Student[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [message, setMessage] = useState<string | null>(null);

  const [mssv, setMssv] = useState("");
  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [phone, setPhone] = useState("");
  const [className, setClassName] = useState("");
  const [maKhoa, setMaKhoa] = useState("");

  const loadStudents = async () => {
    setError(null);
    setIsLoading(true);

    try {
      const data = await studentsService.getAll();
      setStudents(data);
    } catch (err) {
      setError(getApiError(err, "Unable to load students for your role."));
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    void loadStudents();
  }, []);

  const resetForm = () => {
    setMssv("");
    setFullName("");
    setEmail("");
    setPhone("");
    setClassName("");
    setMaKhoa("");
  };

  const onCreate = async (event: FormEvent) => {
    event.preventDefault();
    setError(null);
    setMessage(null);

    try {
      await studentsService.create({
        mssv: mssv.trim(),
        fullName: fullName.trim(),
        email: email.trim() || undefined,
        phone: phone.trim() || undefined,
        className: className.trim() || undefined,
        maKhoa: maKhoa.trim() || undefined
      });
      setMessage("Student created.");
      resetForm();
      await loadStudents();
    } catch (err) {
      setError(getApiError(err, "Unable to create student."));
    }
  };

  const onUpdate = async () => {
    setError(null);
    setMessage(null);

    try {
      await studentsService.update(mssv.trim(), {
        fullName: fullName.trim(),
        email: email.trim() || undefined,
        phone: phone.trim() || undefined,
        className: className.trim() || undefined,
        maKhoa: maKhoa.trim() || undefined
      });
      setMessage("Student updated.");
      await loadStudents();
    } catch (err) {
      setError(getApiError(err, "Unable to update student."));
    }
  };

  const onDelete = async () => {
    setError(null);
    setMessage(null);

    try {
      await studentsService.remove(mssv.trim());
      setMessage("Student deleted.");
      resetForm();
      await loadStudents();
    } catch (err) {
      setError(getApiError(err, "Unable to delete student."));
    }
  };

  const fillForm = (student: Student) => {
    setMssv(student.mssv);
    setFullName(student.fullName);
    setEmail(student.email || "");
    setPhone(student.phone || "");
    setClassName(student.className || "");
    setMaKhoa(student.maKhoa || "");
  };

  if (isLoading) {
    return <p>Loading students...</p>;
  }

  return (
    <section className="grid-two">
      {isAdmin && (
        <article className="card">
          <h2>Student Management</h2>
          <form className="form-grid" onSubmit={onCreate}>
            <label htmlFor="student-mssv">MSSV</label>
            <input
              id="student-mssv"
              value={mssv}
              onChange={(event) => setMssv(event.target.value)}
              required
            />

            <label htmlFor="student-name">Full Name</label>
            <input
              id="student-name"
              value={fullName}
              onChange={(event) => setFullName(event.target.value)}
              required
            />

            <label htmlFor="student-email">Email</label>
            <input
              id="student-email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
            />

            <label htmlFor="student-phone">Phone</label>
            <input
              id="student-phone"
              value={phone}
              onChange={(event) => setPhone(event.target.value)}
            />

            <label htmlFor="student-class">Class Name</label>
            <input
              id="student-class"
              value={className}
              onChange={(event) => setClassName(event.target.value)}
            />

            <label htmlFor="student-khoa">Department Code</label>
            <input
              id="student-khoa"
              value={maKhoa}
              onChange={(event) => setMaKhoa(event.target.value)}
            />

            <div className="form-actions">
              <button type="submit">Create</button>
              <button type="button" className="secondary" onClick={() => void onUpdate()}>
                Update
              </button>
              <button type="button" className="secondary" onClick={onDelete}>
                Delete
              </button>
            </div>
          </form>
          {message && <p className="success-text">{message}</p>}
          {error && <p className="error-text">{error}</p>}
        </article>
      )}

      <article className="card">
        <h2>Students</h2>
        <p>Total: {students.length}</p>
        {error && <p className="error-text">{error}</p>}
        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>MSSV</th>
                <th>Full Name</th>
                <th>Email</th>
                <th>Class</th>
                <th>Department</th>
                {isAdmin && <th>Pick</th>}
              </tr>
            </thead>
            <tbody>
              {students.map((student) => (
                <tr key={student.mssv}>
                  <td>{student.mssv}</td>
                  <td>{student.fullName}</td>
                  <td>{student.email || "-"}</td>
                  <td>{student.className || "-"}</td>
                  <td>{student.maKhoa || "-"}</td>
                  {isAdmin && (
                    <td>
                      <button
                        className="secondary"
                        onClick={() => fillForm(student)}
                      >
                        Select
                      </button>
                    </td>
                  )}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </article>
    </section>
  );
};
