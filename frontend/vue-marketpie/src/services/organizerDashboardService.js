import { http } from "./http";

const BASE_URL = "/api/organizer/dashboard";

// 取得目前登入主辦方的總覽資料
export function getOrganizerDashboard() {
    return http(BASE_URL);
}