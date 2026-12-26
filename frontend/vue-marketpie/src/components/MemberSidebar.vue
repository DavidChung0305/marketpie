<script setup>
import { onMounted, onUnmounted, ref } from "vue";
import { getMemberProfile } from "@/services/accountService";
import { getImageUrl } from "@/services/http";
import AppBrand from "./AppBrand.vue";

const emit = defineEmits(["close"]);
const member = ref({
  name: "",
  logoUrl: "",
});
const menuItems = [
  {
    label: "個人資料",
    routeName: "member-profile",
  },
  {
    label: "我的收藏",
    routeName: "my-favorites",
  },
];

// 取得一般會員個資
async function loadMemberProfile() {
  try {
    const profile = await getMemberProfile();
    member.value = {
      name: profile.nickName?.trim() || profile.name.trim(),
      imageUrl: profile.profileImage ? getImageUrl(profile.profileImage) : "",
    };
  } catch (error) {
    console.error("資料載入失敗", error);
  }
};
onMounted(() => {
  loadMemberProfile();
  window.addEventListener(
    "member-profile-updated",
    loadMemberProfile
  );
});
onUnmounted(() => {
  window.removeEventListener(
    "member-profile-updated",
    loadMemberProfile
  );
});
</script>
<template>
  <aside
    class="flex h-screen w-60 shrink-0 flex-col border-r border-[#e2dacd] bg-[#faf8f2] p-6"
  >
    <AppBrand />
    <!-- 會員資料 -->
    <RouterLink :to="{ name: 'member-profile' }" class="member-profile">
      <img
        v-if="member.imageUrl"
        :src="member.imageUrl"
        alt="會員頭像"
        class="w-16 h-16 shrink-0 rounded-full object-cover"
      />
      <div
        v-else
        class="w-16 h-16 shrink-0 rounded-full bg-orange-100 flex items-center justify-center text-orange-600"
      >
        <span class="text-2xl">👤</span>
      </div>
      <div class="min-w-0 flex-1">
        <p class="member-name">
            {{ member.name || "一般會員" }}
        </p>
      </div>
      <span class="member-arrow"></span>
    </RouterLink>
    <!-- 側邊選單 -->
     <nav class="flex flex-col gap-2 mt-4">
  <RouterLink
    v-for="item in menuItems"
    :key="item.routeName"
    :to="{ name: item.routeName }"
    class="block w-full"
    @click="emit('close')"
  >
    {{ item.label }}
  </RouterLink>
</nav>
     <RouterLink to="/" class="mt-auto pt-6 hover:text-[var(--orange)]">
        ← 回到首頁
     </RouterLink>
  </aside>
</template>
<style scoped>
nav a {
    padding: 12px 14px;
    border-radius: 6px;
}
nav a:hover,
nav a.router-link-active {
    background: #f3e8d8;
    color: var(--orange);
    font-weight: 600;
}
.member-profile {
    display: flex;
    align-items: center;
    gap: 12px;
    margin-top: 24px;
    padding: 16px 0;
    border-top: 1px solid #e2dacd;
    border-bottom: 1px solid #e2dacd;
}
.member-name {
    font-size: 15px;
    font-weight: 600;
    overflow-wrap: anywhere;
}
.member-arrow {
    flex-shrink: 0;
    font-size: 26px;
    color: #8d8574;
}
.member-profile:hover .member-name,
.member-profile:hover .member-arrow {
    color: var(--orange);
}
</style>