import type { ApiResult } from "@/lib/http/types";

export interface UserProfile {
  id: string;
  email: string;
  fullName: string;
  role: string;
  createdAt: string;
}

export interface AuthSession {
  accessToken: string;
  accessTokenExpiresAt: string;
  user: UserProfile;
}

export interface LoginInput {
  email: string;
  password: string;
}

export interface RegisterInput {
  email: string;
  password: string;
  fullName: string;
}

export interface PasswordRuleStatus {
  id: string;
  label: string;
  passed: boolean;
}

/**
 * DIP boundary for authentication and session operations.
 * Components and hooks depend on this interface rather than concrete HTTP calls.
 */
export interface AuthApiService {
  register(input: RegisterInput): Promise<ApiResult<AuthSession>>;
  login(input: LoginInput): Promise<ApiResult<AuthSession>>;
  refresh(): Promise<ApiResult<AuthSession>>;
  logout(): Promise<ApiResult<void>>;
  me(accessToken: string): Promise<ApiResult<UserProfile>>;
}
