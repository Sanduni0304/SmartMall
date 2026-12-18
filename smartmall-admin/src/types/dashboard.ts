export interface FloorDistribution {
    floorId: number;
    floorName: string;
    shopCount: number;
    foodDiningCount: number;
    entertainmentCount: number;
    facilityCount: number;
}

export interface ManagerDashboardData {
    totalShops: number;
    totalFoodDining: number;
    totalCategories: number;
    totalEntertainment: number;
    totalFacilities: number;
    activePromotions: number;

    floorDistribution: FloorDistribution[];
}