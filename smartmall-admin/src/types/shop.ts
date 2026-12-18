export interface Shop {
  id: number;
  name: string;
  description: string;
  imageUrl: string;
  unitNumber: string;

  floorId: number;
  categoryId: number;
  mapNodeId: number | null;

  mapX: number;
  mapY: number;

  openTime: string;
  closeTime: string;
  hotlineNumber: string;

  categoryName: string;
  locationText: string;
}

export interface CreateShopRequest {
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

export interface UpdateShopRequest
  extends CreateShopRequest {
  id: number;
}