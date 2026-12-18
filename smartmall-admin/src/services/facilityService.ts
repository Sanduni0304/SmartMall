import api from "./api";

import type {
    Facility,
    CreateFacilityRequest,
    UpdateFacilityRequest,
} from "../types/facility";

export const facilityService = {

    // GET ALL FACILITIES

    async getAll(signal?: AbortSignal): Promise<Facility[]> {
        const response = await api.get<Facility[]>(
            "/Facilities",
            { signal }
        );

        return response.data;
    },

    // GET FACILITY BY ID

    async getById(id: number): Promise<Facility> {
        const response = await api.get<Facility>(
            `/Facilities/${id}`
        );

        return response.data;
    },

    // CREATE FACILITY

    async create(
        data: CreateFacilityRequest
    ): Promise<Facility> {
        const response = await api.post<Facility>(
            "/Facilities",
            data
        );

        return response.data;
    },

    // UPDATE FACILITY

    async update(
        id: number,
        data: UpdateFacilityRequest
    ): Promise<void> {
        await api.put(`/Facilities/${id}`, data);
    },

    // DELETE FACILITY

    async remove(id: number): Promise<void> {
        await api.delete(`/Facilities/${id}`);
    },
};