export type ProductUnit = 'Piece' | 'Pack' | 'Carton'

export interface Product {
  id: string
  sku: string
  barcode: string | null
  name: string
  brand: string | null
  unit: ProductUnit
  costPrice: number
  sellingPrice: number
  isActive: boolean
  createdAtUtc: string
  updatedAtUtc: string
}

export interface ProductInput {
  sku: string
  barcode: string | null
  name: string
  brand: string | null
  unit: ProductUnit
  costPrice: number
  sellingPrice: number
}

export interface ProductPageResult {
  items: Product[]
  page: number
  pageSize: number
  totalCount: number
}
