import type { Role } from "../types/auth";

export const ROLES = {
  OWNER: "Owner",
  MANAGER: "Manager",
  TECHNICAL_OFFICER: "TechnicalOfficer",
} as const;

export const ROLE_LABELS: Record<Role, string> = {
  Owner: "Owner",
  Manager: "Manager",
  TechnicalOfficer: "Technical Officer",
};

export const ROLE_DASHBOARDS: Record<Role, string> = {
  Owner: "/owner/dashboard",
  Manager: "/manager/dashboard",
  TechnicalOfficer: "/technical/dashboard",
};