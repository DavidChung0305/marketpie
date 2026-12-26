
import { http } from "./http";

const BASE_URL = "/api/organizer/applications";

// 取得主辦方所有市集的攤商報名
// 可選擇指定 marketId 篩選單一市集
export function getOrganizerApplications(marketId = null) {
    const query = marketId == null
        ? ""
        : `?marketId=${encodeURIComponent(marketId)}`;

    return http(`${BASE_URL}${query}`);
}

// 取得單筆攤商報名詳情
export function getOrganizerApplicationById(applicationId) {
    return http(`${BASE_URL}/${applicationId}`);
}

// 將攤商報名標記為已讀
export function markOrganizerApplicationAsRead(applicationId) {
    return http(`${BASE_URL}/${applicationId}/read`, {
        method: "PATCH",
    });
}

// 審核攤商報名
// reviewStatus：1 = 通過、2 = 不通過
export function reviewOrganizerApplication(applicationId, data) {
    return http(`${BASE_URL}/${applicationId}/review`, {
        method: "PUT",
        body: data,
    });
}


// 取得單筆攤商報名的應附文件
export function getOrganizerApplicationDocuments(applicationId) {
    return http(`${BASE_URL}/${applicationId}/documents`);
}