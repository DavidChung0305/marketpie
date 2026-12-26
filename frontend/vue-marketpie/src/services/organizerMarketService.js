import { http } from "./http";

const BASE_URL = "/api/organizer/markets";

// 取得主辦方的所有市集
export function getOrganizerMarkets() {
    return http(BASE_URL);
}

// 取得單筆市集詳情
export function getOrganizerMarketById(marketId) {
    return http(`${BASE_URL}/${marketId}`);
}

// 建立草稿
export function createMarketDraft(data) {
    return http(`${BASE_URL}/drafts`, {
        method: "POST",
        body: data,
    });
}

// 修改草稿
export function updateMarketDraft(marketId, data) {
    return http(`${BASE_URL}/${marketId}/draft`, {
        method: "PUT",
        body: data,
    });
}

// 刪除市集草稿
export function deleteMarketDraft(marketId) {
    return http(`${BASE_URL}/${marketId}/draft`, {
        method: "DELETE",
    });
}

// 送出審核
export function submitMarket(marketId) {
    return http(`${BASE_URL}/${marketId}/submit`, {
        method: "POST",
    });
}

// 下架市集
export function unpublishMarket(marketId) {
    return http(`${BASE_URL}/${marketId}/unpublish`, {
        method: "PUT",
    });
}

// 重新上架市集
export function republishMarket(marketId) {
    return http(`${BASE_URL}/${marketId}/republish`, {
        method: "PUT",
    });
}


// 更新市集攤位編號
export function updateMarketBooths(marketId, boothNumbers) {
    return http(`${BASE_URL}/${marketId}/booths`, {
        method: "PUT",
        body: {
            boothNumbers,
        },
    });
}

// 更新市集攤位配置圖
export function updateMarketBoothLayout(marketId, boothLayoutUrl) {
    return http(`${BASE_URL}/${marketId}/booth-layout`, {
        method: "PUT",
        body: {
            boothLayoutUrl,
        },
    });
}