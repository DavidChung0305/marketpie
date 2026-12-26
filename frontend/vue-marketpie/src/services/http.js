const BASE = import.meta.env.VITE_API_BASE_URL ?? "";

// http.js 不能 import store（會循環相依），所以 401 的處理由 main.js 註冊進來
let onUnauthorized = () => {};
export function setUnauthorizedHandler(fn) {
  onUnauthorized = fn;
}

export class ApiError extends Error {
  constructor(status, data) {
    // ProblemDetails 用 title；ApiAccount 的登入 API 用 message
    super(data?.title || data?.message || `HTTP ${status}`);
    this.status = status;
    this.data = data; // 後端回傳的錯誤內容，例如欄位驗證訊息
  }
}

export async function http(path, { method = "GET", body, query } = {}) {
  const isForm = body instanceof FormData;
  const url = BASE + path + (query ? "?" + new URLSearchParams(query) : "");

  const res = await fetch(url, {
    method,
    credentials: "include", // 讓瀏覽器自動附帶登入 Cookie
    headers: body && !isForm ? { "Content-Type": "application/json" } : {},
    body: isForm ? body : body && JSON.stringify(body),
  });

  if (res.status === 401) onUnauthorized();
  if (!res.ok)
    throw new ApiError(res.status, await res.json().catch(() => null));
  return res.status === 204 ? null : res.json();
}

// 取得後端圖片完整網址
export function getImageUrl(path) {
  if (!path) return "";
  if (/^https?:\/\//i.test(path)) return path;
  const cleanPath = path.replace(/^\//, "");
  if (!BASE) return `/${cleanPath}`;
  return `${BASE.replace(/\/$/, "")}/${cleanPath}`;
}