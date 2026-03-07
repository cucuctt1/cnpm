import { httpClient } from "../../../shared/api/httpClient";
import {
  CreateStudentRequest,
  Student,
  UpdateStudentRequest
} from "../../../shared/types/student";

export const studentsService = {
  async getAll() {
    const response = await httpClient.get<Student[]>("/api/students");
    return response.data;
  },
  async getByMssv(mssv: string) {
    const response = await httpClient.get<Student>(`/api/students/${mssv}`);
    return response.data;
  },
  async create(payload: CreateStudentRequest) {
    const response = await httpClient.post<Student>("/api/students", payload);
    return response.data;
  },
  async update(mssv: string, payload: UpdateStudentRequest) {
    const response = await httpClient.put<Student>(`/api/students/${mssv}`, payload);
    return response.data;
  },
  async remove(mssv: string) {
    await httpClient.delete(`/api/students/${mssv}`);
  }
};
