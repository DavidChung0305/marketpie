import { http } from "./http";

// 一般會員的通知（Header 小鈴鐺）：{ page, pageSize } → { items, unreadCount, totalCount }
// type：5 品牌新行程、6 品牌公告、7 臨時不出攤
export const getNotifications = (query = {}) =>
  http("/api/notifications", { query });

export const markAsRead = (id) =>
  http(`/api/notifications/${id}/read`, { method: "POST" });

export const markAllAsRead = () =>
  http("/api/notifications/read-all", { method: "POST" });
