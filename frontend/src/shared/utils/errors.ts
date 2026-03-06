import { AxiosError } from "axios";

export const getApiError = (error: unknown, fallback: string) => {
  const axiosError = error as AxiosError<{ message?: string; status?: string }>;

  return (
    axiosError.response?.data?.message ||
    axiosError.response?.data?.status ||
    fallback
  );
};
