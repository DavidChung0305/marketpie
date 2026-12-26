import { http } from "./http";

const BASE_URL = "/api/organizer/listing";

// 取得目前登入主辦方的刊登額度摘要
export function getOrganizerListingSummary() {
    return http(`${BASE_URL}/summary`);
}