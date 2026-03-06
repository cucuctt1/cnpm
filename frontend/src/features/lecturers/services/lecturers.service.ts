import { httpClient } from "../../../shared/api/httpClient";
import { Lecturer } from "../../../shared/types/lecturer";

type LecturerListPayload =
  | Lecturer[]
  | { items?: Lecturer[]; data?: Lecturer[]; $values?: Lecturer[] };

const toLecturerList = (payload: LecturerListPayload): Lecturer[] => {
  if (Array.isArray(payload)) {
    return payload;
  }

  if (Array.isArray(payload.items)) {
    return payload.items;
  }

  if (Array.isArray(payload.data)) {
    return payload.data;
  }

  if (Array.isArray(payload.$values)) {
    return payload.$values;
  }

  throw new Error("Invalid lecturers response format.");
};

export const lecturersService = {
  async getAll() {
    const response = await httpClient.get<LecturerListPayload>("/api/lecturers");
    return toLecturerList(response.data);
  },
  async getById(maGiangVien: string) {
    const response = await httpClient.get<Lecturer>(`/api/lecturers/${maGiangVien}`);
    return response.data;
  }
};
