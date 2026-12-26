<script setup>
import { ref } from "vue";
import OrganizerSidebar from "@/components/OrganizerSidebar.vue";
import AppBrand from "@/components/AppBrand.vue";
//import CustomerFloatingButton from "@/components/CustomerFloatingButton.vue";

const isSidebarOpen = ref(false);
</script>

<template>
  <div class="flex h-screen overflow-hidden">
    <!-- 左側固定區域 -->
    <!-- 桌機版 -->
    <div class="hidden md:block">
      <OrganizerSidebar />
    </div>
    <!-- TODO：串 API 時處理 Sidebar 未讀狀態與桌機／手機同步。 -->
    <!-- 手機版 Sidebar -->
    <div v-if="isSidebarOpen" class="fixed inset-0 z-50 md:hidden">
      <!-- 黑色半透明背景 -->
      <div
        class="absolute inset-0 bg-black/30"
        @click="isSidebarOpen = false"
      ></div>

      <!-- Sidebar -->
      <div class="relative z-10 w-60">
        <OrganizerSidebar @close="isSidebarOpen = false" />
      </div>
    </div>

    <!-- 右側內容自己捲動 -->
    <main class="min-w-0 flex-1 overflow-y-auto">
      <!-- 手機版上方列 -->
      <div
        class="flex items-center gap-4 border-b border-[#e2dacd] px-6 py-4 md:hidden"
      >
        <button
          type="button"
          class="text-2xl"
          aria-label="開啟選單"
          @click="isSidebarOpen = true"
        >
          ☰
        </button>

        <AppBrand />
      </div>

      <!-- <div class="flex items-center p-4 md:hidden">
        <button type="button" class="text-2xl" @click="isSidebarOpen = true">
          ☰
        </button>
      </div> -->

      <RouterView />
    </main>
  </div>
  <!-- <CustomerFloatingButton /> -->
</template>
