<script setup>
import { onBeforeUnmount, onMounted, ref } from "vue";
import { useRouter } from "vue-router";
import { storeToRefs } from "pinia";
import { useMemberNotificationStore } from "@/stores/memberNotification";
import { useUiStore } from "@/stores/ui";
import { formatDateTime } from "@/utils/dateUtils";

// 一般會員與攤商的通知氣泡；外觀和主辦方的 NotificationPopover 一致
const emit = defineEmits(["close"]);

const router = useRouter();
const store = useMemberNotificationStore();
const { items, loaded, loadError, hasUnread } = storeToRefs(store);
const { notify } = useUiStore();
const popoverRef = ref(null);

// 通知類型（後端 NotificationType）
const TYPE_LABELS = { 1: "市集審核",2: "審核未通過",3: "審核通過",4: "活動提醒", 5: "新行程", 6: "公告", 7: "臨時不出攤",8: "新報名",};

function handleClickOutside(event) {
  if (popoverRef.value && !popoverRef.value.contains(event.target))
    emit("close");
}

onMounted(() => {
  store.fetchNotifications();
  // 延遲註冊，避免點鈴鐺的那一下立刻觸發關閉
  setTimeout(() => window.addEventListener("click", handleClickOutside), 0);
});
onBeforeUnmount(() => window.removeEventListener("click", handleClickOutside));

// 有市集就到活動頁（臨時不出攤、活動提醒），否則到品牌頁
async function open(item) {
  store.markAsRead(item).catch(() => {});
  emit("close");
  // 1. 攤商端：報名通過/未通過跳轉到「我的申請」詳情頁
      if ((item.type === 2 || item.type === 3) && item.applicationId) {
        router.push(`/vendor/myapply/${item.applicationId}`);
      }
      // 2. 主辦端：攤商新報名直達「報名審核頁」
      else if (item.type === 8) {
        if (item.applicationId) {
          router.push(`/organizer/applications/${item.applicationId}`);
        } else {
          router.push({ name: "organizer-applications" });
        }
      }
      // 3. 主辦端：市集審核結果前往「市集詳情頁」
      else if (item.type === 1 && item.marketId) {
        router.push(`/organizer/market/${item.marketId}`);
      }
      // 4. 其他市集相關通知前往公開市集頁
      else if (item.marketId) {
        router.push(`/market/${item.marketId}`);
      }
      // 5. 品牌相關通知前往品牌介紹頁
      else if (item.vendorId) {
        router.push({ name: "brand-detail", params: { stallId: item.vendorId } });
}
}

async function readAll() {
  try {
    await store.markAllAsRead();
  } catch {
    notify("操作失敗，請稍後再試");
  }
}

// 2026-10-15T11:19:40 → 10/15 11:19
const shortTime = (value) => formatDateTime(value).slice(5, 16);
</script>

<template>
  <div
    ref="popoverRef"
    class="absolute right-0 top-[calc(100%+12px)] w-80 max-w-[calc(100vw-32px)] bg-white border border-[#e8e2d5] rounded-xl shadow-xl z-50 overflow-hidden text-[#43403b] animate-fadeIn"
  >
    <div
      class="flex items-center justify-between px-4 py-3 border-b border-[#f0ece1] bg-[#faf8f5]"
    >
      <div class="flex items-center gap-2">
        <span class="font-medium text-sm text-[#2c2b28]">通知</span>
        <span v-if="hasUnread" class="w-2 h-2 rounded-full bg-[#c86132]"></span>
      </div>
      <button
        v-if="hasUnread"
        type="button"
        class="text-xs text-[#8d8574] hover:text-[#c86132] transition"
        @click="readAll"
      >
        全部已讀
      </button>
    </div>

    <div class="max-h-80 overflow-auto divide-y divide-[#f5f1e8]">
      <button
        v-for="item in items"
        :key="item.notificationId"
        type="button"
        class="w-full text-left px-4 py-3 transition hover:bg-[#fbf7f0] flex items-start gap-3"
        :class="{ 'bg-[#fffaf3]': !item.isRead }"
        @click="open(item)"
      >
        <span
          class="mt-1.5 w-1.5 h-1.5 rounded-full shrink-0"
          :class="!item.isRead ? 'bg-[#c86132]' : 'bg-transparent'"
        ></span>
        <img
          v-if="item.logo"
          :src="item.logo"
          :alt="item.brand"
          class="w-8 h-8 rounded-full object-cover shrink-0"
          @error="item.logo = null"
        />
        <span
          v-else
          class="w-8 h-8 rounded-full shrink-0 bg-[#ded3bd] text-[#5d5442] text-[13px] grid place-items-center"
          >{{ (item.brand || "市")[0] }}</span
        >
        <span class="flex-1 min-w-0">
          <span class="block text-sm font-medium text-[#2d2a26] truncate">{{
            item.title
          }}</span>
          <span class="block text-xs text-[#6e685f] mt-0.5 line-clamp-2">{{
            item.content
          }}</span>
          <span
            class="flex items-center justify-between mt-1 text-[11px] text-[#9b9485]"
          >
            <span>{{ shortTime(item.sendTime) }}</span>
            <span
               v-if="TYPE_LABELS[item.type]"
               class="px-1.5 py-0.5 rounded text-[10px]"
               :class="{
                 'bg-[#f8e7e3] text-[#a94f3d]': item.type === 2 || item.type === 7,
                 'bg-[#eef5ea] text-[#4d733b]': item.type === 3,
                 'bg-[#e8f1f5] text-[#2f6f8f]': item.type === 1,
                 'bg-[#fdf3e7] text-[#c86132] font-semibold': item.type === 8,
                'bg-[#f4efe6] text-[#7d7565]': ![1, 2, 3, 7, 8].includes(item.type),
               }"
              >{{ TYPE_LABELS[item.type] }}</span>
          </span>
        </span>
      </button>

      <div
        v-if="!items.length"
        class="py-8 px-4 text-center text-xs text-[#9b9485] leading-[1.9]"
      >
        <template v-if="!loaded">通知載入中…</template>
        <template v-else-if="loadError">通知載入失敗，請稍後再試</template>
        <template v-else
          >目前沒有通知。<br />收藏市集或追蹤品牌，活動提醒與出攤消息就會通知你。</template
        >
      </div>
    </div>

    <div class="p-2 border-t border-[#f0ece1] bg-[#faf8f5] text-center">
      <RouterLink
        to="/brands"
        class="block w-full py-1.5 text-xs text-[#c86132] font-medium hover:underline"
        @click="emit('close')"
      >
        逛逛特色品牌 →
      </RouterLink>
    </div>
  </div>
</template>

<style scoped>
@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(-6px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}
.animate-fadeIn {
  animation: fadeIn 0.15s ease-out;
}
</style>
