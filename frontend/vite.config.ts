import babel from "@rolldown/plugin-babel";
import tailwindcss from "@tailwindcss/vite";
import { tanstackRouter } from "@tanstack/router-plugin/vite";
import react, { reactCompilerPreset } from "@vitejs/plugin-react";
import path from "path";
import { defineConfig } from "vite";

// https://vite.dev/config/
export default defineConfig({
  server: {
    port: Number(process.env.PORT ?? 5173),
    // Another port would mean another checkout already runs here, so fail instead of moving on.
    strictPort: true,
    proxy: {
      "/api": {
        target: `https://localhost:${process.env.BACKEND_PORT ?? 7156}`,
        changeOrigin: true,
        secure: false,
      },
    },
  },
  resolve: {
    alias: {
      "@": path.resolve(import.meta.dirname, "./src"),
    },
  },
  plugins: [
    tanstackRouter({
      target: "react",
      autoCodeSplitting: true,
    }),
    react(),
    babel({
      presets: [reactCompilerPreset()],
    }),
    tailwindcss(),
  ],
  build: {
    outDir: path.resolve(import.meta.dirname, "../backend/src/Heapify.Presentation/wwwroot"),
    emptyOutDir: true,
  },
});
