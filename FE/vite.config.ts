import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { fileURLToPath, URL } from 'node:url'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [tailwindcss(), react()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  server: {
    // Strict on purpose: the API allow-lists this exact origin (Cors:AllowedOrigins),
    // so silently moving to 5174 would break every authenticated call.
    port: 5173,
    strictPort: true,
  },
})
