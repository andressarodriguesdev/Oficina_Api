/// <reference types="vitest/config" />
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [react()],
  optimizeDeps: {
    exclude: ['lucide-react'],
  },
  server: {
    // Sem VITE_API_URL o frontend chama /api no próprio Vite: repassa para a API
    // (perfil "https" do launchSettings; o certificado de dev não é validado)
    proxy: {
      '/api': {
        target: 'https://localhost:7201',
        changeOrigin: true,
        secure: false,
      },
    },
  },
  test: {
    // Os testes usam localStorage, window.location e renderizam componentes
    environment: 'jsdom',
  },
});
