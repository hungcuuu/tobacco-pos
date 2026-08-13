import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ProductForm } from './ProductForm'
import { productApi } from './productApi'
import type { Product, ProductInput } from './types'

const vnd = new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND', maximumFractionDigits: 0 })

export function ProductPage() {
  const client = useQueryClient()
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState('')
  const [editing, setEditing] = useState<Product | null | undefined>(undefined)
  const products = useQuery({ queryKey: ['products', search, status], queryFn: () => productApi.list(search, status) })
  const save = useMutation({
    mutationFn: (input: ProductInput) => editing ? productApi.update(editing.id, input) : productApi.create(input),
    onSuccess: () => { client.invalidateQueries({ queryKey: ['products'] }); setEditing(undefined) },
  })
  const toggle = useMutation({ mutationFn: (p: Product) => productApi.setStatus(p.id, !p.isActive),
    onSuccess: () => client.invalidateQueries({ queryKey: ['products'] }) })

  return <section>
    <div className="page-title"><div><h1>Product management</h1><p>Manage sellable SKUs and prices.</p></div><button onClick={() => setEditing(null)}>Create product</button></div>
    <div className="filters"><input aria-label="Search products" placeholder="Search SKU, barcode, name, or brand" value={search} onChange={e => setSearch(e.target.value)} />
      <select aria-label="Filter by status" value={status} onChange={e => setStatus(e.target.value)}><option value="">All statuses</option><option value="true">Active</option><option value="false">Inactive</option></select></div>
    {(editing !== undefined) && <ProductForm product={editing} busy={save.isPending} onSave={value => save.mutate(value)} onCancel={() => setEditing(undefined)} />}
    {save.error && <p className="error">{save.error.message}</p>}
    {products.isLoading && <p>Loading products…</p>}
    {products.error && <p className="error">Could not load products: {products.error.message}</p>}
    {products.data?.items.length === 0 && <div className="empty">No products match your filters.</div>}
    {!!products.data?.items.length && <div className="table-wrap"><table><thead><tr><th>Product</th><th>SKU / Barcode</th><th>Unit</th><th>Cost</th><th>Selling</th><th>Status</th><th></th></tr></thead><tbody>
      {products.data.items.map(p => <tr key={p.id}><td><strong>{p.name}</strong><small>{p.brand ?? 'No brand'}</small></td><td>{p.sku}<small>{p.barcode ?? 'No barcode'}</small></td><td>{p.unit}</td><td>{vnd.format(p.costPrice)}</td><td>{vnd.format(p.sellingPrice)}</td><td><span className={p.isActive ? 'active' : 'inactive'}>{p.isActive ? 'Active' : 'Inactive'}</span></td><td className="row-actions"><button className="link" onClick={() => setEditing(p)}>Edit</button><button className="link" disabled={toggle.isPending} onClick={() => toggle.mutate(p)}>{p.isActive ? 'Deactivate' : 'Activate'}</button></td></tr>)}
    </tbody></table></div>}
  </section>
}
