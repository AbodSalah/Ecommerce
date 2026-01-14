export enum PromotionScope {
  None = 0,
  AllProducts = 1,
  ByBrand = 2,
  ByCategory = 3
}

export enum PromotionStatus {
  Active = 1,
  Deleted = 2,
  Deactive = 3
}

export interface Promotion {
  id: number;
  title: string;
  subtitle: string;
  description: string;
  ctaLink: string;
  imageUrl: string;
  status: PromotionStatus;
  startDate: string;
  endDate: string;
  discountPercentage: number;
  discountAmount: number;
  productIds: number[]; 
  scope: PromotionScope;
  brands?: string[];
  categories?: string[];
  linkedProducts: number;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
}

export interface PromotionsResponse {
  items: Promotion[];
  totalItems: number;
  totalPages: number;
  currentPage: number;
}

export interface PromotionCreateRequest {
  title: string;
  subtitle?: string;
  description?: string;
  ctaLink?: string;
  imageUrl?: string;
  startDate: string;
  endDate: string;
  discountPercentage: number;
  discountAmount: number;
  scope: PromotionScope;
}