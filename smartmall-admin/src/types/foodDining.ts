export interface FoodDining {
  id: number;
  name: string;
  description: string;
  imageUrl: string;
  unitNumber: string;

  floorId: number;
  categoryId: number;
  mapNodeId: number | null;

  openTime: string;
  closeTime: string;
  hotlineNumber: string;

  categoryName: string;
  locationText: string;

  mapX: number;
  mapY: number;
}

export interface CreateFoodDiningRequest {
  name: string;
  description: string;
  imageUrl: string;
  unitNumber: string;

  floorId: number;
  categoryId: number;
  mapNodeId: number | null;

  openTime: string;
  closeTime: string;
  hotlineNumber: string;
}

export type UpdateFoodDiningRequest =
  CreateFoodDiningRequest;