import api from "./api";

import type {
  ImageFolder,
  ImageUploadResponse,
} from "../types/image";

export const imageService = {
  async upload(
    file: File,
    folder: ImageFolder
  ): Promise<ImageUploadResponse> {
    const formData = new FormData();

    formData.append("file", file);
    formData.append("folder", folder);

    const response =
      await api.post<ImageUploadResponse>(
        "/Images/upload",
        formData,
        {
          headers: {
            "Content-Type": undefined,
          },
          timeout: 60000,
        }
      );

    return response.data;
  },
};