import { httpClient } from "../../../shared/api/httpClient";
import { Subject } from "../../../shared/types/subject";

export const subjectsService = {
  async getAll() {
    const response = await httpClient.get<Subject[]>("/api/subjects");
    return response.data;
  }
};
