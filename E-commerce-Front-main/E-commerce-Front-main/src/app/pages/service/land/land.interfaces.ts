export interface Brand {
  id: number;
  name: string;
  logoUrl: string;
  website?: string;
}

export interface Promotion {
  title: string;
  subtitle: string;
  description: string;
  imageUrl: string;
}