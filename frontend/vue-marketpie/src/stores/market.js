import { computed, ref, watch } from "vue";
import { defineStore } from "pinia";
import { loadMemberData, saveMemberData } from "@/services/marketService";
import * as favoriteService from "@/services/favoriteService";
import router from "@/router";
import { useUiStore } from "./ui";
import { useAuthStore } from "./auth";
import { useMemberNotificationStore } from "./memberNotification";

// 沒登入時按愛心：先記住市集 ID，登入回到原頁後自動收藏
const PENDING_FAVORITE_KEY = "marketpie-pending-favorite";

export const useMarketStore = defineStore("market", () => {
  const initial = loadMemberData();
  // 已收藏的市集 ID：一般會員與攤商登入後向後端讀取，其他身分是空陣列
  const favorites = ref([]);
  // 舊資料只有 status 文字，轉成審核／繳費兩個欄位
  const applications = ref(
    initial.applications.map(({ status, ...item }) =>
      item.reviewStatus
        ? item
        : { ...item, reviewStatus: "pending", paymentStatus: null },
    ),
  );
  const listings = ref(initial.listings);
  const tickets = ref(initial.tickets);
  // 探索市集的搜尋條件；首頁也會設定這些條件再導到探索頁
  const keyword = ref("");
  const city = ref("");
  const categoryGroup = ref("");
  const date = ref("");
  const sort = ref("date");
  const { notify } = useUiStore();

  for (const [key, value] of Object.entries({
    applications,
    listings,
    tickets,
  })) {
    watch(
      value,
      (data) => {
        if (!saveMemberData(key, data))
          notify("瀏覽器無法儲存資料，此次操作只會保留到重新整理前。");
      },
      { deep: true },
    );
  }

  const authStore = useAuthStore();
  // 收藏限一般會員與攤商（主辦方看不到愛心）
  const canFavorite = computed(() => authStore.isMember || authStore.isVendor);

  // 換人登入或登出時重抓收藏；登入前按過愛心的，這時補收藏
  watch(() => authStore.profile?.accountId, loadFavorites, { immediate: true });

  async function loadFavorites() {
    favorites.value = [];
    if (!authStore.profile) return;

    const pending = takePendingFavorite();
    if (!canFavorite.value) {
      if (pending != null) notify("主辦方帳號無法收藏市集。");
      return;
    }
    try {
      favorites.value = await favoriteService.getFavoriteIds();
    } catch (err) {
      if (err.status !== 401) console.error("收藏讀取失敗", err);
    }
    if (pending != null && !favorites.value.includes(pending)) await save(pending);
  }

  function takePendingFavorite() {
    try {
      const id = Number(sessionStorage.getItem(PENDING_FAVORITE_KEY));
      sessionStorage.removeItem(PENDING_FAVORITE_KEY);
      return id > 0 ? id : null;
    } catch {
      return null;
    }
  }

  // 收藏／取消收藏；後端成功後才改愛心，同一場處理中再按不會重複送出
  const saving = new Set();
  async function save(id) {
    if (!authStore.profile) {
      try {
        sessionStorage.setItem(PENDING_FAVORITE_KEY, String(id));
      } catch {
        // 瀏覽器不能存就只導去登入，登入後要再按一次
      }
      notify("請先登入，登入後會幫你收藏這場市集。");
      router.push({
        name: "login",
        query: { redirect: router.currentRoute.value.fullPath },
      });
      return;
    }
    if (!canFavorite.value) {
      notify("主辦方帳號無法收藏市集。");
      return;
    }
    if (saving.has(id)) return;

    saving.add(id);
    try {
      if (favorites.value.includes(id)) {
        await favoriteService.removeFavorite(id);
        favorites.value = favorites.value.filter((x) => x !== id);
        notify("已取消收藏");
      } else {
        await favoriteService.addFavorite(id);
        favorites.value = [...favorites.value, id];
        notify("已收藏，開始前 4 天會在小鈴鐺提醒你。");
        // 4 天內開始的市集，後端收藏當下就發提醒
        useMemberNotificationStore().fetchNotifications();
      }
    } catch (err) {
      notify(
        err.status === 404
          ? "這場市集已結束或下架，無法收藏。"
          : "收藏失敗，請稍後再試。",
      );
    } finally {
      saving.delete(id);
    }
  }

  function reset() {
    keyword.value = "";
    city.value = "";
    date.value = "";
    categoryGroup.value = "";
  }

  const profile = computed(() => authStore.profile);
  const isVendor = computed(() => authStore.isVendor);
  const isLoggedIn = computed(() => !!authStore.profile);

  function login({ name, email, role }) {
    authStore.profile = { name: name.trim(), email: email.trim(), role };
  }

  function logout() {
    return authStore.logout();
  }

  async function loadCurrentUser() {
    return authStore.fetchMe();
  }

  function apply(market, form) {
    if (!market) {
      notify("請先選擇要報名的市集。");
      return false;
    }
    if (applications.value.some((item) => item.marketId === market.id)) {
      notify("你已經報名過這個市集囉。");
      return false;
    }
    applications.value.push({
      ...form,
      marketId: market.id,
      marketName: market.name,
      id: Date.now(),
      reviewStatus: "pending",
      paymentStatus: null,
    });
    return true;
  }

  function createListing(form, plan) {
    if (form.end < form.start) {
      notify("結束日期不可早於開始日期。");
      return false;
    }
    listings.value.push({ ...form, id: Date.now(), plan, status: "待審核" });
    return true;
  }

  function createTicket(form) {
    tickets.value.push({ ...form, id: Date.now(), status: "待回覆" });
  }

  return {
    favorites,
    applications,
    listings,
    tickets,
    keyword,
    city,
    categoryGroup,
    date,
    sort,
    canFavorite,
    save,
    reset,
    apply,
    createListing,
    createTicket,
    isLoggedIn,
    profile,
    isVendor,
    loadCurrentUser,
    logout,
  };
});
