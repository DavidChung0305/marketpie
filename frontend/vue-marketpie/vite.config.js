import { fileURLToPath, URL } from "node:url";
import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";
// import VueDevTools from "vite-plugin-vue-devtools";

export default defineConfig({
  plugins: [vue()/*, VueDevTools()*/],
  base: "./",
  resolve: {
    alias: { "@": fileURLToPath(new URL("./src", import.meta.url)) },
  },
  server: {
    host: "127.0.0.1",
    port: 5173,
    strictPort: true,
    // 開發時把後端的網址轉到 ASP.NET Core（prjMarketPie 的 http profile），Cookie 和 CORS 都不用另外設定
    proxy: {
      "/api": { target: "http://localhost:5062", changeOrigin: true },
      "/uploads": { target: "http://localhost:5062", changeOrigin: true },
      "/vendorImages": { target: "http://localhost:5062", changeOrigin: true },
      "/Account": { target: "http://localhost:5062", changeOrigin: true },
    },
    // proxy: {
    //   "/api": { target: "https://localhost:7271", changeOrigin: true, secure: false },
    //   "/uploads": { target: "https://localhost:7271", changeOrigin: true, secure: false },
    //   "/Account": { target: "https://localhost:7271", changeOrigin: true, secure: false },
    // },
    watch: {
      ignored: [
        "**/.browser-test/**",
        "**/.npm-cache/**",
        "**/preview/**",
        "**/*.log",
      ],
    },
  },
  preview: { host: "127.0.0.1", port: 4173, strictPort: true },
});
