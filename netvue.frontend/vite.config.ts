import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-vue';

export default defineConfig({
  plugins: [plugin()],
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
