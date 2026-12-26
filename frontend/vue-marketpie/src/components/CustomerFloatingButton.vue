<script setup>
import { ref,computed,watch } from "vue";
import { useRoute } from "vue-router";
import { useAuthStore } from "@/stores/auth";
// 引入你的去背圖片資產
import customerBtnImg from "@/assets/images/CustomerButtonNoBg.png";

const route = useRoute();
const authStore = useAuthStore();

// 使用者是否手動關閉按鈕
const isDismissed = ref(false);
// 點擊關閉按鈕的處理常式
const dismiss =()=>{
  isDismissed.value=true;
};
// 監聽路由跳轉：一旦使用者跳轉畫面（fullPath 改變），恢復顯示
watch(
  ()=>route.fullPath,
  ()=>{
    isDismissed.value=false;
  }
);

// 判斷是否為主辦方頁面
const isDashboard = computed(()=>{
  return route.matched.some(
    (r)=>r.meta?.requiresOrganizer || r.meta?.requiresVendor
  );
});

// 當前頁面不是客服頁面且已登入時才顯示
const isVisible = computed(
  () => !isDismissed.value&&route.name !== "customer-service" && !!authStore.profile,
);
</script>

<template>
  <!-- 外層固定定位容器：當 isVisible 為 true 時才渲染 -->
  <div v-if="isVisible" class="customer-floating-wrapper" 
  :class="{'is-dashboard':isDashboard}"
  role="region" aria-label="客服懸浮捷徑">
  <!-- 關閉按鈕：平級結構，隔離點擊事件，純 Tailwind Class 打造-->
   <button
          type="button"
          @click.stop.prevent="dismiss"
          class="absolute -top-1 -right-1 z-10 flex h-6 w-6 items-center justify-center rounded-full border border-[#e8e3d8] bg-white/95 text-[#848478] shadow-md transition-all duration-200 hover:scale-110 hover:bg-white hover:text-[#393c32] active:scale-95 focus:outline-none focus:ring-2 focus:ring-[#be5c35]"
          title="暫時關閉客服按鈕"
          aria-label="暫時關閉客服按鈕"
        >
        <i class="fa-solid fa-xmark text-xs" aria-hidden="true"></i>
   </button>
  <!-- 使用 RouterLink 保留標準超連結語意 -->
  <RouterLink 
    :to="{ name: 'customer-service' }" class="customer-floating-btn" 
    title="線上客服"
    aria-label="前往線上客服">
    <img :src="customerBtnImg" alt="線上客服" class="customer-btn-img" />
  </RouterLink>
  </div>
</template>

<style scoped>
/* 外層容器負責固定在視窗右下角與層級 */
    .customer-floating-wrapper {
      position: fixed;
      right: 24px;
      bottom: 24px;
      z-index: 999;
      width: 120px;
      height: 120px;
    }

    .customer-floating-wrapper.is-dashboard {
      right: 39px;
    }

    /* 內部客服按鈕保持原有樣式與彈性動畫 */
    .customer-floating-btn {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 100%;
      height: 100%;
      cursor: pointer;
      text-decoration: none;
      user-select: none;
      transition: transform 0.25s cubic-bezier(0.34, 1.56, 0.64, 1),
        filter 0.25s ease;
    }

.customer-btn-img {
  width: 100%;
  height: 100%;
  max-width: 100%;
  /* 確保絕對不超過外框 */
  max-height: 100%;
  /* 確保絕對不超過外框 */
  display: block;
  /* 消除圖片底部的微小空隙 */
  object-fit: contain;
  /* 替去背圖片加上立體陰影 */
  filter: drop-shadow(0 4px 10px rgba(0, 0, 0, 0.18));
  transition: inherit;
}

/* 滑鼠懸停 (Hover)：輕微放大 + 陰影加深 */
.customer-floating-btn:hover {
  transform: scale(1.08) translateY(-2px);
}

.customer-floating-btn:hover .customer-btn-img {
  filter: drop-shadow(0 8px 16px rgba(0, 0, 0, 0.26));
}

/* 滑鼠點擊瞬間 (Active)：下壓回饋 */
.customer-floating-btn:active {
  transform: scale(0.95);
}

/* 行動版窄螢幕適配（手機寬度下稍微縮小邊距） */
@media (max-width: 768px) {
  .customer-floating-wrapper {
    right: 16px;
    bottom: 16px;
    width: 100px;
    height: 100px;
  }
  .customer-floating-wrapper.is-dashboard {
        right: 16px;
      }
}
</style>