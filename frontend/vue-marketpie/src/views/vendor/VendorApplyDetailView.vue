<script setup>
import { computed, ref, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import Icon from "@/components/AppIcon.vue";
import ApplyStatusBadge from "@/components/ApplyStatusBadge.vue";
import BaseModal from "@/components/BaseModal.vue";
import {
  getStage,
  getHistoryStage,
  isHistory,
  formatDate,
  formatDateRange,
  formatDeadline,
  isDeadlineNear,
  APPLY_REFRESH_INTERVAL,
} from "@/data/applyStatus";
import { useAutoRefresh } from "@/composables/useAutoRefresh";
import { useVendorStore } from "@/stores/vendor";
import { useUiStore } from "@/stores/ui";

const route = useRoute();
const router = useRouter();
const vendor = useVendorStore();
const { notify } = useUiStore();

// 審核狀態由主辦在後台修改，每次進頁面都重抓
const application = ref(null);
const loaded = ref(false);
const loadError = ref("");
watch(
  () => route.params.id,
  async (id) => {
    // 離開此頁時 id 會變成 undefined，不用再抓
    if (!id) return;
    loaded.value = false;
    loadError.value = "";
    try {
      application.value = await vendor.fetchApplication(id);
    } catch (err) {
      // 401 由 http.js 導向登入頁
      if (err.status !== 401)
        loadError.value =
          err.status === 403 ? err.message : "載入失敗，請重新整理頁面";
    } finally {
      loaded.value = true;
    }
  },
  { immediate: true },
);

// 停在頁面上時定時重抓：主辦方審核通過、退件，或付款完成時更新畫面並提示
useAutoRefresh(async () => {
  const id = route.params.id;
  if (!id || !application.value || cancelling.value) return;
  try {
    const latest = await vendor.fetchApplication(id);
    // 抓的期間換了頁面或已經取消，結果就不用了
    if (route.params.id !== id || cancelling.value) return;
    const before = application.value;
    if (
      latest &&
      (latest.reviewStatus !== before.reviewStatus ||
        latest.paymentStatus !== before.paymentStatus)
    )
      notify("報名狀態已更新");
    application.value = latest;
  } catch {
    // 背景更新失敗就保留原本的畫面
  }
}, APPLY_REFRESH_INTERVAL);

const market = computed(() => application.value.market);
// 送出報名當下的攤位資料與文件；後端還沒補建時是 null，就不顯示
const snapshot = computed(() => application.value.snapshot);
const stage = computed(() => getStage(application.value));
// 市集結束或下架就是歷史紀錄：只顯示最後結果，不能再取消
const history = computed(() => isHistory(application.value));
const historyStage = computed(() =>
  history.value ? getHistoryStage(application.value) : null,
);
// 報名沒走完：不通過、逾期，或歷史紀錄裡不是「已參加」
const ended = computed(() =>
  history.value ? historyStage.value !== "attended" : stage.value === "failed",
);
const sentAt = computed(() => formatDate(application.value.createdTime));
const marketDate = computed(() =>
  formatDateRange(market.value.startDate, market.value.endDate),
);
const deadline = computed(() =>
  formatDeadline(application.value.paymentDeadline),
);
const deadlineNear = computed(() =>
  isDeadlineNear(application.value.paymentDeadline),
);

// 主辦方審核前可以取消，取消就刪除這筆報名
const canCancel = computed(
  () => application.value.reviewStatus === "pending" && !history.value,
);
const showCancel = ref(false);
const cancelling = ref(false);
async function cancel() {
  cancelling.value = true;
  try {
    await vendor.cancelApplication(application.value.id);
    notify("已取消報名");
    router.replace({ name: "myapply" });
  } catch (err) {
    showCancel.value = false;
    // 409 = 主辦方剛好審核了，重抓顯示最新狀態
    if (err.status === 409) {
      notify(err.message);
      application.value = await vendor.fetchApplication(application.value.id);
    } else if (err.status !== 401) {
      notify(err.status === 404 ? err.message : "取消失敗，請稍後再試");
    }
  } finally {
    cancelling.value = false;
  }
}

// 進度條：目前走到第幾步；不通過停在審核，逾期停在繳費；
// 歷史紀錄沒走完的，停在當時那一步並標成失敗
const steps = ["送出報名", "主辦審核", "繳費", "報名成功"];
const progress = computed(() => {
  const at =
    { review: 1, payment: 2, checking: 2, success: 4 }[stage.value] ??
    (application.value.reviewStatus === "rejected" ? 1 : 2);
  return steps.map((label, i) => ({
    label,
    state:
      i < at ? "done" : i > at ? "todo" : ended.value ? "failed" : "current",
  }));
});
</script>

<template>
  <section class="m-6 max-w-5xl">
    <RouterLink
      :to="{
        name: 'myapply',
        query: application && history ? { tab: 'history' } : {},
      }"
      class="text-[14px] text-[#8d8574] hover:text-[var(--orange)]"
    >
      ← 返回我的申請
    </RouterLink>

    <div
      v-if="!loaded || loadError || !application"
      class="mt-6 py-10 px-5 text-center text-[#8d8574] text-[15px] bg-[#fffdf7] border border-dashed border-[#d8cdbd] rounded-lg"
    >
      <template v-if="!loaded">報名資料載入中…</template>
      <template v-else-if="loadError">{{ loadError }}</template>
      <template v-else>找不到這筆報名</template>
    </div>

    <!-- 有找到報名資料 -->
    <div v-else>
      <!-- 標題 -->
      <div class="mt-6 flex items-start justify-between gap-4">
        <div class="min-w-0">
          <h1 class="text-2xl lg:text-[28px] font-semibold">
            {{ market.name }}
          </h1>

          <p class="mt-2 text-[14px] text-[#8d8574]">
            {{ application.applicationNo }} · 送出日期 {{ sentAt }}
          </p>
        </div>

        <ApplyStatusBadge
          class="shrink-0 rounded-full! px-3! py-1! text-[13px]!"
          :application="application"
        />
      </div>

      <!-- 進度條 -->
      <ol
        class="mt-6 grid grid-cols-4 list-none m-0 rounded-lg border border-[#e2dacd] bg-[#fffdf7] py-5 px-3"
      >
        <li
          v-for="(step, i) in progress"
          :key="step.label"
          class="step flex flex-col items-center gap-2 text-center text-[14px] relative mobile:text-[12px]"
          :class="'step-' + step.state"
        >
          <span
            class="dot w-8 h-8 rounded-full flex items-center justify-center text-[13px] relative z-1"
          >
            <Icon v-if="step.state === 'done'" name="check" :size="16" />
            <Icon v-else-if="step.state === 'failed'" name="close" :size="16" />
            <template v-else>{{ i + 1 }}</template>
          </span>
          {{
            step.state === "current" && stage === "checking"
              ? "繳費確認中"
              : step.label
          }}
        </li>
      </ol>

      <!-- 目前狀態說明 -->
      <div
        class="mt-6 rounded-lg border p-5 text-[15px]"
        :class="
          ended
            ? 'border-[#ecd3cc] bg-[#f8e7e3] text-[#a94f3d]'
            : 'border-[#e2dacd] bg-[#f3e8d8] text-[#6b5641]'
        "
      >
        <!-- 歷史紀錄：市集結束或下架，只說明最後結果 -->
        <template v-if="history">
          <template v-if="historyStage === 'attended'"
            >市集已經結束，謝謝你的參與！</template
          >
          <template v-else-if="historyStage === 'rejected'"
            >這筆報名未通過審核。</template
          >
          <template v-else-if="historyStage === 'refunded'"
            >攤位費已經退款，這筆報名已結束。</template
          >
          <template v-else-if="historyStage === 'removed'">
            這場市集已經下架，報名已結束。
            <template v-if="application.paymentStatus === 'paid'"
              >已繳交的攤位費請和主辦方聯絡退款。</template
            >
          </template>
          <template v-else-if="application.reviewStatus === 'pending'"
            >市集已經結束，這筆報名沒有完成審核。</template
          >
          <template v-else>市集已經結束，這筆報名沒有完成繳費。</template>
          <span v-if="application.reviewNote" class="block mt-2"
            >主辦方說明：{{ application.reviewNote }}</span
          >
        </template>
        <template v-else-if="stage === 'review'">
          主辦方審核中，審核結果會更新在這裡。
          <button
            v-if="canCancel"
            type="button"
            class="button secondary mt-4 flex w-fit"
            @click="showCancel = true"
          >
            取消報名
          </button>
        </template>
        <template v-else-if="stage === 'payment'">
          審核通過！請線上繳交攤位費 NT$
          {{ market.boothFee.toLocaleString() }}，付款成功後即完成報名。
          <span
            v-if="deadline"
            class="block mt-2"
            :class="{ 'font-semibold text-[var(--orange)]': deadlineNear }"
          >
            請於 {{ deadline }} 前完成繳費，逾期報名會失效，攤位會釋出給其他攤商。
          </span>
          <!-- 結帳頁（f4）用報名 ID 向後端取得金額，並透過綠界付款 -->
          <RouterLink
            :to="{ name: 'checkout', query: { orderId: application.id } }"
            class="button primary mt-4 flex w-fit"
          >
            前往繳費<Icon name="arrow" :size="18" />
          </RouterLink>
        </template>
        <template v-else-if="stage === 'checking'"
          >已收到你的匯款資訊，等待主辦方確認。</template
        >
        <!-- 主辦方公布攤位安排後才有攤位編號 -->
        <template v-else-if="stage === 'success'">
          <template v-if="application.boothNumber">
            報名完成！你的攤位是
            <b class="text-[18px] text-[var(--orange)]">{{
              application.boothNumber
            }}</b>
            。
            <a
              v-if="market.boothLayoutUrl"
              :href="market.boothLayoutUrl"
              target="_blank"
              rel="noopener"
              class="button secondary mt-4 flex w-fit"
            >
              查看攤位配置圖
            </a>
          </template>
          <template v-else
            >報名完成！主辦方公布攤位安排後，你的攤位編號會顯示在這裡。</template
          >
        </template>
        <!-- 逾期：攤位已釋出，報名期間內可以重新報名同一場 -->
        <template v-else-if="application.paymentStatus === 'expired'">
          沒有在繳費期限{{ deadline ? `（${deadline}）` : "" }}前完成繳費，這筆報名已失效，攤位已釋出給其他攤商。
          <span class="block mt-2"
            >如果還想參加，可以在報名期間內重新報名；逾期後才完成付款的，平台會退款給你。</span
          >
          <RouterLink
            :to="{ name: 'vendor-apply', params: { marketId: market.id } }"
            class="button secondary mt-4 flex w-fit"
          >
            重新報名
          </RouterLink>
        </template>
        <template v-else>
          這筆報名已結束。
          <span v-if="application.reviewNote"
            >主辦方說明：{{ application.reviewNote }}</span
          >
        </template>
      </div>

      <!-- 市集資訊 -->
      <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <h2 class="text-xl font-semibold">市集資訊</h2>

        <div class="mt-5 grid grid-cols-1 gap-6 sm:grid-cols-3">
          <div>
            <p class="text-[14px] text-[#989382]">市集日期</p>
            <p class="mt-1 text-[16px]">{{ marketDate }}</p>
          </div>

          <div>
            <p class="text-[14px] text-[#989382]">地點</p>
            <p class="mt-1 text-[16px]">{{ market.address }}</p>
          </div>

          <div>
            <p class="text-[14px] text-[#989382]">攤位費</p>
            <p class="mt-1 text-[16px]">
              NT$ {{ market.boothFee.toLocaleString() }}
            </p>
          </div>
        </div>
      </div>

      <!-- 報名內容 -->
      <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
        <h2 class="text-xl font-semibold">報名內容</h2>

        <div class="mt-5 grid grid-cols-1 gap-6 sm:grid-cols-3">
          <div>
            <p class="text-[14px] text-[#989382]">品牌名稱</p>
            <p class="mt-1 text-[16px]">{{ application.brand }}</p>
          </div>

          <div>
            <p class="text-[14px] text-[#989382]">報名分類</p>
            <p class="mt-1 text-[16px]">{{ application.category || "—" }}</p>
          </div>

          <div>
            <p class="text-[14px] text-[#989382]">攤位編號</p>
            <p class="mt-1 text-[16px]">
              {{ application.boothNumber || "尚未公布" }}
            </p>
          </div>

          <div>
            <p class="text-[14px] text-[#989382]">聯絡人</p>
            <p class="mt-1 text-[16px]">{{ application.owner }}</p>
          </div>

          <div class="sm:col-span-2">
            <p class="text-[14px] text-[#989382]">電子信箱</p>
            <p class="mt-1 text-[16px] break-all">{{ application.email }}</p>
          </div>
        </div>

        <!-- 商品說明 -->
        <div class="mt-6 border-t border-[#e2dacd] pt-5">
          <p class="text-[14px] text-[#989382]">商品說明</p>
          <p class="mt-2 text-[16px] leading-6 whitespace-pre-line">
            {{ application.productDescription }}
          </p>
        </div>

        <!-- 用電 -->
        <div class="mt-5">
          <p class="text-[14px] text-[#989382]">用電需求</p>
          <p class="mt-2 text-[16px]">
            {{ application.needElectricity ? "需要" : "不需要" }}
          </p>
          <p
            v-if="application.needElectricity && application.electricityNote"
            class="mt-2 text-[14px] text-[#777665]"
          >
            {{ application.electricityNote }}
          </p>
        </div>

        <!-- 特殊需求 -->
        <div class="mt-5">
          <p class="text-[14px] text-[#989382]">特殊需求</p>
          <p class="mt-2 text-[16px] whitespace-pre-line">
            {{ application.specialRequest || "無" }}
          </p>
        </div>
      </div>

      <!-- 送出當下的攤位資料與文件（快照）：主辦方審核看的就是這份 -->
      <template v-if="snapshot">
        <p
          class="mt-6 rounded-lg border border-[#e2dacd] bg-[#f6f1e7] p-4 text-[14px] text-[#6b5641]"
        >
          <template v-if="snapshot.backfilled">
            這筆報名在保留送出內容的功能上線前送出，以下是
            {{ formatDate(snapshot.snapshotTime) }} 補存的攤位資料與文件。
          </template>
          <template v-else>
            以下是 {{ formatDate(snapshot.snapshotTime) }}
            送出報名當下的攤位資料與文件，主辦方會依這份內容審核；之後修改「我的攤位」或「我的文件」不會影響這筆報名。
          </template>
        </p>

        <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
          <h2 class="text-xl font-semibold">送出的攤位資料</h2>

          <div class="mt-5 flex items-center gap-4">
            <img
              v-if="snapshot.logo"
              :src="snapshot.logo"
              :alt="snapshot.brand + ' 大頭照'"
              class="h-16 w-16 shrink-0 rounded-full object-cover"
            />
            <div class="min-w-0">
              <p class="text-[18px] font-semibold">{{ snapshot.brand }}</p>
              <p class="mt-1 text-[14px] text-[#8d8574] break-all">
                {{ snapshot.owner }} · {{ snapshot.phone }} ·
                {{ snapshot.email }}
              </p>
              <a
                v-if="snapshot.web"
                :href="snapshot.web"
                target="_blank"
                rel="noopener"
                class="mt-1 block text-[14px] text-[var(--orange)] break-all"
                >{{ snapshot.web }}</a
              >
            </div>
          </div>

          <p
            v-if="snapshot.description"
            class="mt-5 text-[16px] leading-6 whitespace-pre-line"
          >
            {{ snapshot.description }}
          </p>

          <div v-if="snapshot.photos.length" class="mt-6">
            <p class="text-[14px] text-[#989382]">
              攤位照片（{{ snapshot.photos.length }} 張）
            </p>
            <div class="mt-2 grid grid-cols-3 gap-3 sm:grid-cols-5">
              <a
                v-for="photo in snapshot.photos"
                :key="photo"
                :href="photo"
                target="_blank"
                rel="noopener"
              >
                <img
                  :src="photo"
                  alt="攤位照片"
                  loading="lazy"
                  class="aspect-square w-full rounded-md object-cover"
                />
              </a>
            </div>
          </div>

          <div v-if="snapshot.products.length" class="mt-6">
            <p class="text-[14px] text-[#989382]">
              商品（{{ snapshot.products.length }} 項）
            </p>
            <ul class="mt-2 grid list-none gap-3 p-0 m-0">
              <li
                v-for="(p, i) in snapshot.products"
                :key="i"
                class="flex gap-4 rounded-md border border-[#ece5d8] p-3"
              >
                <img
                  :src="p.picture"
                  :alt="p.name"
                  loading="lazy"
                  class="h-16 w-16 shrink-0 rounded object-cover"
                />
                <div class="min-w-0">
                  <p class="text-[15px] font-medium">
                    {{ p.name }}
                    <span class="ml-2 text-[#8d8574]"
                      >NT$ {{ p.price.toLocaleString() }}</span
                    >
                  </p>
                  <p
                    v-if="p.description"
                    class="mt-1 text-[14px] text-[#6b675f] whitespace-pre-line"
                  >
                    {{ p.description }}
                  </p>
                </div>
              </li>
            </ul>
          </div>
        </div>

        <div class="mt-6 rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-6">
          <h2 class="text-xl font-semibold">送出的文件</h2>
          <p
            v-if="!snapshot.documents.length"
            class="mt-4 text-[14px] text-[#8d8574]"
          >
            這個報名分類不需要附文件。
          </p>
          <ul v-else class="mt-4 grid list-none gap-3 p-0 m-0">
            <li
              v-for="d in snapshot.documents"
              :key="d.documentTypeId"
              class="flex flex-wrap items-center justify-between gap-3 rounded-md border border-[#ece5d8] p-4"
            >
              <div class="min-w-0">
                <p class="text-[15px] font-medium">
                  {{ d.name }}
                  <span class="ml-1 text-[13px] text-[#989382]">{{
                    d.isRequired ? "必附" : "選附"
                  }}</span>
                </p>
                <p class="mt-1 text-[13px] text-[#8d8574]">
                  <template v-if="d.status !== 'uploaded'">未附上</template>
                  <template v-else>
                    {{ d.fileName }}
                    <template v-if="d.documentNo"> · 字號 {{ d.documentNo }}</template>
                    <template v-if="d.expiryDate">
                      · 有效期限 {{ formatDate(d.expiryDate) }}</template
                    >
                  </template>
                </p>
              </div>
              <a
                v-if="d.fileUrl"
                :href="d.fileUrl"
                target="_blank"
                rel="noopener"
                class="button secondary shrink-0 text-[13px]"
                >{{ d.fileType === "pdf" ? "查看 PDF" : "查看圖片" }}</a
              >
            </li>
          </ul>
        </div>
      </template>

      <!-- 取消報名確認 -->
      <BaseModal
        :show="showCancel"
        @close="!cancelling && (showCancel = false)"
      >
        <h2 class="text-[22px] font-semibold">確定要取消報名？</h2>
        <p class="mt-4 text-[14px] text-[#6b675f]">
          取消後會刪除「{{
            market.name
          }}」的這筆報名，之後如果還在報名期間可以重新報名。
        </p>
        <div class="mt-6 flex justify-end gap-3">
          <button
            type="button"
            class="button secondary"
            :disabled="cancelling"
            @click="showCancel = false"
          >
            先不要
          </button>
          <button
            type="button"
            class="button primary"
            :disabled="cancelling"
            @click="cancel"
          >
            {{ cancelling ? "取消中…" : "確定取消" }}
          </button>
        </div>
      </BaseModal>
    </div>
  </section>
</template>

<style scoped>
/* 步驟之間的連接線 */
.step:not(:first-child)::before {
  content: "";
  position: absolute;
  top: 16px;
  right: 50%;
  width: 100%;
  height: 2px;
  background: #e2dacd;
}
.step-done:not(:first-child)::before,
.step-current:not(:first-child)::before,
.step-failed:not(:first-child)::before {
  background: var(--orange);
}
.dot {
  background: #fffdf7;
  border: 1.5px solid #e2dacd;
  color: #a9a294;
}
.step-done .dot {
  background: var(--orange);
  border-color: var(--orange);
  color: #fff;
}
.step-current .dot {
  border-color: var(--orange);
  color: var(--orange);
}
.step-current {
  color: var(--orange);
  font-weight: 600;
}
.step-failed .dot {
  background: #9a958a;
  border-color: #9a958a;
  color: #fff;
}
.step-todo {
  color: #a9a294;
}
</style>
