import { http } from "./http";

const BASE_URL = "/api/listing/plans";

// 公開取得可購買的刊登方案
export function getListingPlans() {
    return http(BASE_URL);
}