import { createBrowserRouter } from 'react-router-dom'
import App from '../../App'
import { ProductPage } from '../../features/products/ProductPage'

export const router = createBrowserRouter([
  {
    path: '/',
    element: <App />,
    children: [
      { index: true, element: <ProductPage /> },
      { path: 'products', element: <ProductPage /> },
    ],
  },
])
