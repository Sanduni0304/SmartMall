import api from "./api";

import type {
  FoodDining,
  CreateFoodDiningRequest,
  UpdateFoodDiningRequest,
} from "../types/foodDining";

export const foodDiningService = {
  async getAll(signal?: AbortSignal): Promise<FoodDining[]> {
    const response = await api.get<FoodDining[]>(
      "/FoodDining",
      { signal }
    );

    return response.data;
  },

  async getById(id: number): Promise<FoodDining> {
    const response = await api.get<FoodDining>(
      `/FoodDining/${id}`
    );

    return response.data;
  },

  async create(
    data: CreateFoodDiningRequest
  ): Promise<FoodDining> {
    const response = await api.post<FoodDining>(
      "/FoodDining",
      data
    );

    return response.data;
  },

  async update(
    id: number,
    data: UpdateFoodDiningRequest
  ): Promise<void> {
    await api.put(`/FoodDining/${id}`, data);
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/FoodDining/${id}`);
  },
};