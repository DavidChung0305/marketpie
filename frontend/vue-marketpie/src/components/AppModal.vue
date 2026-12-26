<script setup>
import { ref, watch, nextTick, onMounted, onUnmounted } from "vue";
import { storeToRefs } from "pinia";
import Icon from "@/components/AppIcon.vue";
import { categories } from "@/data/categories";
import { useMarketStore } from "@/stores/market";
import { useVendorStore } from "@/stores/vendor";
import { useAuthStore } from "@/stores/auth";
import { useUiStore } from "@/stores/ui";
const marketStore = useMarketStore();
const vendorStore = useVendorStore();
const auth = useAuthStore();
const ui = useUiStore();
const { modal, modalTitle, modalMarket, selectedPlan } = storeToRefs(ui);
const { closeModal, notify } = ui;
const form = ref({});
const submitted = ref(false);
let previousFocus;
watch(modal, async (value) => {
  document.body.style.overflow = value ? "hidden" : "";
  if (!value) {
    await nextTick();
    if (previousFocus?.isConnected) previousFocus.focus();
    return;
  }
  previousFocus = document.activeElement;
  form.value = {
    name: auth.profile?.name || "",
    email: "",
    category: "手作設計",
    electricity: false,
    city: "臺北市",
  };
  submitted.value = false;
  await nextTick();
  document.querySelector(".modal input, .modal button")?.focus();
  // 報名時自動帶入後端「我的攤位」的資料，仍可在視窗內修改
  // 分類不帶入：報名表的分類選項和攤位分類（資料庫）不同
  if (value !== "apply" || !auth.isVendor) return;
  const fields = form.value;
  const stall = await vendorStore.fetchStall().catch(() => null);
  // 資料回來前視窗已關閉或重開，就不要覆蓋
  if (!stall || form.value !== fields) return;
  fields.name = stall.owner || fields.name;
  fields.brand ||= stall.brand;
  fields.description ||= stall.description;
});
watch(submitted, async (value) => {
  if (value) {
    await nextTick();
    document.querySelector(".modal-close")?.focus();
  }
});
function keydown(event) {
  if (!modal.value) return;
  if (event.key === "Escape") closeModal();
  if (event.key !== "Tab") return;
  const nodes = [
    ...document.querySelectorAll(
      ".modal button, .modal input, .modal select, .modal textarea, .modal a",
    ),
  ].filter((node) => !node.disabled);
  const first = nodes[0],
    last = nodes.at(-1);
  if (event.shiftKey && document.activeElement === first) {
    event.preventDefault();
    last?.focus();
  } else if (!event.shiftKey && document.activeElement === last) {
    event.preventDefault();
    first?.focus();
  }
}
onMounted(() => window.addEventListener("keydown", keydown));
onUnmounted(() => {
  window.removeEventListener("keydown", keydown);
  document.body.style.overflow = "";
});
function submit() {
  if (
    modal.value === "apply" &&
    !marketStore.apply(modalMarket.value, form.value)
  )
    return;
  if (
    modal.value === "listing" &&
    !marketStore.createListing(form.value, selectedPlan.value)
  )
    return;
  if (modal.value === "support") marketStore.createTicket(form.value);
  submitted.value = true;
}
</script>

