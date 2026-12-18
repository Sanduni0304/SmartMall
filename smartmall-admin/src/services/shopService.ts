import api from "./api";

import type {
  Shop,
  CreateShopRequest,
  UpdateShopRequest,
} from "../types/shop";

export const shopService = {
  async getAll(
    signal?: AbortSignal
  ): Promise<Shop[]> {
    const response = await api.get<Shop[]>(
      "/Shops",
      { signal }
    );

    return response.data;
  },

  async getById(id: number): Promise<Shop> {
    const response = await api.get<Shop>(
      `/Shops/${id}`
    );

    return response.data;
  },

  async create(
    data: CreateShopRequest
  ): Promise<Shop> {
    const response = await api.post<Shop>(
      "/Shops",
      data
    );

    return response.data;
  },

  async update(
    id: number,
    data: UpdateShopRequest
  ): Promise<void> {
    await api.put(`/Shops/${id}`, data);
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/Shops/${id}`);
  },
};