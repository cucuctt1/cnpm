import { httpClient } from "../../../shared/api/httpClient";
import { Grade, UpsertGradeRequest } from "../../../shared/types/grade";

export const gradesService = {
  async getByStudent(mssv: string) {
    const response = await httpClient.get<Grade[]>(`/api/grades/student/${mssv}`);
    return response.data;
  },
  async upsert(payload: UpsertGradeRequest) {
    const response = await httpClient.post<Grade>("/api/grades", payload);
    return response.data;
  }
};
