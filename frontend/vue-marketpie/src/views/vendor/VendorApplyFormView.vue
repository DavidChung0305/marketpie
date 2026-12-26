<script setup>
import { computed, onMounted, ref } from "vue";
import { useRoute, useRouter, onBeforeRouteLeave } from "vue-router";
import Icon from "@/components/AppIcon.vue";
import BaseModal from "@/components/BaseModal.vue";
import ConfirmDialog from "@/components/ConfirmDialog.vue";
import DocumentItem from "@/components/DocumentItem.vue";
import { formatDate, formatDateRange } from "@/data/applyStatus";
import { groupCategories } from "@/data/categoryGroups";
import { useConfirm } from "@/composables/useConfirm";
import { useVendorStore } from "@/stores/vendor";
import { useUiStore } from "@/stores/ui";

const route = useRoute();
const router = useRouter();
const vendor = useVendorStore();
const { notify } = useUiStore();
const marketId = Number(route.params.marketId);

// 後端的 ApplyFormDTO；找不到市集時是 null
const applyForm = ref(null);
const stall = ref(null);
const loaded = ref(false);
const loadError = ref("");

const form = ref({
  categoryId: null,
  productDescription: "",
  needElectricity: false,
  electricityNote: "",
  specialRequest: "",
  agree: false,
});
// 後端 400 回傳的欄位錯誤
const errors = ref({});
const fieldError = (key) => errors.value[key]?.[0];
const submitting = ref(false);
const submitted = ref(false);
const showConfirm = ref(false);

// 報名頁資料（分類、文件、名額）每次都跟後端拿；上傳文件、送出失敗後也重抓
async function loadForm() {
  applyForm.value = await vendor.fetchApplyForm(marketId);
  const categories = applyForm.value?.categories ?? [];
  // 原本選的分類還在就保留；只有一個可選分類時直接選好
  if (!categories.some((c) => c.categoryId === form.value.categoryId))
    form.value.categoryId =
      categories.length === 1 ? categories[0].categoryId : null;
}

onMounted(async () => {
  try {
    const [, s] = await Promise.all([loadForm(), vendor.fetchStall()]);
    stall.value = s;
    form.value.productDescription = s.description || "";
  } catch (err) {
    // 401 由 http.js 導向登入頁
    if (err.status !== 401)
      loadError.value =
        err.status === 403 ? err.message : "載入失敗，請重新整理頁面";
  } finally {
    loaded.value = true;
  }
});

const market = computed(() => applyForm.value.market);
const categoryGroups = computed(() =>
  groupCategories(applyForm.value.categories),
);
const selected = computed(() =>
  applyForm.value?.categories.find(
    (c) => c.categoryId === form.value.categoryId,
  ),
);
const missingRequired = computed(() =>
  (selected.value?.documents ?? []).filter(
    (d) => d.isRequired && d.status !== "uploaded",
  ),
);

// 不能報名的原因，附上可以處理的頁面
function blockerLink(blocker) {
  if (blocker.code === "alreadyApplied")
    return {
      to: {
        name: "myapply-detail",
        params: { id: applyForm.value.existingApplicationId },
      },
      label: "查看這筆報名 →",
    };
  if (["stallIncomplete", "noMatchingCategory"].includes(blocker.code))
    return { to: { name: "profile" }, label: "前往我的攤位 →" };
  return null;
}

const valid = computed(
  () =>
    applyForm.value?.blockers.length === 0 &&
    selected.value?.canApply &&
    form.value.productDescription.trim() &&
    (!form.value.needElectricity || form.value.electricityNote.trim()) &&
    form.value.agree,
);

// 還不能送出時，告訴使用者缺什麼
const hint = computed(() => {
  if (!applyForm.value || applyForm.value.blockers.length)
    return "目前無法報名，原因請見上方說明。";
  if (!selected.value) return "請選擇報名分類。";
  if (!selected.value.canApply) return "請先上傳這個分類的必附文件。";
  if (!form.value.productDescription.trim()) return "請填寫這次要販售的商品。";
  if (form.value.needElectricity && !form.value.electricityNote.trim())
    return "請說明用電需求。";
  if (!form.value.agree) return "請閱讀並勾選同意招募條件。";
  return "送出報名不需付款，主辦方審核通過後才需要繳交攤位費。";
});

