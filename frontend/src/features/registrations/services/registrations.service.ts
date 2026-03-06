import { httpClient } from "../../../shared/api/httpClient";
import {
  Registration,
  RegistrationRequest
} from "../../../shared/types/registration";
import { MessageResponse } from "../../../shared/types/system";

export const registrationsService = {
  async getByStudent(mssv: string) {
    const response = await httpClient.get<Registration[]>(
      `/api/registrations/student/${mssv}`
    );
    return response.data;
  },
  async create(payload: RegistrationRequest) {
    const response = await httpClient.post<MessageResponse>(
      "/api/registrations",
      payload
    );
    return response.data;
  },
  async remove(mssv: string, mlhp: string) {
    await httpClient.delete(`/api/registrations?mssv=${mssv}&mlhp=${mlhp}`);
  }
};
