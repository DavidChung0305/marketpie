import { http } from "./http";

const BASE_URL = "/api/organizer/markets";

// 取得指定市集的攤位安排資料
export function getOrganizerBoothAssignments(marketId) {
    return http(`${BASE_URL}/${marketId}/booth-assignments`);
}

// 開始安排攤位
export function startOrganizerBoothAssignment(marketId) {
    return http(`${BASE_URL}/${marketId}/booth-assignments/start`, {
        method: "POST",
    });
}

// 儲存攤位安排
export function saveOrganizerBoothAssignments(marketId, assignments) {
    return http(`${BASE_URL}/${marketId}/booth-assignments`, {
        method: "PUT",
        body: {
            assignments,
        },
    });
}

// 正式公布攤位安排
export function publishOrganizerBoothAssignments(marketId) {
    return http(`${BASE_URL}/${marketId}/booth-assignments/publish`, {
        method: "POST",
    });
}