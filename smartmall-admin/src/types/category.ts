export interface Category {
  id: number;
  name: string;
  categoryType: string;
}

export interface CreateCategoryRequest {
  name: string;
  categoryType: string;
}

export interface UpdateCategoryRequest {
  name: string;
  categoryType: string;
}