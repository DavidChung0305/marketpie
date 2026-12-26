import { http } from "./http";

// 攤商自己的行事曆與公告，後端從 Cookie 認人
// 行事曆：{ from, to }（yyyy-MM-dd，最多 366 天）→ CalendarItemDTO[]
//   source 是 market（平台市集，一天一筆）或 event（自填行程）
export const getMyCalendar = (query = {}) =>
  http("/api/vendor/calendar", { query });

// 自填行程：新增會通知追蹤者；修改不重發通知
export const createEvent = (data) =>
  http("/api/vendor/events", { method: "POST", body: data });
export const updateEvent = (id, data) =>
  http(`/api/vendor/events/${id}`, { method: "PUT", body: data });
// 已經通知過追蹤者、還沒過去的行程，刪除時後端會再通知追蹤者「行程取消」
export const deleteEvent = (id) =>
  http(`/api/vendor/events/${id}`, { method: "DELETE" });

// 臨時不出攤：{ source, id, reason }，會通知追蹤者（平台市集另外通知收藏該場的會員）
export const cancelCalendarItem = (data) =>
  http("/api/vendor/calendar/cancel", { method: "POST", body: data });

// 公告：發布時通知追蹤者；刪除時連同已送出的通知一起收回
export const getMyAnnouncements = (query = {}) =>
  http("/api/vendor/announcements", { query });
export const createAnnouncement = (data) =>
  http("/api/vendor/announcements", { method: "POST", body: data });
export const deleteAnnouncement = (id) =>
  http(`/api/vendor/announcements/${id}`, { method: "DELETE" });
