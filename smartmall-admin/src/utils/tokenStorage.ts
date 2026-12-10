const TOKEN_KEY = "smartmall_admin_token";

export const tokenStorage = {
  getToken(): string | null {
    return sessionStorage.getItem(TOKEN_KEY);
  },

  setToken(token: string): void {
    sessionStorage.setItem(TOKEN_KEY, token);
  },

  removeToken(): void {
    sessionStorage.removeItem(TOKEN_KEY);
  },
};