// 日期：2026-10-12T00:00:00 → 2026/10/12
export function formatDate(value) {
    if (!value) return "尚未設定";

    return value.slice(0, 10).replaceAll("-", "/");
}

// 日期時間：2026-10-12T10:30:45 → 2026/10/12 10:30:45
export function formatDateTime(value) {
    if (!value) return "尚無紀錄";

    return value.slice(0, 19)
        .replace("T", " ")
        .replaceAll("-", "/");
}

// 日期區間：相同日期只顯示一次
export function formatDateRange(start, end) {
    if (!start) return "尚未設定";

    const from = formatDate(start);
    const to = end ? formatDate(end) : "";

    return !to || from === to
        ? from
        : `${from} ～ ${to}`;
}
// 週末區間（本機時間）：weeksLater 0 是這週末，1 是下週末
// 今天已經是週六或週日時，「這週末」從今天算到週日
export function weekendRange(weeksLater = 0) {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const day = today.getDay();
    const saturday = new Date(today);
    saturday.setDate(today.getDate() + (day === 0 ? -1 : 6 - day) + weeksLater * 7);
    const sunday = new Date(saturday);
    sunday.setDate(saturday.getDate() + 1);
    const from = weeksLater === 0 && day === 0 ? today : saturday;

    return { from: toDateValue(from), to: toDateValue(sunday) };
}

// Date → 2026-10-17（本機時間，給 API 和 <input type="date"> 用）
export function toDateValue(date) {
    const pad = (n) => String(n).padStart(2, "0");
    return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}
