import { useEffect, useState } from "react";
import { systemService } from "../services/system.service";
import { SeedStatus } from "../../../shared/types/system";
import { getApiError } from "../../../shared/utils/errors";

export const SystemPage = () => {
  const [health, setHealth] = useState<string>("Checking...");
  const [seed, setSeed] = useState<SeedStatus | null>(null);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const load = async () => {
    setError(null);

    try {
      const [healthRes, seedRes] = await Promise.all([
        systemService.healthDb(),
        systemService.seedStatus()
      ]);
      setHealth(healthRes.status);
      setSeed(seedRes);
    } catch (err) {
      setError(getApiError(err, "Unable to load system status."));
    }
  };

  useEffect(() => {
    void load();
  }, []);

  const runSeed = async () => {
    setError(null);
    setMessage(null);

    try {
      const response = await systemService.runSeed();
      setMessage(response.message);
      await load();
    } catch (err) {
      setError(getApiError(err, "Unable to run seed."));
    }
  };

  return (
    <section className="grid-two">
      <article className="card">
        <h2>System Health</h2>
        <p>Database: {health}</p>
        <button onClick={load}>Refresh Status</button>
      </article>

      <article className="card">
        <h3>Debug Seed (Development)</h3>
        <button onClick={runSeed}>Run Seed</button>
        {message && <p className="success-text">{message}</p>}
        {error && <p className="error-text">{error}</p>}
        {seed && (
          <div className="seed-panel">
            <p>Environment: {seed.environment}</p>
            <p>Seeded: {String(seed.seeded)}</p>
            <div className="table-wrapper">
              <table>
                <thead>
                  <tr>
                    <th>Table</th>
                    <th>Count</th>
                  </tr>
                </thead>
                <tbody>
                  {Object.entries(seed.counts).map(([table, count]) => (
                    <tr key={table}>
                      <td>{table}</td>
                      <td>{count}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}
      </article>
    </section>
  );
};
