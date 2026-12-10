import api from "./api";

import type {
  LoginRequest,
  LoginResponse,
  User,
} from "../types/auth";

export const authService = {
  async login(
    credentials: LoginRequest
  ): Promise<LoginResponse> {

    const response = await api.post<LoginResponse>(
      "/Auth/login",
      credentials
    );

    return response.data;
  },

  async getCurrentUser(): Promise<User> {

    const response = await api.get<User>(
      "/Auth/me"
    );

    return response.data;
  },
};