export interface Facility {
    id: number;
    name: string;
    locationText: string;
    description: string;
    iconUrl: string;

    openTime: string | null;
    closeTime: string | null;
    hotlineNumber: string | null;

    floorId: number | null;
    mapNodeId: number | null;

    mapX: number;
    mapY: number;
}

export interface CreateFacilityRequest {
    name: string;
    iconUrl: string;
    floorId: number;
    mapNodeId: number | null;
}

export type UpdateFacilityRequest = CreateFacilityRequest;