<script setup>
import { ref, onMounted, onBeforeUnmount } from "vue";
import { useRouter } from "vue-router";
import { useNotificationStore } from "@/stores/notification";

const emit = defineEmits(["close"]);

const router = useRouter();
const notificationStore = useNotificationStore();
const reviewStatusLabels = {
  0: "待審核",
  1: "已通過",
  2: "未通過",
};
const popoverRef = ref(null);

function handleClickOutside(event) {
  if (popoverRef.value && !popoverRef.value.contains(event.target)) {
    emit("close");
  }
}

onMounted(() => {
  //延遲註冊避免典籍鈴鐺當下立刻觸發
  setTimeout(() => {
    window.addEventListener("click", handleClickOutside);
  }, 0);
});

onBeforeUnmount(() => {
  window.removeEventListener("click", handleClickOutside);
});

//點擊跳轉至單筆詳細頁
function handleItemClick(item) {
  notificationStore.markAsRead(item.id);
  emit("close");
  router.push({
    name: "organizer-application-detail",
    params: { id: item.id },
  });
}

//點擊跳轉至所有報名
function handleViewAll() {
  emit("close");
  router.push({ name: "organizer-applications" });
}
</script>

<template>
  <div
    ref="popoverRef"
    class="absolute right-0 top-[calc(100%+12px)] w-80 bg-white border border-[#e8e2d5] rounded-xl shadow-xl z-50 overflow-hidden text-[#43403b] animate-fadeIn mobile:right-4 mobile:w-[calc(100vw-32px)] mobile:max-w-80"
  >
    <!--頂部標題-->
    <div
      class="flex items-center justify-between px-4 py-3 border-b border-[#f0ece1] bg-[#faf8f5]"
    >
      <div class="flex items-center gap-2">
        <span class="font-medium text-sm text-[#2c2b28]">報名通知</span>
        <span
          v-if="notificationStore.hasUnread"
          class="w-2 h-2 rounded-full bg-[#c86132]"
        ></span>
      </div>
      <button
        v-if="notificationStore.hasUnread"
        @click="notificationStore.marketAllAsRead"
        class="text-xs text-[#8d8574] hover:text-[#c86132] transition"
      >
        全部已讀
      </button>
    </div>
    <!--通知清單-->
    <div class="max-h-72 overflow-auto divide-y divide-[#f5f1e8]">
      <div
        v-for="item in notificationStore.recentNotifications"
        :key="item.id"
        @click="handleItemClick(item)"
        class="px-4 py-3 cursor-pointer transition hover:bg-[#fbf7f0] flex items-start gap-3"
        :class="{ 'bg-[#fffaf3]': !item.isRead }"
      >
        <!-- 未讀指示小圓點 -->
        <span
          class="mt-1.5 w-1.5 h-1.5 rounded-full shrink-0"
          :class="!item.isRead ? 'bg-[#c86132]' : 'bg-transparent'"
        ></span>

        <div class="flex-1 min-w-0">
          <p class="text-xs text-[#6e685f] truncate">
            {{ item.marketName }}
          </p>
          <p class="text-sm font-medium text-[#2d2a26] truncate">
            <span class="text-[#c86132] font-semibold">{{
              item.vendorName
            }}</span>
            提出了報名
          </p>
          <div
            class="flex items-center justify-between mt-1 text-[11px] text-[#9b9485]"
          >
            <span>{{ item.appliedAt }}</span>
            <span
              class="px-1.5 py-0.5 rounded text-[10px]"
              :class="
                item.reviewStatus === 1
                  ? 'bg-[#eef5ea] text-[#4d733b]'
                  : 'bg-[#f4efe6] text-[#7d7565]'
              "
            >
              {{ reviewStatusLabels[item.reviewStatus] }}
            </span>
          </div>
        </div>
      </div>
      <!-- 空狀態 -->
      <div
        v-if="notificationStore.recentNotifications.length === 0"
        class="py-8 text-center text-xs text-[#9b9485]"
      >
        目前沒有任何報名通知
      </div>
    </div>

    <!-- 底部前往清單 -->
    <div class="p-2 border-t border-[#f0ece1] bg-[#faf8f5] text-center">
      <button
        @click="handleViewAll"
        class="w-full py-1.5 text-xs text-[#c86132] font-medium hover:underline cursor-pointer"
      >
        查看全部報名管理 →
      </button>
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
