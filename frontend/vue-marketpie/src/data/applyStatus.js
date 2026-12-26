// 報名的審核與繳費分開記錄，畫面上再組合成使用者看得懂的「階段」
// reviewStatus：pending 待審核 / approved 審核通過 / rejected 不通過
// paymentStatus：null 尚未開始 / unpaid 待繳費 / checking 繳費待確認 / paid 已繳費 / expired 逾期 / refunded 已退款
// 後端 GET /api/applications 目前只會回傳 null、unpaid、paid、expired、refunded
// paymentDeadline：繳費期限（審核通過當天算第 1 天，第 5 天 23:59，不晚於市集開始前 5 天），只有 unpaid、expired 有值
// 攤商停在報名相關頁面（我的申請、報名詳情、總覽）時，背景重抓報名狀態的間隔
export const APPLY_REFRESH_INTERVAL = 15 * 1000;

export const stages = [
  { key: "all", label: "全部報名" },
  { key: "review", label: "待審核" },
  { key: "payment", label: "待繳費" },
  { key: "checking", label: "繳費待確認" },
  { key: "success", label: "報名成功" },
  { key: "failed", label: "報名失敗" },
];

// 歷史紀錄：市集結束或下架的報名（market.state 由後端判斷：open / ended / removed）
// 只顯示最後結果，不再顯示「待審核」「待繳費」這種還要動作的狀態
export const historyStages = [
  { key: "all", label: "全部紀錄" },
  { key: "attended", label: "已參加" },
  { key: "rejected", label: "未通過" },
  { key: "incomplete", label: "未完成" },
  { key: "refunded", label: "已退款" },
  { key: "removed", label: "市集已下架" },
];

// 會員中心的本機示範報名沒有 market，一律不算歷史
export const isHistory = (application) =>
  ["ended", "removed"].includes(application.market?.state);

export function getHistoryStage({ reviewStatus, paymentStatus, market }) {
  if (reviewStatus === "rejected") return "rejected";
  if (paymentStatus === "refunded") return "refunded";
  if (market.state === "removed") return "removed";
  if (paymentStatus === "paid") return "attended";
  return "incomplete"; // 市集結束時還在待審核或待繳費
}

export function getStage({ reviewStatus, paymentStatus }) {
  if (reviewStatus === "rejected") return "failed";
  if (reviewStatus !== "approved") return "review";
  if (paymentStatus === "paid") return "success";
  if (paymentStatus === "checking") return "checking";
  if (paymentStatus === "expired" || paymentStatus === "refunded")
    return "failed";
  return "payment";
}

// 後端日期是 ISO 字串，例如 "2026-10-02T00:00:00"
const toDate = (value) =>
  new Date(value).toLocaleDateString("zh-TW", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
  });

export function formatDate(value) {
  return value ? toDate(value) : "";
}

// 繳費期限：10/20（二）23:59
const weekDays = ["日", "一", "二", "三", "四", "五", "六"];
export function formatDeadline(value) {
  if (!value) return "";
  const date = new Date(value);
  const time = date.toTimeString().slice(0, 5);
  return `${date.getMonth() + 1}/${date.getDate()}（${weekDays[date.getDay()]}）${time}`;
}

// 繳費期限剩不到 1 天
export const isDeadlineNear = (value) =>
  !!value && new Date(value) - Date.now() < 24 * 60 * 60 * 1000;

// 市集日期：同一天只顯示一次
export function formatDateRange(start, end) {
  const from = formatDate(start);
  const to = formatDate(end);
  return !to || from === to ? from : `${from} – ${to}`;
}

export function stageLabel(application) {
  if (isHistory(application)) {
    const key = getHistoryStage(application);
    return historyStages.find((stage) => stage.key === key).label;
  }
  if (application.reviewStatus === "rejected") return "未通過審核";
  if (application.paymentStatus === "expired") return "逾期未繳費";
  if (application.paymentStatus === "refunded") return "已退款";
  const key = getStage(application);
  return stages.find((stage) => stage.key === key).label;
}
