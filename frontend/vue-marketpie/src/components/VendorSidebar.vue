<script setup>
import { computed, onMounted } from "vue";
import { useRoute, useRouter } from "vue-router";
import { storeToRefs } from "pinia";
import AppBrand from "@/components/AppBrand.vue";
import Icon from "@/components/AppIcon.vue";
import { useVendorStore } from "@/stores/vendor";
import { useAuthStore } from "@/stores/auth";
import { useUiStore } from "@/stores/ui";

const emit = defineEmits(["close"]);

const route = useRoute();
const router = useRouter();
const vendor = useVendorStore();
const { stall } = storeToRefs(vendor);
const auth = useAuthStore();
const { notify } = useUiStore();

// 攤位資料用來顯示頭像和品牌名稱；載入失敗時退回登入者名稱，不影響選單
onMounted(() => vendor.fetchStall().catch(() => {}));
const brand = computed(
  () => stall.value?.brand || auth.profile?.name || "我的攤位",
);

// Sidebar 選單；報名詳情頁、報名頁也算在「我的申請」
const menuItems = [
  { label: "總覽", routeName: "vendor-dashboard" },
  { label: "我的攤位", routeName: "profile" },
  { label: "我的文件", routeName: "vendor-documents" },
  { label: "行事曆與公告", routeName: "vendor-calendar" },
  { label: "收藏的市集", routeName: "vendor-favorites" },
  {
    label: "我的申請",
    routeName: "myapply",
    match: ["myapply", "myapply-detail", "vendor-apply"],
  },
];
const isActive = (item) =>
  (item.match || [item.routeName]).includes(route.name);

async function logout() {
  try {
    await auth.logout();
    notify("已登出");
  } catch {
    notify("登出時發生錯誤，請重新整理頁面");
  }
  router.push("/");
}
</script>
<template>
  <aside
    class="flex h-screen w-60 shrink-0 flex-col border-r border-[#e2dacd] bg-[#faf8f2] p-6"
  >
    <AppBrand />
    <RouterLink
      :to="{ name: 'profile' }"
      class="vendor-profile"
      @click="emit('close')"
    >
      <img
        v-if="stall?.logo"
        :src="stall.logo"
        :alt="brand"
        class="w-11 h-11 rounded-full object-cover"
      />
      <span
        v-else
        class="w-11 h-11 rounded-full bg-[#f3e8d8] text-[var(--orange)] inline-flex items-center justify-center shrink-0"
      >
        <Icon name="bag" :size="20" />
      </span>

      <div class="min-w-0">
        <p class="vendor-name">
          {{ brand }}
        </p>

        <span class="vendor-edit"> 編輯攤位資料 → </span>
      </div>
    </RouterLink>

    <nav class="flex flex-col gap-2 mt-4">
      <RouterLink
        v-for="item in menuItems"
        :key="item.routeName"
        :to="{ name: item.routeName }"
        :class="{ active: isActive(item) }"
        @click="emit('close')"
      >
        {{ item.label }}
      </RouterLink>
    </nav>

    <div class="mt-auto pt-6 flex flex-col gap-3">
      <RouterLink to="/" class="hover:text-[var(--orange)]">
        ← 返回市集派公開頁面
      </RouterLink>
      <button
        type="button"
        class="text-left text-[#8d8574] hover:text-[var(--orange)]"
        @click="logout"
      >
        登出
      </button>
    </div>
  </aside>
</template>

<style scoped>
/* nav的CSS，和 OrganizerSidebar 一致 */
nav a {
  padding: 12px 14px;
  border-radius: 6px;
}

nav a:hover {
  background: #f3e8d8;
}

nav a.active {
  background: #f3e8d8;
  color: var(--orange);
  font-weight: 600;
}

/* 攤位資料區 */
.vendor-profile {
  display: flex;
  align-items: center;
  gap: 12px;

  margin-top: 24px;
  padding: 14px 0;

  border-top: 1px solid #e2dacd;
  border-bottom: 1px solid #e2dacd;
}

.vendor-name {
  margin: 0;
  font-size: 13px;
  font-weight: 600;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.vendor-edit {
  font-size: 10px;
  color: #8d8574;
}

.vendor-profile:hover .vendor-edit {
  color: var(--orange);
}
</style>
