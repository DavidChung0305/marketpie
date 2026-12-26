// 攤商行事曆（CalendarItemDTO）的顯示工具；攤商後台與品牌頁共用
import { toDateValue } from "@/utils/dateUtils";

const WEEKDAYS = ["日", "一", "二", "三", "四", "五", "六"];

// 2026-10-22T00:00:00 → 2026-10-22
export const dateKey = (value) => value.slice(0, 10);

export const todayKey = () => toDateValue(new Date());

// 用本機時間建立日期，避免 new Date("2026-10-22") 被當成 UTC
const toLocalDate = (value) => {
  const [y, m, d] = dateKey(value).split("-").map(Number);
  return new Date(y, m - 1, d);
};

// 2026-10-22 → 10/22（四）
export function formatDay(value) {
  const date = toLocalDate(value);
  return `${date.getMonth() + 1}/${date.getDate()}（${WEEKDAYS[date.getDay()]}）`;
}

// 開始與結束日期：同一天只顯示一次
export function formatDays(start, end) {
  return !end || dateKey(start) === dateKey(end)
    ? formatDay(start)
    : `${formatDay(start)} – ${formatDay(end)}`;
}

// 10:00–17:00；平台市集沒有設定每日時間時是空字串
export const formatTime = (item) =>
  item.startTime ? `${item.startTime}–${item.endTime}` : "";

export const formatPlace = (item) =>
  [item.city, item.district, item.address].filter(Boolean).join("");

// 平台市集一天一筆，列表時合併成一場（startDate～endDate）；自填行程維持一筆
// 回傳依開始日期排序
export function mergeMarketDays(items) {
  const merged = [];
  const markets = new Map();
  for (const item of items) {
    if (item.source !== "market") {
      merged.push({ ...item, startDate: item.date, endDate: item.date });
      continue;
    }
    const found = markets.get(item.id);
    if (found) {
      if (item.date < found.startDate) found.startDate = item.date;
      if (item.date > found.endDate) found.endDate = item.date;
    } else {
      const entry = { ...item, startDate: item.date, endDate: item.date };
      markets.set(item.id, entry);
      merged.push(entry);
    }
  }
  return merged.sort(
    (a, b) =>
      a.startDate.localeCompare(b.startDate) ||
      (a.startTime ?? "").localeCompare(b.startTime ?? ""),
  );
}

// 月曆的格子：週日開頭，前後補空格到整週；每格 { key: "2026-10-01", day: 1 } 或 null
export function monthCells(year, month) {
  const first = new Date(year, month, 1);
  const days = new Date(year, month + 1, 0).getDate();
  const cells = Array(first.getDay()).fill(null);
  for (let d = 1; d <= days; d++)
    cells.push({ key: toDateValue(new Date(year, month, d)), day: d });
  while (cells.length % 7) cells.push(null);
  return cells;
}

export { WEEKDAYS };
