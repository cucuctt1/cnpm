export type UserRole = "ADMIN" | "LECTURER" | "STUDENT";

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  username: string;
  role: UserRole;
  mustChangePassword: boolean;
}

export interface AuthUser {
  username: string;
  role: UserRole;
  mustChangePassword: boolean;
}
