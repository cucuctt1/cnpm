import { httpClient } from "../../../shared/api/httpClient";
import { TranscriptItem } from "../../../shared/types/report";

export const reportsService = {
  async getTranscript(mssv: string) {
    const response = await httpClient.get<TranscriptItem[]>(
      `/api/reports/students/${mssv}/transcript`
    );
    return response.data;
  }
};
