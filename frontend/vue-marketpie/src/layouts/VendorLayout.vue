<script setup>
import { ref } from "vue";
import VendorSidebar from "@/components/VendorSidebar.vue";
import AppBrand from "@/components/AppBrand.vue";
import AppToast from "@/components/AppToast.vue";

const isSidebarOpen = ref(false);
</script>

<!-- 攤商後台：和 OrganizerLayout 相同的左側選單版型 -->
<template>
  <div class="flex min-h-screen">
    <!-- 左側固定區域 -->
    <!-- 桌機版：整頁用視窗捲動（避免雙層 scroll），選單用 sticky 固定在視窗 -->
    <div class="sticky top-0 hidden h-screen self-start md:block">
      <VendorSidebar />
    </div>
    <!-- 手機版 Sidebar -->
    <div v-if="isSidebarOpen" class="fixed inset-0 z-50 md:hidden">
      <!-- 黑色半透明背景 -->
      <div class="absolute inset-0 bg-black/30" @click="isSidebarOpen = false"></div>

      <!-- Sidebar -->
      <div class="relative z-10 w-60">
        <VendorSidebar @close="isSidebarOpen = false" />
      </div>
    </div>

    <!-- 右側內容跟著視窗捲動 -->
    <main class="min-w-0 flex-1">
      <!-- 手機版上方列 -->
      <div class="flex items-center gap-4 border-b border-[#e2dacd] px-6 py-4 md:hidden">
        <button type="button" class="text-2xl" aria-label="開啟選單" @click="isSidebarOpen = true">
          ☰
        </button>

        <AppBrand />
      </div>

      <RouterView />
    </main>
  </div>
  <AppToast />
</template>
