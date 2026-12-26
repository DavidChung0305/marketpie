import { createApp } from "vue";
import { createPinia } from "pinia";
import App from "./App.vue";
import router from "./router";
import { setUnauthorizedHandler } from "./services/http";
import { useUiStore } from "./stores/ui";
import { useAuthStore } from "./stores/auth";
import "./assets/styles/main.css";
import "./assets/styles/components.css";
import theme from "./assets/styles/theme.css?raw";
import "@fortawesome/fontawesome-free/css/all.min.css";

// The browser CDN observes this stylesheet and classes added by lazy Vue routes.
const themeStyle = document.createElement("style");
themeStyle.type = "text/tailwindcss";
themeStyle.dataset.marketpieTheme = "";
themeStyle.textContent = theme;
document.head.append(themeStyle);

// Configure the theme before loading the compiler, so it never applies Preflight.
// Keep this pinned: CDN upgrades should be reviewed with the browser checks.
if (!document.querySelector("script[data-marketpie-tailwind]")) {
  const tailwindScript = document.createElement("script");
  tailwindScript.dataset.marketpieTailwind = "";
  tailwindScript.src =
    "https://cdn.jsdelivr.net/npm/@tailwindcss/browser@4.3.3";
  document.head.append(tailwindScript);
}

if (import.meta.hot) {
  import.meta.hot.accept("./assets/styles/theme.css?raw", (updated) => {
    themeStyle.textContent = updated.default;
  });
  import.meta.hot.dispose(() => themeStyle.remove());
}

const app = createApp(App).use(createPinia()).use(router);

// 後端回 401（未登入或登入過期）：清空登入資料；在攤商專屬頁面就導向登入頁，登入後回到原頁
setUnauthorizedHandler(() => {
  useAuthStore().$reset();
  const route = router.currentRoute.value;
  if (!route.meta.requiresVendor) return;
  useUiStore().notify("登入已過期，請重新登入");
  router.push({ name: "login", query: { redirect: route.fullPath } });
});

app.mount("#app");
