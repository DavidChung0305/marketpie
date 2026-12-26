<script setup>
import PageBanner from "@/components/PageBanner.vue";
import Icon from "@/components/AppIcon.vue";
import { storeToRefs } from "pinia";
import { useRouter } from "vue-router";
import { useMarketStore } from "@/stores/market";
import { useAuthStore } from "@/stores/auth";
import { useUiStore } from "@/stores/ui";
import { stageLabel } from "@/data/applyStatus";
const router = useRouter();
const store = useMarketStore();
const { favorites, applications, listings, tickets } = storeToRefs(store);
const auth = useAuthStore();
const { profile } = storeToRefs(auth);
const { notify } = useUiStore();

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
  <PageBanner
    eyebrow="YOUR LITTLE CORNER"
    :title="(profile?.name || '市集旅人') + '，好久不見。'"
    description="收藏、出攤與活動計畫，你的市集生活都在這裡。"
  />
  <section class="wrap section">
    <div
      class="account-summary flex items-center gap-5 mb-10 tablet:flex-wrap mobile:gap-2.5"
    >
      <RouterLink
        class="flex flex-col items-center gap-[5px] bg-[#eee8db] rounded-[6px] flex-1 p-5.5 mobile:py-[15px] mobile:px-2"
        to="/favorites"
        ><Icon class="text-brand" name="heart" /><b
          class="text-[25px] mobile:text-[23px]"
          >{{ favorites.length }}</b
        ><span class="text-[11px] text-[#827d6b] mobile:text-[10px]"
          >我的收藏 ↗</span
        ></RouterLink
      >
      <div
        class="flex flex-col items-center gap-[5px] bg-[#eee8db] rounded-[6px] flex-1 p-5.5 mobile:py-[15px] mobile:px-2"
      >
        <Icon class="text-brand" name="bag" /><b
          class="text-[25px] mobile:text-[23px]"
          >{{ applications.length }}</b
        ><span class="text-[11px] text-[#827d6b] mobile:text-[10px]"
          >出攤報名</span
        >
      </div>
      <div
        class="flex flex-col items-center gap-[5px] bg-[#eee8db] rounded-[6px] flex-1 p-5.5 mobile:py-[15px] mobile:px-2"
      >
        <Icon class="text-brand" name="calendar" /><b
          class="text-[25px] mobile:text-[23px]"
          >{{ listings.length }}</b
        ><span class="text-[11px] text-[#827d6b] mobile:text-[10px]"
          >活動刊登</span
        >
      </div>
      <button
        class="button secondary ml-5 tablet:ml-0 mobile:text-[11px] mobile:mt-[7px]"
        v-if="profile"
        @click="logout"
      >
        登出</button
      ><RouterLink
        class="button primary ml-5 tablet:ml-0 mobile:text-[11px] mobile:mt-[7px]"
        v-else
        :to="{ name: 'login', query: { redirect: '/account' } }"
      >
        登入
      </RouterLink>
    </div>
    <h2>我的出攤報名</h2>
    <div v-if="!applications.length" class="record-empty">
      還沒有報名紀錄。<RouterLink class="text-brand" to="/explore"
        >找一場適合你的市集 →</RouterLink
      >
    </div>
    <div class="record" v-for="a in applications">
      <div>
        <RouterLink :to="'/market/' + a.marketId"
          ><b>{{ a.marketName }}</b></RouterLink
        >
        <p class="mt-[5px] mb-0 text-[11px] [overflow-wrap:anywhere] mx-0">
          {{ a.brand }} · {{ a.category }}
        </p>
      </div>
      <span class="status-pill mobile:text-[9px]"
        >{{ stageLabel(a) }}（示範）</span
      >
    </div>
    <h2 class="section-title mt-10 mobile:text-[24px] mobile:mt-8">
      我的活動刊登
    </h2>
    <div v-if="!listings.length" class="record-empty">
      還沒有刊登活動。<RouterLink class="text-brand" to="/organizer"
        >從一個好點子開始 →</RouterLink
      >
    </div>
    <div class="record" v-for="l in listings">
      <div>
        <b>{{ l.title }}</b>
        <p class="mt-[5px] mb-0 text-[11px] [overflow-wrap:anywhere] mx-0">
          {{ l.city }} · {{ l.start }} — {{ l.end }} · {{ l.plan }}
        </p>
      </div>
      <span class="status-pill mobile:text-[9px]">{{ l.status }}（示範）</span>
    </div>
    <h2 class="section-title mt-10 mobile:text-[24px] mobile:mt-8">
      我的詢問紀錄
    </h2>
    <div v-if="!tickets.length" class="record-empty">目前沒有詢問紀錄。</div>
    <div class="record" v-for="t in tickets">
      <div>
        <b>{{ t.subject }}</b>
        <p class="mt-[5px] mb-0 text-[11px] [overflow-wrap:anywhere] mx-0">
          {{ t.message }}
        </p>
      </div>
      <span class="status-pill mobile:text-[9px]">{{ t.status }}（示範）</span>
    </div>
    <p class="demo-note">
      這是本機體驗空間，不會實際送出申請或寄送訊息，資料也不會同步至其他裝置。
    </p>
  </section>
</template>

<style scoped>
.record a:hover {
  color: var(--orange);
}
</style>
