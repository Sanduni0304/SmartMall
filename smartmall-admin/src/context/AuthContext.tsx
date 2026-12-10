import {
  createContext,
  useEffect,
  useState,
} from "react";

import type { ReactNode } from "react";

import type {
  AuthContextType,
  LoginRequest,
  User,
} from "../types/auth";

import { authService } from "../services/authService";
import { tokenStorage } from "../utils/tokenStorage";

export const AuthContext =
  createContext<AuthContextType | undefined>(undefined);

interface AuthProviderProps {
  children: ReactNode;
}

export function AuthProvider({
  children,
}: AuthProviderProps) {

  const [user, setUser] = useState<User | null>(null);

  const [isLoading, setIsLoading] = useState(true);

  // Restore session when page refreshes
  useEffect(() => {

    const restoreSession = async () => {

      const token = tokenStorage.getToken();

      if (!token) {
        setIsLoading(false);
        return;
      }

      try {

        const currentUser =
          await authService.getCurrentUser();

        setUser(currentUser);

      } catch {

        tokenStorage.removeToken();
        setUser(null);

      } finally {

        setIsLoading(false);

      }
    };

    void restoreSession();

  }, []);

  // Login
  const login = async (
    credentials: LoginRequest
  ): Promise<User> => {

    const response =
      await authService.login(credentials);

    tokenStorage.setToken(response.token);

    setUser(response.user);

    return response.user;
  };

  // Logout
  const logout = () => {

    tokenStorage.removeToken();

    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: user !== null,
        isLoading,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}