import type { Product, ProductInput, ProductPageResult } from './types'

const baseUrl = import.meta.env.VITE_API_URL ?? 'http://localhost:5147'

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${baseUrl}${path}`, {
    ...init,
    headers: { 'Content-Type': 'application/json', ...init?.headers },
  })
  if (!response.ok) {
    const problem = await response.json().catch(() => null)
    throw new Error(problem?.detail ?? problem?.title ?? 'The request could not be completed.')
  }
  return response.json() as Promise<T>
}

export const productApi = {
  list: (search: string, isActive: string) => {
    const params = new URLSearchParams({ page: '1', pageSize: '100' })
    if (search) params.set('search', search)
    if (isActive) params.set('isActive', isActive)
    return request<ProductPageResult>(`/api/products?${params}`)
  },
  create: (input: ProductInput) => request<Product>('/api/products', { method: 'POST', body: JSON.stringify(input) }),
  update: (id: string, input: ProductInput) => request<Product>(`/api/products/${id}`, { method: 'PUT', body: JSON.stringify(input) }),
  setStatus: (id: string, isActive: boolean) => request<Product>(`/api/products/${id}/status`, { method: 'PATCH', body: JSON.stringify({ isActive }) }),
}