<template>
  <div
    v-if="modal"
    class="modal-overlay fixed [inset:0] bg-[#29291e70] z-100 flex items-center justify-center p-[25px] [backdrop-filter:blur(4px)] mobile:p-[13px]"
    @click.self="closeModal"
  >
    <section
      class="modal relative w-140 max-w-full max-h-[90dvh] overflow-auto bg-cream rounded-[10px] p-9 [box-shadow:0_20px_90px_#211e2830] mobile:py-[29px] mobile:px-5.5 mobile:max-h-[93dvh]"
      role="dialog"
      aria-modal="true"
      aria-labelledby="modal-title"
    >
      <button
        class="modal-close absolute right-[15px] top-[15px] p-1.5 mobile:right-2.5 mobile:top-2.5"
        @click="closeModal"
        aria-label="關閉視窗"
      >
        <Icon name="close" /></button
      ><template v-if="submitted"
        ><div
          class="success-icon h-16.5 w-16.5 rounded-full text-[#738262] bg-[#e2e8d9] grid place-items-center mb-[25px]"
        >
          <Icon name="check" :size="35" />
        </div>
        <div class="eyebrow text-[8px]">A GOOD START</div>
        <h2 class="text-[25px] pr-[15px] mobile:text-[22px]" id="modal-title">
          {{
            modal === "apply"
              ? "出攤的第一步，完成了！"
              : modal === "listing"
                ? "你的市集提案，已收好。"
                : "你的問題，已記錄。"
          }}
        </h2>
        <p class="text-[12px] leading-[1.9]">
          已儲存至這台裝置的體驗紀錄。這是前台示範，沒有實際送出、付款或寄信。
        </p>
        <RouterLink to="/account" class="button primary" @click="closeModal"
          >查看我的紀錄 <Icon name="arrow" :size="18" /></RouterLink></template
      ><template v-else
        ><div class="eyebrow text-[8px]">HELLO, MARKET PEOPLE</div>
        <h2 class="text-[25px] pr-[15px] mobile:text-[22px]" id="modal-title">
          {{ modalTitle }}
        </h2>
        <p class="modal-intro mobile:text-[11px] text-[12px] leading-[1.9]">
          填寫下方資料，開始下一場美好相遇。
        </p>
        <form @submit.prevent="submit">
          <template v-if="modal === 'listing'"
            ><label class="form-label"
              >市集名稱<input
                class="form-field w-full"
                required
                maxlength="70"
                v-model="form.title"
                placeholder="給這場相遇一個名字"
            /></label>
            <div class="form-row">
              <label class="form-label mobile:mb-[13px]"
                >開始日期<input
                  class="form-field w-full"
                  required
                  type="date"
                  v-model="form.start" /></label
              ><label class="form-label mobile:mb-[13px]"
                >結束日期<input
                  class="form-field w-full"
                  required
                  type="date"
                  :min="form.start"
                  v-model="form.end"
              /></label>
            </div>
            <div class="form-row">
              <label class="form-label mobile:mb-[13px]"
                >活動縣市<select class="form-field w-full" v-model="form.city">
                  <option>臺北市</option>
                  <option>臺中市</option>
                  <option>臺南市</option>
                  <option>高雄市</option>
                </select></label
              ><label class="form-label mobile:mb-[13px]"
                >刊登方案<select
                  class="form-field w-full"
                  v-model="selectedPlan"
                >
                  <option>單次刊登</option>
                  <option>季度同行</option>
                  <option>品牌共創</option>
                </select></label
              >
            </div>
            <label class="form-label"
              >活動地址<input
                class="form-field w-full"
                required
                v-model="form.address"
                maxlength="160"
                placeholder="請填寫完整地址" /></label
            ><label class="form-label"
              >活動介紹<textarea
                class="form-field w-full min-h-22.5 [resize:vertical]"
                required
                v-model="form.description"
                maxlength="1500"
                placeholder="分享你的活動特色與招募期待"
              ></textarea></label
          ></template>
          <div class="form-row">
            <label class="form-label mobile:mb-[13px]"
              >聯絡人姓名<input
                class="form-field w-full"
                required
                v-model="form.name"
                maxlength="40"
                autocomplete="name"
                placeholder="怎麼稱呼你？" /></label
            ><label class="form-label mobile:mb-[13px]"
              >電子信箱<input
                class="form-field w-full"
                required
                type="email"
                v-model="form.email"
                maxlength="120"
                autocomplete="email"
                placeholder="hello@example.com"
            /></label>
          </div>
          <template v-if="modal === 'apply'"
            ><label class="form-label"
              >品牌名稱<input
                class="form-field w-full"
                required
                v-model="form.brand"
                maxlength="60"
                placeholder="讓大家認識你的品牌" /></label
            ><label class="form-label"
              >商品類別<select
                class="form-field w-full"
                v-model="form.category"
              >
                <option v-for="c in categories.slice(1)">{{ c.name }}</option>
              </select></label
            ><label class="form-label"
              >商品與品牌介紹<textarea
                class="form-field w-full min-h-22.5 [resize:vertical]"
                required
                v-model="form.description"
                maxlength="1500"
                placeholder="介紹你的作品與販售內容"
              ></textarea></label
            ><label
              class="checkbox flex flex-row text-[11px] gap-2.5 mb-4 flex-1 min-w-0 items-center"
              ><input
                class="form-field w-4 h-4 [accent-color:var(--orange)]"
                type="checkbox"
                v-model="form.electricity"
              />需要用電</label
            ><label class="form-label" v-if="form.electricity"
              >用電需求<input
                class="form-field w-full"
                required
                v-model="form.electricityNote"
                placeholder="電器名稱與瓦數" /></label></template
          ><template v-if="modal === 'support'"
            ><label class="form-label"
              >詢問主旨<input
                class="form-field w-full"
                required
                v-model="form.subject"
                maxlength="100"
                placeholder="想詢問什麼呢？" /></label
            ><label class="form-label"
              >問題內容<textarea
                class="form-field w-full min-h-22.5 [resize:vertical]"
                required
                v-model="form.message"
                maxlength="1500"
                placeholder="請描述你的問題"
              ></textarea></label
          ></template>
          <p class="demo-note">
            資料僅保存在此瀏覽器，請勿填入敏感個資。此示範不會寄信或收費。
          </p>
          <button type="submit" class="button primary full-width">
            {{
              modal === "apply"
                ? "送出示範報名"
                : modal === "listing"
                  ? "建立示範刊登"
                  : "儲存詢問紀錄"
            }}<Icon name="arrow" :size="18" />
          </button></form
      ></template>
    </section>
  </div>
</template>

<style scoped>
.modal:has(.success-icon) {
  padding-top: 45px;
  padding-bottom: 45px;
}
.modal:has(.success-icon) .button {
  margin-top: 10px;
}
</style>
