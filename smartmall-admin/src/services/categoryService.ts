import api from "./api";

import type {
  Category,
  CreateCategoryRequest,
  UpdateCategoryRequest,
} from "../types/category";

export const categoryService = {
  async getAll(
    signal?: AbortSignal
  ): Promise<Category[]> {
    const response = await api.get<Category[]>(
      "/Categories",
      { signal }
    );

    return response.data;
  },

  async getById(id: number): Promise<Category> {
    const response = await api.get<Category>(
      `/Categories/${id}`
    );

    return response.data;
  },

  async create(
    data: CreateCategoryRequest
  ): Promise<Category> {
    const response = await api.post<Category>(
      "/Categories",
      data
    );

    return response.data;
  },

  async update(
    id: number,
    data: UpdateCategoryRequest
  ): Promise<Category> {
    const response = await api.put<Category>(
      `/Categories/${id}`,
      data
    );

    return response.data;
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/Categories/${id}`);
  },
};