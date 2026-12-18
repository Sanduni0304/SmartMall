export type ImageFolder =
  | "shops"
  | "food-dining"
  | "entertainment"
  | "facilities"
  | "promotions";

export interface ImageUploadResponse {
  imageUrl: string;
  fileName: string;
  filePath: string;
  message: string;
}