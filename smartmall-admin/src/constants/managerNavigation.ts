import {
  LayoutDashboard,
  Store,
  Utensils,
  Layers,
  Gamepad2,
  Building2,
  Tags,
  ChartNoAxesCombined,
  UserCircle,
} from "lucide-react";

export const managerNavigation = [
  {
    label: "Dashboard",
    path: "/manager/dashboard",
    icon: LayoutDashboard,
  },
  {
    label: "Shop Management",
    path: "/manager/shops",
    icon: Store,
  },
  {
    label: "Food & Dining",
    path: "/manager/food-dining",
    icon: Utensils,
  },
  {
    label: "Categories",
    path: "/manager/categories",
    icon: Layers,
  },
  {
    label: "Entertainment",
    path: "/manager/entertainment",
    icon: Gamepad2,
  },
  {
    label: "Facilities",
    path: "/manager/facilities",
    icon: Building2,
  },
  {
    label: "Promotions",
    path: "/manager/promotions",
    icon: Tags,
  },
  {
    label: "Reports & Analytics",
    path: "/manager/reports",
    icon: ChartNoAxesCombined,
  },
  {
    label: "My Profile",
    path: "/manager/profile",
    icon: UserCircle,
  },
];