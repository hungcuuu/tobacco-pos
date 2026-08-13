import { useEffect } from 'react'
import { useForm } from 'react-hook-form'
import type { Product, ProductInput, ProductUnit } from './types'

type Fields = Omit<ProductInput, 'costPrice' | 'sellingPrice'> & { costPrice: string; sellingPrice: string }
const empty: Fields = { sku: '', barcode: '', name: '', brand: '', unit: 'Pack', costPrice: '0', sellingPrice: '0' }

export function ProductForm({ product, busy, onSave, onCancel }: {
  product: Product | null; busy: boolean; onSave: (value: ProductInput) => void; onCancel: () => void
}) {
  const { register, handleSubmit, reset, formState: { errors } } = useForm<Fields>({ defaultValues: empty })
  useEffect(() => reset(product ? {
    sku: product.sku, barcode: product.barcode, name: product.name, brand: product.brand,
    unit: product.unit, costPrice: String(product.costPrice), sellingPrice: String(product.sellingPrice),
  } : empty), [product, reset])

  const submit = (value: Fields) => onSave({ ...value, barcode: value.barcode || null, brand: value.brand || null,
    costPrice: Number(value.costPrice), sellingPrice: Number(value.sellingPrice) })

  return <form className="product-form" onSubmit={handleSubmit(submit)}>
    <h2>{product ? 'Edit product' : 'Create product'}</h2>
    <label>SKU<input {...register('sku', { required: 'SKU is required', maxLength: 64 })} />{errors.sku && <small>{errors.sku.message}</small>}</label>
    <label>Barcode<input {...register('barcode', { maxLength: 64 })} /></label>
    <label>Name<input {...register('name', { required: 'Name is required', maxLength: 200 })} />{errors.name && <small>{errors.name.message}</small>}</label>
    <label>Brand<input {...register('brand', { maxLength: 100 })} /></label>
    <label>Unit<select {...register('unit')}><option>Piece</option><option>Pack</option><option>Carton</option></select></label>
    <label>Cost price (VND)<input type="number" min="0" step="1" {...register('costPrice', { required: true, min: 0 })} /></label>
    <label>Selling price (VND)<input type="number" min="0" step="1" {...register('sellingPrice', { required: true, min: 0 })} /></label>
    <div className="actions"><button disabled={busy}>{busy ? 'Saving…' : 'Save'}</button><button type="button" className="secondary" onClick={onCancel}>Cancel</button></div>
  </form>
}
