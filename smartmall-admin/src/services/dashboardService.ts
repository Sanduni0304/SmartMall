import api from "./api";
import type { ManagerDashboardData } from "../types/dashboard";

export const dashboardService = {
  async getManagerDashboard(
    signal?: AbortSignal
  ): Promise<ManagerDashboardData> {
    const response = await api.get<ManagerDashboardData>(
      "/AdminDashboard/manager",
      { signal }
    );

    return response.data;
  },
};