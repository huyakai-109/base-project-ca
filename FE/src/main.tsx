import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'

import { AppProviders } from '@/app/providers'
import '@/styles/global.css'

const container = document.getElementById('root')

if (container === null) {
  throw new Error('Root element #root is missing from index.html')
}

createRoot(container).render(
  <StrictMode>
    <AppProviders />
  </StrictMode>,
)
