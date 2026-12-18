import api from "./api";
import type { Floor } from "../types/floor";

export const floorService = {
  async getAll(
    signal?: AbortSignal
  ): Promise<Floor[]> {
    const response = await api.get<Floor[]>(
      "/Floors",
      { signal }
    );

    return response.data;
  },
};