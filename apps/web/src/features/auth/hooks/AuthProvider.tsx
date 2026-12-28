"use client";

import { createContext, useCallback, useEffect, useMemo, useRef, useState } from "react";
import type { ApiResult } from "@/lib/http/types";
import { authApi } from "../api";
import type { AuthApiService, AuthSession, LoginInput, RegisterInput, UserProfile } from "../types";

export interface AuthContextValue {
  user: UserProfile | null;
  accessToken: string | null;
  isHydrating: boolean;
  login: (input: LoginInput) => Promise<ApiResult<AuthSession>>;
  register: (input: RegisterInput) => Promise<ApiResult<AuthSession>>;
  logout: () => Promise<void>;
  refreshSession: () => Promise<ApiResult<AuthSession>>;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

export interface AuthProviderProps {
  children: React.ReactNode;
  service?: AuthApiService;
}

/**
 * Keeps the short-lived JWT access token strictly in memory and restores sessions
 * via the HttpOnly rotating refresh cookie on page reload.
 */
export function AuthProvider({ children, service = authApi }: AuthProviderProps) {
  const [user, setUser] = useState<UserProfile | null>(null);
  const [accessToken, setAccessToken] = useState<string | null>(null);
  const [isHydrating, setIsHydrating] = useState(true);
  const didBootstrap = useRef(false);

  const applySession = useCallback((session: AuthSession | null) => {
    setUser(session?.user ?? null);
    setAccessToken(session?.accessToken ?? null);
  }, []);

  const refreshSession = useCallback(async () => {
    const result = await service.refresh();
    applySession(result.data);
    return result;
  }, [applySession, service]);

  useEffect(() => {
    if (didBootstrap.current) return;
    didBootstrap.current = true;
    void refreshSession().finally(() => setIsHydrating(false));
  }, [refreshSession]);

  const login = useCallback(
    async (input: LoginInput) => {
      const result = await service.login(input);
      if (result.data) applySession(result.data);
      return result;
    },
    [applySession, service],
  );

  const register = useCallback(
    async (input: RegisterInput) => {
      const result = await service.register(input);
      if (result.data) applySession(result.data);
      return result;
    },
    [applySession, service],
  );

  const logout = useCallback(async () => {
    await service.logout();
    applySession(null);
  }, [applySession, service]);

  const value = useMemo<AuthContextValue>(
    () => ({ user, accessToken, isHydrating, login, register, logout, refreshSession }),
    [user, accessToken, isHydrating, login, register, logout, refreshSession],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
