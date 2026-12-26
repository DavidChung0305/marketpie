import { computed, ref } from "vue";
import { defineStore } from "pinia";
import * as notificationService from "@/services/notificationService";

// 一般會員與攤商的通知（Header 小鈴鐺）：品牌新行程、公告、臨時不出攤、收藏市集的活動提醒
// 主辦方的報名通知在 notification store（假資料），兩邊分開
const PAGE_SIZE = 10;

export const useMemberNotificationStore = defineStore("memberNotification", () => {
  const items = ref([]);
  const unreadCount = ref(0);
  const loaded = ref(false);
  const loadError = ref(false);
  const hasUnread = computed(() => unreadCount.value > 0);

  // 登入時與每次打開鈴鐺時重抓，攤商可能剛發了新通知
  async function fetchNotifications() {
    loadError.value = false;
    try {
      const data = await notificationService.getNotifications({
        pageSize: PAGE_SIZE,
      });
      items.value = data.items;
      unreadCount.value = data.unreadCount;
    } catch (err) {
      if (err.status !== 401) loadError.value = true;
    } finally {
      loaded.value = true;
    }
  }

  // 後端成功後才改成已讀
  async function markAsRead(item) {
    if (item.isRead) return;
    await notificationService.markAsRead(item.notificationId);
    item.isRead = true;
    unreadCount.value = Math.max(0, unreadCount.value - 1);
  }

  async function markAllAsRead() {
    await notificationService.markAllAsRead();
    items.value.forEach((item) => (item.isRead = true));
    unreadCount.value = 0;
  }

  function $reset() {
    items.value = [];
    unreadCount.value = 0;
    loaded.value = false;
    loadError.value = false;
  }

  return {
    items,
    unreadCount,
    loaded,
    loadError,
    hasUnread,
    fetchNotifications,
    markAsRead,
    markAllAsRead,
    $reset,
  };
});
