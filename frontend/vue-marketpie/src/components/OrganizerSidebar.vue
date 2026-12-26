<script setup>
import { onMounted, onUnmounted, ref } from "vue";
import { getOrganizerProfile } from "@/services/accountService";
import { getImageUrl } from "@/services/http";
import AppBrand from "@/components/AppBrand.vue";

const emit = defineEmits(["close"]);

const organizer = ref({
  name: "",
  logoUrl: "",
});

//Sidebar選單資料
const menuItems = ref([
  {
    label: "總覽",
    routeName: "organizer-dashboard",
  },
  {
    label: "我的市集",
    routeName: "organizer-markets",
  },
  {
    label: "報名管理",
    routeName: "organizer-applications",
  },
  {
    label: "刊登管理",
    routeName: "organizer-plans",
  },
  // {//先砍掉此功能
  //   label: "曝光管理",
  //   routeName: "organizer-promotions",
  //   hasNew: true,
  // },
]);

// 取得主辦方個資
async function loadOrganizerProfile() {
  try {
    const profile = await getOrganizerProfile();
    organizer.value = {
      name: profile.organizerName,
      logoUrl: profile.logoImage ? getImageUrl(profile.logoImage) : "",
    };
  } catch (error) {
    console.error("資料載入失敗：", error);
  }
}

onMounted(() => {
  loadOrganizerProfile();
  window.addEventListener(
    "organizer-profile-updated",
    loadOrganizerProfile
  );
});

onUnmounted(() => {
  window.removeEventListener(
    "organizer-profile-updated",
    loadOrganizerProfile
  )
})
</script>
<template>
  <aside class="flex h-screen w-60 shrink-0 flex-col border-r border-[#e2dacd] bg-[#faf8f2] p-6">
    <AppBrand />
    <RouterLink :to="{ name: 'organizer-profile' }" class="organizer-profile">
      <img v-if="organizer.logoUrl" :src="organizer.logoUrl" :alt="organizer.name"
        class="w-16 h-16 shrink-0 rounded-full object-cover" />

      <div v-else
        class="w-16 h-16 shrink-0 rounded-full bg-orange-100 flex items-center justify-center text-orange-600">
        <span class="text-2xl">🏪</span>
      </div>

      <div class="min-w-0 flex-1">
        <p class="organizer-name">
          {{ organizer.name || "主辦方" }}
        </p>
      </div>

      <span class="organizer-arrow">›</span>
    </RouterLink>

    <nav class="flex flex-col gap-2 mt-4">
      <RouterLink v-for="item in menuItems" :key="item.routeName" :to="{ name: item.routeName }"
        class="flex items-center justify-between" @click="
          item.hasNew = false;
        emit('close');
        ">
        <span>{{ item.label }}</span>

        <!-- <span v-if="item.hasNew"
          class="w-[18px] h-[18px] inline-flex items-center justify-center rounded-full bg-[#c86132] text-white text-[11px] font-bold">!</span> -->
      </RouterLink>
    </nav>

    <RouterLink to="/" class="mt-auto pt-6 hover:text-[var(--orange)]">
      ← 返回市集派公開頁面
    </RouterLink>
  </aside>
</template>

<style scoped>
/* nav的CSS */
nav a {
  padding: 12px 14px;
  border-radius: 6px;
}

nav a:hover {
  background: #f3e8d8;
}

nav a.router-link-active {
  background: #f3e8d8;
  color: var(--orange);
  font-weight: 600;
}

/* 主辦資料區 */
.organizer-profile {
  display: flex;
  align-items: center;
  gap: 12px;

  margin-top: 24px;
  padding: 16px 0;

  border-top: 1px solid #e2dacd;
  border-bottom: 1px solid #e2dacd;
}

.organizer-name {
  margin: 0;
  font-size: 15px;
  font-weight: 600;
  line-height: 1.5;
  overflow-wrap: anywhere;
}

.organizer-arrow {
  flex-shrink: 0;
  font-size: 26px;
  color: #8d8574;
}

.organizer-profile:hover .organizer-name,
.organizer-profile:hover .organizer-arrow {
  color: var(--orange);
}

.organizer-edit {
  font-size: 10px;
  color: #8d8574;
}

.organizer-profile:hover .organizer-edit {
  color: var(--orange);
}
</style>
