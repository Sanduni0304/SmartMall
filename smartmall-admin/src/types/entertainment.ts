export interface Entertainment {
  id: number;
  name: string;
  description: string;
  imageUrl: string | null;
  unitNumber: string;

  floorId: number;
  categoryId: number;

  openTime: string | null;
  closeTime: string | null;
  hotline: string;

  categoryName: string;
  locationText: string;

  mapNodeId: number | null;
  mapX: number;
  mapY: number;
}

export interface CreateEntertainmentRequest {
  name: string;
  description: string;
  imageUrl: string | null;
  unitNumber: string;

  floorId: number;
  categoryId: number;
  mapNodeId: number | null;

  openTime: string | null;
  closeTime: string | null;
  hotline: string;
}

export type UpdateEntertainmentRequest =
  CreateEntertainmentRequest;