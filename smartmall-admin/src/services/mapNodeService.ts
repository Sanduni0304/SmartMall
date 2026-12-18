import api from "./api";
import type { MapNode } from "../types/mapNode";

export const mapNodeService = {
  async getAll(
    signal?: AbortSignal
  ): Promise<MapNode[]> {
    const response = await api.get<MapNode[]>(
      "/MapNodes",
      { signal }
    );

    return response.data;
  },
};