// 在報名頁直接上傳缺少的文件；成功後重抓報名資料，更新分類能不能報名
const savingDoc = ref(null);
const docErrors = ref({});
async function saveDocument(doc, data) {
  savingDoc.value = doc.documentTypeId;
  docErrors.value = { ...docErrors.value, [doc.documentTypeId]: {} };
  try {
    await vendor.saveDocument(doc.documentTypeId, data);
    await loadForm();
    notify(`${doc.name}已儲存`);
  } catch (err) {
    if (err.status === 400 && err.data?.errors)
      docErrors.value = {
        ...docErrors.value,
        [doc.documentTypeId]: err.data.errors,
      };
    else if (err.status !== 401)
      notify(err.status === 404 ? err.message : "儲存失敗，請稍後再試");
  } finally {
    savingDoc.value = null;
  }
}

function openConfirm() {
  if (valid.value) showConfirm.value = true;
}

async function submit() {
  if (!valid.value || submitting.value) return;
  submitting.value = true;
  errors.value = {};
  try {
    const created = await vendor.submitApplication({
      marketId,
      categoryId: form.value.categoryId,
      productDescription: form.value.productDescription.trim(),
      needElectricity: form.value.needElectricity,
      electricityNote: form.value.needElectricity
        ? form.value.electricityNote.trim()
        : null,
      specialRequest: form.value.specialRequest.trim() || null,
    });
    submitted.value = true;
    notify("報名已送出，請等待主辦方審核");
    router.replace({ name: "myapply-detail", params: { id: created.id } });
  } catch (err) {
    showConfirm.value = false;
    if (err.status === 400 && err.data?.errors) {
      errors.value = err.data.errors;
      notify("資料格式有誤，請檢查標示的欄位");
    } else if (err.status === 409) {
      // 條件在填表期間變了（例如名額滿了、文件過期），重抓後上方會顯示原因
      notify(err.message);
      await loadForm().catch(() => {});
    } else if (err.status !== 401) {
      notify(err.status === 404 ? err.message : "送出失敗，請稍後再試");
    }
  } finally {
    submitting.value = false;
  }
}

const dirty = computed(
  () =>
    !submitted.value &&
    (form.value.needElectricity ||
      form.value.specialRequest.trim() ||
      form.value.productDescription !== (stall.value?.description || "")),
);
const { dialog, confirm, answer } = useConfirm();
onBeforeRouteLeave(
  () =>
    !dirty.value ||
    confirm({
      title: "報名表還沒送出",
      message: "離開這個頁面，剛才填寫的報名內容不會保留。",
      confirmText: "不送出，離開",
      cancelText: "留在這頁",
    }),
);
</script>

