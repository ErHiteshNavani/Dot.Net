import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // Same relative /api paths as nginx serves in Docker, so no CORS setup is needed.
    proxy: { '/api': 'http://localhost:5100' },
  },
});
