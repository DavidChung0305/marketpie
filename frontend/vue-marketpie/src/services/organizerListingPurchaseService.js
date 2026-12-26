import { http } from "./http";

// 取得目前登入主辦方的刊登方案購買紀錄
export function getOrganizerListingPurchases() {
    return http("/api/organizer/listing-purchases");
}