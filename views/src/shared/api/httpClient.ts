import axios from "axios";
import { storage } from "../utils/storage";

const normalizeApiPath = (baseURL?: string, url?: string) => {
  if (!baseURL || !url) {
    return url;
  }

  const normalizedBase = baseURL.replace(/\/+$/, "");
  if (!normalizedBase.endsWith("/api")) {
    return url;
  }

  if (url === "/api") {
    return "/";
  }

  if (url.startsWith("/api/")) {
    return url.slice(4);
  }

  return url;
};

export const httpClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || "/api",
  headers: {
    "Content-Type": "application/json"
  }
});

httpClient.interceptors.request.use((config) => {
  config.url = normalizeApiPath(config.baseURL, config.url);

  const token = storage.getToken();

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});
