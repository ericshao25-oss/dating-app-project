import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  base: '/vue-dist/',
  build: {
    outDir: '../wwwroot/vue-dist',
    emptyOutDir: true,
    rollupOptions: {
      output: {
        // Fixed filenames so the Razor Page can reference them without cache-busting hashes
        entryFileNames: 'assets/app.js',
        chunkFileNames: 'assets/[name].js',
        assetFileNames: 'assets/[name].[ext]',
      },
    },
  },
  server: {
    port: 5173,
    proxy: {
      // Forward API and SignalR calls to the .NET backend
      '/api': {
        target: 'https://localhost:7001',
        changeOrigin: true,
        secure: false,
      },
      '/hubs': {
        target: 'https://localhost:7001',
        changeOrigin: true,
        secure: false,
        ws: true,
      },
    },
  },
})
