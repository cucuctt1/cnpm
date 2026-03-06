import { httpClient } from "../../../shared/api/httpClient";
import { LoginRequest, LoginResponse } from "../../../shared/types/auth";

export const authService = {
  async login(payload: LoginRequest) {
    const response = await httpClient.post<LoginResponse>("/api/auth/login", payload);
    return response.data;
  },
  async changePassword(payload: { currentPassword: string; newPassword: string }) {
    const response = await httpClient.post<{ message: string }>(
      "/api/auth/change-password",
      payload
    );
    return response.data;
  }
};
