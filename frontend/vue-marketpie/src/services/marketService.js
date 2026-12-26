import { http } from "./http";
import { readStorage, writeStorage } from "./storage";

// 公開活動詳情 MarketPublicDetailDTO，不用登入；已結束的也能看（state 是 ended）
// 找不到、未上架、已下架都回 404（ApiError）
export const getPublicMarket = (id) => http(`/api/markets/${id}`);

// 公開市集列表：{ keyword, city, categoryGroup, dateFrom, dateTo, sort, page, pageSize } → MarketListDTO
// 只有上架中、審核通過、還沒結束的市集；空的條件不放進網址，避免後端收到空字串
export function getPublicMarkets(query = {}) {
  const params = Object.fromEntries(
    Object.entries(query).filter(([, v]) => v !== "" && v != null),
  );
  return http("/api/markets", { query: params });
}

export function loadMemberData() {
  return {
    applications: readStorage("applications", []),
    listings: readStorage("listings", []),
    tickets: readStorage("tickets", []),
  };
}

export function saveMemberData(key, value) {
  return writeStorage(key, value);
}
