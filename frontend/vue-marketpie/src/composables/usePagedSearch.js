import { computed, ref } from "vue";

// 換條件重新查詢超過這個時間才調淡舊結果；本機 API 很快，太早調淡反而會閃一下
const REFRESH_DELAY = 200;

// 有篩選條件、可「載入更多」的列表（特色品牌、探索市集共用）
// fetchPage(page) 回傳 { items, totalCount }
// - 第一次載入還沒有資料：loaded 為 false，頁面顯示骨架
// - 之後換條件：保留舊結果，查詢超過 REFRESH_DELAY 才把 refreshing 設為 true
export function usePagedSearch(fetchPage) {
  const items = ref([]);
  const totalCount = ref(0);
  const page = ref(1);
  const loaded = ref(false);
  const refreshing = ref(false);
  const loadingMore = ref(false);
  // 載入失敗；錯誤訊息由頁面決定
  const loadError = ref(false);
  // 條件改得很快時，只採用最後一次的結果
  let requestId = 0;
  let refreshTimer;

  async function load({ more = false } = {}) {
    const id = ++requestId;
    const nextPage = more ? page.value + 1 : 1;
    loadError.value = false;
    clearTimeout(refreshTimer);
    if (more) loadingMore.value = true;
    else if (loaded.value)
      refreshTimer = setTimeout(() => (refreshing.value = true), REFRESH_DELAY);
    try {
      const data = await fetchPage(nextPage);
      if (id !== requestId) return;
      items.value = more ? [...items.value, ...data.items] : data.items;
      totalCount.value = data.totalCount;
      page.value = nextPage;
      loaded.value = true;
    } catch {
      if (id !== requestId) return;
      loadError.value = true;
    } finally {
      if (id === requestId) {
        clearTimeout(refreshTimer);
        refreshing.value = loadingMore.value = false;
      }
    }
  }

  const hasMore = computed(() => items.value.length < totalCount.value);

  return {
    items,
    totalCount,
    loaded,
    refreshing,
    loadingMore,
    loadError,
    hasMore,
    load,
    loadMore: () => load({ more: true }),
  };
}
