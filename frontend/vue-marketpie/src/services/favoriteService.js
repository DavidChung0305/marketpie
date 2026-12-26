import { http } from "./http";

// 收藏市集：一般會員與攤商各自收藏，後端從 Cookie 認人（主辦方、未登入回 403／401）
// 已收藏的市集 ID：number[]，給愛心判斷用
export const getFavoriteIds = () => http("/api/favorites/markets/ids");

// 收藏頁：FavoriteMarketDTO[]（MarketListItemDTO 加上 state、favoritedTime）
//   state：upcoming 即將開始、ongoing 進行中、ended 已結束、unavailable 已下架
export const getFavoriteMarkets = () => http("/api/favorites/markets");

// 重複收藏也成功；市集不存在、未上架或已結束回 404
// 4 天內就要開始的市集，後端會在收藏當下補發「收藏的市集即將開始」通知
export const addFavorite = (marketId) =>
  http(`/api/favorites/markets/${marketId}`, { method: "PUT" });
export const removeFavorite = (marketId) =>
  http(`/api/favorites/markets/${marketId}`, { method: "DELETE" });
