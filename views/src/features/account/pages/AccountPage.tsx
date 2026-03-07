import { FormEvent, useState } from "react";
import { authService } from "../../auth/services/auth.service";
import { getApiError } from "../../../shared/utils/errors";

export const AccountPage = () => {
  const [currentPassword, setCurrentPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const onSubmit = async (event: FormEvent) => {
    event.preventDefault();
    setMessage(null);
    setError(null);

    try {
      const response = await authService.changePassword({
        currentPassword,
        newPassword
      });
      setMessage(response.message);
      setCurrentPassword("");
      setNewPassword("");
    } catch (err) {
      setError(getApiError(err, "Unable to change password."));
    }
  };

  return (
    <section className="card">
      <h2>Account Settings</h2>
      <p>Change your password securely.</p>

      <form className="form-grid" onSubmit={onSubmit}>
        <label htmlFor="current-password">Current Password</label>
        <input
          id="current-password"
          type="password"
          value={currentPassword}
          onChange={(event) => setCurrentPassword(event.target.value)}
          required
        />

        <label htmlFor="new-password">New Password</label>
        <input
          id="new-password"
          type="password"
          value={newPassword}
          onChange={(event) => setNewPassword(event.target.value)}
          required
        />

        <button type="submit">Update Password</button>
      </form>

      {message && <p className="success-text">{message}</p>}
      {error && <p className="error-text">{error}</p>}
    </section>
  );
};
