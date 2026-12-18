export const CATEGORY_TYPES = [
  "Shop",
  "Food",
  "Entertainment",
] as const;

export type CategoryType =
  (typeof CATEGORY_TYPES)[number];