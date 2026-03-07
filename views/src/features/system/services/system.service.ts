import { httpClient } from "../../../shared/api/httpClient";
import { HealthResponse, MessageResponse, SeedStatus } from "../../../shared/types/system";

export const systemService = {
  async healthDb() {
    const response = await httpClient.get<HealthResponse>("/api/health/db");
    return response.data;
  },
  async seedStatus() {
    const response = await httpClient.get<SeedStatus>("/api/debug/seed/status");
    return response.data;
  },
  async runSeed() {
    const response = await httpClient.get<MessageResponse>("/api/debug/seed/run");
    return response.data;
  }
};
