import { http } from "./http";

// 品牌列表：{ keyword, categoryGroup, sort, page, pageSize } → BrandListDTO
// 空的條件不放進網址，避免後端收到空字串
export function getBrands(query = {}) {
  const params = Object.fromEntries(
    Object.entries(query).filter(([, v]) => v !== "" && v != null),
  );
  return http("/api/brands", { query: params });
}

// 品牌詳情；找不到或資料不完整（未公開）回 404（ApiError）
// 一般會員登入時 isFollowing 表示是否已追蹤
export function getBrand(stallId) {
  return http(`/api/brands/${stallId}`);
}

// 品牌行事曆：{ from, to }（不給是今天起一年內）→ CalendarItemDTO[]，臨時不出攤的也會列出
export function getBrandCalendar(stallId, query = {}) {
  return http(`/api/brands/${stallId}/calendar`, { query });
}

// 品牌公告：{ page, pageSize } → { items, totalCount }
export function getBrandAnnouncements(stallId, query = {}) {
  return http(`/api/brands/${stallId}/announcements`, { query });
}

// 我追蹤的品牌（限一般會員，我的收藏用）→ BrandListItemDTO[]，最近追蹤的在前
export const getFollowedBrands = () => http("/api/brands/following");

// 追蹤／取消追蹤（限一般會員）→ { isFollowing, followerCount }
export const followBrand = (stallId) =>
  http(`/api/brands/${stallId}/follow`, { method: "PUT" });
export const unfollowBrand = (stallId) =>
  http(`/api/brands/${stallId}/follow`, { method: "DELETE" });
