import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-vue';
import tailwindcss from '@tailwindcss/vite';

export default defineConfig({
  plugins: [plugin(), tailwindcss()],
  server: {
    port: 63113,
    proxy: {
      '/api': {
        target: 'https://localhost:7122',
        secure: false,
      }
    }
  }
})