<template>
  <section class="m-6 max-w-5xl">
    <RouterLink
      :to="'/market/' + marketId"
      class="text-[14px] text-[#8d8574] hover:text-[var(--orange)]"
    >
      ← 返回市集頁面
    </RouterLink>

    <div
      v-if="!loaded || loadError || !applyForm"
      class="mt-6 py-10 px-5 text-center text-[#8d8574] text-[15px] bg-[#fffdf7] border border-dashed border-[#d8cdbd] rounded-lg"
    >
      <template v-if="!loaded">報名資料載入中…</template>
      <template v-else-if="loadError">{{ loadError }}</template>
      <template v-else>
        找不到這場市集，或市集尚未開放。
        <RouterLink class="text-[var(--orange)]" to="/explore"
          >去探索其他市集 →</RouterLink
        >
      </template>
    </div>

    <template v-else>
      <div class="mt-6">
        <h1 class="text-2xl lg:text-[28px] font-semibold">報名市集</h1>
        <p class="mt-2 text-[14px] text-[#8d8574]">
          選擇報名分類、確認應附文件並填寫報名內容，送出後由主辦方審核。
        </p>
      </div>

      <!-- 不能報名的原因 -->
      <div
        v-if="applyForm.blockers.length"
        class="mt-6 rounded-lg border border-[#ecd3cc] bg-[#f8e7e3] p-4 text-[14px] text-[#a94f3d]"
      >
        <p class="m-0 font-semibold">目前無法報名這場市集：</p>
        <ul class="mt-2 mb-0 list-disc pl-5">
          <li v-for="b in applyForm.blockers" :key="b.code" class="mt-1">
            {{ b.message }}
            <RouterLink
              v-if="blockerLink(b)"
              :to="blockerLink(b).to"
              class="ml-1 underline"
            >
              {{ blockerLink(b).label }}
            </RouterLink>
            <span
              v-if="b.code === 'noMatchingCategory'"
              class="block text-[13px]"
            >
              這場市集招募：{{ applyForm.marketCategoryNames.join("、") }}
            </span>
          </li>
        </ul>
      </div>

      <div
        class="mt-6 grid grid-cols-[minmax(0,1fr)_300px] gap-6 tablet:grid-cols-1"
      >
        <!-- 左：報名表 -->
        <form class="grid gap-6 min-w-0" @submit.prevent="openConfirm">
          <!-- 招募條件 -->
          <fieldset class="vendor-card">
            <legend class="vendor-card-title">招募條件</legend>
            <p class="m-0 text-[14px] leading-6 whitespace-pre-line">
              {{ market.recruitmentRequirements || "主辦方沒有填寫招募條件。" }}
            </p>
            <label class="mt-4 inline-flex items-center gap-2 text-[13px]">
              <input
                v-model="form.agree"
                type="checkbox"
                class="h-4 w-4 [accent-color:var(--orange)]"
              />
              我已閱讀並同意以上招募條件
            </label>
          </fieldset>

          <!-- 報名分類與應附文件 -->
          <fieldset class="vendor-card">
            <legend class="vendor-card-title">報名分類*</legend>
            <p
              v-if="!applyForm.categories.length"
              class="m-0 text-[14px] text-[#8d8574]"
            >
              你的攤位分類都不在這場市集的招募分類中。
            </p>
            <template v-else>
              <p class="mt-0 mb-3 text-[12px] text-[#8d8574]">
                只列出你的攤位分類中、這場市集有招募的分類，選 1 個報名。
              </p>
              <div
                v-for="group in categoryGroups"
                :key="group.name"
                class="mt-2"
              >
                <p class="text-[11px] text-muted mt-0 mb-1.5">
                  {{ group.name }}
                </p>
                <div class="flex flex-wrap gap-2">
                  <label
                    v-for="c in group.categories"
                    :key="c.categoryId"
                    class="choice-chip"
                    :class="{ active: form.categoryId === c.categoryId }"
                  >
                    <input
                      v-model="form.categoryId"
                      class="sr-only"
                      type="radio"
                      :value="c.categoryId"
                    />
                    {{ c.categoryName
                    }}<span v-if="!c.canApply" class="ml-1 opacity-80"
                      >（缺文件）</span
                    >
                  </label>
                </div>
              </div>
              <p v-if="fieldError('categoryId')" class="field-error">
                {{ fieldError("categoryId") }}
              </p>

              <!-- 選定分類的應附文件 -->
              <div v-if="selected" class="mt-5 border-t border-[#e2dacd] pt-5">
                <p
                  v-if="!selected.documents.length"
                  class="m-0 text-[14px] text-[#6e795d]"
                >
                  <Icon name="check" :size="16" class="align-[-3px]" />
                  「{{ selected.categoryName }}」不需要附文件。
                </p>
                <template v-else>
                  <p class="mt-0 mb-3 text-[14px]">
                    「{{ selected.categoryName }}」的應附文件
                    <span v-if="missingRequired.length" class="text-brand">
                      ，還缺
                      {{
                        missingRequired.length
                      }}
                      份必附文件，可以直接在這裡上傳
                    </span>
                  </p>
                  <div class="grid gap-3">
                    <DocumentItem
                      v-for="doc in selected.documents"
                      :key="doc.documentTypeId"
                      :document="doc"
                      :saving="savingDoc === doc.documentTypeId"
                      :errors="docErrors[doc.documentTypeId]"
                      @save="saveDocument(doc, $event)"
                    />
                  </div>
                </template>
              </div>
            </template>
          </fieldset>

          <!-- 報名內容 -->
          <fieldset class="vendor-card">
            <legend class="vendor-card-title">報名內容</legend>

            <label class="form-label"
              >這次要販售的商品*<textarea
                v-model="form.productDescription"
                class="form-field w-full min-h-30 [resize:vertical]"
                maxlength="500"
                placeholder="介紹這次帶來市集的商品、價格帶與特色"
              ></textarea
              ><span class="text-right text-[10px] text-[#a9a294]"
                >{{ form.productDescription.length }} / 500</span
              ><span
                v-if="fieldError('productDescription')"
                class="field-error"
                >{{ fieldError("productDescription") }}</span
              ></label
            >

            <div class="form-label">
              用電需求*
              <div class="flex gap-2">
                <label
                  class="choice-chip"
                  :class="{ active: !form.needElectricity }"
                >
                  <input
                    v-model="form.needElectricity"
                    class="sr-only"
                    type="radio"
                    :value="false"
                  />不需要用電
                </label>
                <label
                  class="choice-chip"
                  :class="{ active: form.needElectricity }"
                >
                  <input
                    v-model="form.needElectricity"
                    class="sr-only"
                    type="radio"
                    :value="true"
                  />需要用電
                </label>
              </div>
            </div>
            <label v-if="form.needElectricity" class="form-label"
              >用電說明*<input
                v-model="form.electricityNote"
                class="form-field w-full"
                maxlength="300"
                placeholder="例如：電熱水壺 1500W、展示燈 60W"
              /><span
                v-if="fieldError('electricityNote')"
                class="field-error"
                >{{ fieldError("electricityNote") }}</span
              ></label
            >

            <label class="form-label mb-0"
              >特殊需求<textarea
                v-model="form.specialRequest"
                class="form-field w-full min-h-20 [resize:vertical]"
                maxlength="300"
                placeholder="例如：希望與朋友攤位相鄰、需要遮陽棚（選填）"
              ></textarea
              ><span v-if="fieldError('specialRequest')" class="field-error">{{
                fieldError("specialRequest")
              }}</span></label
            >
          </fieldset>

          <div class="text-center">
            <button
              type="submit"
              class="button primary min-w-50"
              :disabled="!valid || submitting"
            >
              送出報名<Icon name="arrow" :size="18" />
            </button>
            <p class="demo-note">{{ hint }}</p>
          </div>
        </form>

        <!-- 右：市集摘要 -->
        <aside
          class="self-start sticky top-6 rounded-lg border border-[#e3d7c4] bg-[#f0e8d9] p-5 tablet:static"
        >
          <img
            v-if="market.posterUrl"
            :src="market.posterUrl"
            :alt="market.name + ' 海報'"
            class="h-36 w-full rounded-md object-cover"
          />
          <h2 class="mt-4 text-[18px] font-semibold leading-snug">
            {{ market.name }}
          </h2>
          <div class="mt-3 grid gap-2 text-[13px] text-[#6b675f]">
            <span class="flex items-center gap-2"
              ><Icon name="calendar" :size="16" />{{
                formatDateRange(market.startDate, market.endDate)
              }}</span
            >
            <span class="flex items-center gap-2"
              ><Icon name="pin" :size="16" />{{ market.address }}</span
            >
          </div>
          <hr class="my-4 border-0 border-t border-[#ddd2bf]" />
          <p class="text-[12px] text-[#8d8574]">報名期間</p>
          <p class="mt-1 text-[14px]">
            {{ formatDate(market.applicationStartDate) }} –
            {{ formatDate(market.applicationEndDate) }}
          </p>
          <p class="mt-3 text-[12px] text-[#8d8574]">
            攤位費（審核通過後繳交）
          </p>
          <p class="price my-1!">NT$ {{ market.boothFee.toLocaleString() }}</p>
          <p class="text-[12px] text-[#8d8574]">
            剩餘攤位：{{ market.remainingBooths }} / {{ market.boothLimit }} 攤
          </p>
          <template v-if="stall">
            <hr class="my-4 border-0 border-t border-[#ddd2bf]" />
            <p class="text-[12px] text-[#8d8574]">報名的攤位</p>
            <p class="mt-1 text-[14px] font-semibold">{{ stall.brand }}</p>
            <p class="text-[12px] text-[#8d8574]">
              {{ stall.owner }} · {{ stall.phone }}
              <RouterLink
                :to="{ name: 'profile' }"
                class="ml-1 text-[var(--orange)]"
                >修改</RouterLink
              >
            </p>
          </template>
        </aside>
      </div>

      <!-- 送出前確認 -->
      <BaseModal
        :show="showConfirm"
        @close="!submitting && (showConfirm = false)"
      >
        <h2 class="text-[22px] font-semibold">確認送出報名？</h2>
        <dl class="mt-5 grid gap-3 text-[14px]">
          <div>
            <dt class="text-[12px] text-[#989382]">市集</dt>
            <dd class="m-0">
              {{ market.name }}（{{
                formatDateRange(market.startDate, market.endDate)
              }}）
            </dd>
          </div>
          <div>
            <dt class="text-[12px] text-[#989382]">報名分類</dt>
            <dd class="m-0">{{ selected?.categoryName }}</dd>
          </div>
          <div>
            <dt class="text-[12px] text-[#989382]">用電需求</dt>
            <dd class="m-0">
              {{
                form.needElectricity
                  ? "需要：" + form.electricityNote
                  : "不需要"
              }}
            </dd>
          </div>
          <div>
            <dt class="text-[12px] text-[#989382]">攤位費（審核通過後繳交）</dt>
            <dd class="m-0">NT$ {{ market.boothFee.toLocaleString() }}</dd>
          </div>
        </dl>
        <p class="mt-5 text-[13px] text-[#8d8574]">
          送出後在主辦方審核前都可以取消報名。
        </p>
        <div class="mt-6 flex justify-end gap-3">
          <button
            type="button"
            class="button secondary"
            :disabled="submitting"
            @click="showConfirm = false"
          >
            再檢查一下
          </button>
          <button
            type="button"
            class="button primary"
            :disabled="submitting"
            @click="submit"
          >
            {{ submitting ? "送出中…" : "確認送出" }}
          </button>
        </div>
      </BaseModal>
    </template>

    <ConfirmDialog :dialog="dialog" @answer="answer" />
  </section>
</template>

<style scoped>
/* 卡片樣式和我的攤位一致 */
.vendor-card {
  border: 1px solid #e2dacd;
  background: #fffdf7;
  border-radius: 8px;
  padding: 24px;
  margin: 0;
  min-width: 0;
}
.vendor-card-title {
  font-size: 20px;
  font-weight: 600;
  padding: 0 8px;
  margin-left: -8px;
}
.field-error {
  color: var(--orange);
  font-size: 11px;
  margin: 4px 0 0;
}
.choice-chip {
  border: 1px solid #ddd3c2;
  background: #fffef9;
  border-radius: 999px;
  padding: 6px 14px;
  font-size: 12px;
  color: #5d6152;
  cursor: pointer;
}
.choice-chip:hover,
.choice-chip:has(:focus-visible) {
  border-color: var(--orange);
}
.choice-chip.active {
  border-color: var(--orange);
  background: var(--orange);
  color: #fff;
}
.button:disabled {
  opacity: 0.45;
  cursor: not-allowed;
}
@media (max-width: 640px) {
  .vendor-card {
    padding: 18px 16px;
  }
}
</style>
