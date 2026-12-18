import api from "./api";

import type {
  Entertainment,
  CreateEntertainmentRequest,
  UpdateEntertainmentRequest,
} from "../types/entertainment";

export const entertainmentService = {
  async getAll(
    signal?: AbortSignal
  ): Promise<Entertainment[]> {
    const response = await api.get<Entertainment[]>(
      "/Entertainment",
      { signal }
    );

    return response.data;
  },

  async getById(id: number): Promise<Entertainment> {
    const response = await api.get<Entertainment>(
      `/Entertainment/${id}`
    );

    return response.data;
  },

  async create(
    data: CreateEntertainmentRequest
  ): Promise<Entertainment> {
    const response = await api.post<Entertainment>(
      "/Entertainment",
      data
    );

    return response.data;
  },

  async update(
    id: number,
    data: UpdateEntertainmentRequest
  ): Promise<void> {
    await api.put(`/Entertainment/${id}`, data);
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/Entertainment/${id}`);
  },
};