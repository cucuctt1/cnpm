export interface HealthResponse {
  status: string;
}

export interface SeedStatus {
  environment: string;
  seeded: boolean;
  counts: Record<string, number>;
}

export interface MessageResponse {
  message: string;
  link?: string;
}
