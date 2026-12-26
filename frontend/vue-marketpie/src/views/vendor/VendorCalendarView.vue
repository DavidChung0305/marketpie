<script setup>
import { computed, onMounted, ref } from "vue";
import Icon from "@/components/AppIcon.vue";
import BaseModal from "@/components/BaseModal.vue";
import ConfirmDialog from "@/components/ConfirmDialog.vue";
import { useConfirm } from "@/composables/useConfirm";
import { CITIES } from "@/data/cities";
import {
  WEEKDAYS,
  dateKey,
  formatDays,
  formatPlace,
  formatTime,
  mergeMarketDays,
  monthCells,
  todayKey,
} from "@/data/calendar";
import { formatDateTime, toDateValue } from "@/utils/dateUtils";
import { useVendorStore } from "@/stores/vendor";
import { useUiStore } from "@/stores/ui";

const vendor = useVendorStore();
const { notify } = useUiStore();
const today = todayKey();

// ── 行事曆（一次查一個月） ────────────────────────────
const now = new Date();
const year = ref(now.getFullYear());
const month = ref(now.getMonth()); // 0～11
const items = ref([]);
const calendarLoaded = ref(false);
const calendarError = ref("");

const monthLabel = computed(() => `${year.value} 年 ${month.value + 1} 月`);
const cells = computed(() => monthCells(year.value, month.value));

async function loadCalendar() {
  calendarError.value = "";
  const from = new Date(year.value, month.value, 1);
  const to = new Date(year.value, month.value + 1, 0);
  try {
    items.value = await vendor.fetchCalendar({
      from: toDateValue(from),
      to: toDateValue(to),
    });
  } catch (err) {
    if (err.status !== 401) calendarError.value = "行事曆載入失敗，請重新整理頁面";
  } finally {
    calendarLoaded.value = true;
  }
}

function changeMonth(step) {
  const next = new Date(year.value, month.value + step, 1);
  year.value = next.getFullYear();
  month.value = next.getMonth();
  loadCalendar();
}

// 月曆格子上的行程（一天可能有好幾筆）
const itemsByDay = computed(() => {
  const map = {};
  for (const item of items.value) (map[dateKey(item.date)] ??= []).push(item);
  return map;
});

// 下方清單：平台市集合併成一場
const entries = computed(() => mergeMarketDays(items.value));

// 還沒過去、也還沒宣布不出攤，才能改或宣布不出攤
const isActive = (entry) => !entry.isCancelled && dateKey(entry.endDate) >= today;

// ── 新增／修改自填行程 ────────────────────────────────
const emptyForm = (date = today) => ({
  title: "",
  eventDate: date,
  startTime: "10:00",
  endTime: "17:00",
  city: "",
  district: "",
  address: "",
  note: "",
});
const showEventForm = ref(false);
const editingId = ref(null);
const eventForm = ref(emptyForm());
const eventErrors = ref({});
const savingEvent = ref(false);

function openNewEvent(date) {
  editingId.value = null;
  eventForm.value = emptyForm(date && date >= today ? date : today);
  eventErrors.value = {};
  showEventForm.value = true;
}

function openEditEvent(entry) {
  editingId.value = entry.id;
  eventForm.value = {
    title: entry.title,
    eventDate: dateKey(entry.date),
    startTime: entry.startTime,
    endTime: entry.endTime,
    city: entry.city ?? "",
    district: entry.district ?? "",
    address: entry.address ?? "",
    note: entry.note ?? "",
  };
  eventErrors.value = {};
  showEventForm.value = true;
}

// 前端先檢查必填與時間先後，後端會再檢查一次
function validateEvent(form) {
  const errors = {};
  if (!form.title.trim()) errors.title = "請輸入行程名稱";
  if (!form.eventDate) errors.eventDate = "請選擇日期";
  else if (form.eventDate < today) errors.eventDate = "日期不能早於今天";
  if (!form.startTime) errors.startTime = "請輸入開始時間";
  if (!form.endTime) errors.endTime = "請輸入結束時間";
  else if (form.startTime && form.endTime <= form.startTime)
    errors.endTime = "結束時間要晚於開始時間";
  if (!form.city) errors.city = "請選擇縣市";
  return errors;
}

async function saveEvent() {
  eventErrors.value = validateEvent(eventForm.value);
  if (Object.keys(eventErrors.value).length) return;

  savingEvent.value = true;
  try {
    await vendor.saveEvent(editingId.value, eventForm.value);
    notify(
      editingId.value
        ? "行程已更新"
        : "已新增行程，追蹤你的會員會收到通知",
    );
    showEventForm.value = false;
    loadCalendar();
  } catch (err) {
    if (err.status === 400 && err.data?.errors)
      eventErrors.value = Object.fromEntries(
        Object.entries(err.data.errors).map(([k, v]) => [k, v[0]]),
      );
    else if (err.status !== 401)
      notify([404, 409].includes(err.status) ? err.message : "儲存失敗，請稍後再試");
  } finally {
    savingEvent.value = false;
  }
}

// 刪除行程、公告前的確認視窗
const { dialog, confirm, answer } = useConfirm();

async function deleteEvent(entry) {
  // 還沒過去、也還沒宣布不出攤的行程，刪除時後端會通知追蹤者行程取消
  const notifies = isActive(entry);
  const ok = await confirm({
    title: `確定要刪除「${entry.title}」？`,
    message: notifies
      ? "刪除後無法復原。追蹤你的會員會收到「取消了出攤行程」的通知。"
      : "刪除後無法復原。",
    confirmText: "確定刪除",
    cancelText: "先不要",
  });
  if (!ok) return;
  try {
    await vendor.deleteEvent(entry.id);
    notify(notifies ? "行程已刪除，已通知追蹤你的會員" : "行程已刪除");
    loadCalendar();
  } catch (err) {
    if (err.status !== 401)
      notify([404, 409].includes(err.status) ? err.message : "刪除失敗，請稍後再試");
  }
}

// ── 臨時不出攤 ────────────────────────────────────────
const cancelTarget = ref(null);
const cancelReason = ref("");
const cancelError = ref("");
const cancelling = ref(false);

function openCancel(entry) {
  cancelTarget.value = entry;
  cancelReason.value = "";
  cancelError.value = "";
}

async function confirmCancel() {
  if (!cancelReason.value.trim()) {
    cancelError.value = "請輸入不出攤的原因";
    return;
  }
  cancelling.value = true;
  try {
    await vendor.cancelCalendarItem({
      source: cancelTarget.value.source,
      id: cancelTarget.value.id,
      reason: cancelReason.value.trim(),
    });
    notify("已通知追蹤你的會員");
    cancelTarget.value = null;
    loadCalendar();
  } catch (err) {
    if (err.status === 400 && err.data?.errors?.reason)
      cancelError.value = err.data.errors.reason[0];
    else if (err.status !== 401)
      cancelError.value = [404, 409].includes(err.status)
        ? err.message
        : "送出失敗，請稍後再試";
  } finally {
    cancelling.value = false;
  }
}

// ── 公告 ──────────────────────────────────────────────
const ANNOUNCEMENT_PAGE_SIZE = 10;
const announcements = ref([]);
const announcementTotal = ref(0);
const announcementPage = ref(1);
const announcementError = ref("");
const announcementForm = ref({ title: "", content: "" });
const announcementErrors = ref({});
const posting = ref(false);

async function loadAnnouncements(page = 1) {
  announcementError.value = "";
  try {
    const data = await vendor.fetchAnnouncements({
      page,
      pageSize: ANNOUNCEMENT_PAGE_SIZE,
    });
    announcements.value =
      page === 1 ? data.items : [...announcements.value, ...data.items];
    announcementTotal.value = data.totalCount;
    announcementPage.value = page;
  } catch (err) {
    if (err.status !== 401) announcementError.value = "公告載入失敗，請重新整理頁面";
  }
}

async function postAnnouncement() {
  const form = announcementForm.value;
  const errors = {};
  if (!form.title.trim()) errors.title = "請輸入公告標題";
  if (!form.content.trim()) errors.content = "請輸入公告內容";
  announcementErrors.value = errors;
  if (Object.keys(errors).length) return;

  posting.value = true;
  try {
    await vendor.createAnnouncement(form);
    notify("公告已發布，追蹤你的會員會收到通知");
    announcementForm.value = { title: "", content: "" };
    loadAnnouncements();
  } catch (err) {
    if (err.status === 400 && err.data?.errors)
      announcementErrors.value = Object.fromEntries(
        Object.entries(err.data.errors).map(([k, v]) => [k, v[0]]),
      );
    else if (err.status !== 401) notify("發布失敗，請稍後再試");
  } finally {
    posting.value = false;
  }
}

async function deleteAnnouncement(a) {
  const ok = await confirm({
    title: `確定要刪除公告「${a.title}」？`,
    message: "公告會從你的品牌頁移除，追蹤者小鈴鐺裡的這則通知也會一併收回。",
    confirmText: "確定刪除",
    cancelText: "先不要",
  });
  if (!ok) return;
  try {
    await vendor.deleteAnnouncement(a.announcementId);
    notify("公告已刪除");
    loadAnnouncements();
  } catch (err) {
    if (err.status !== 401)
      notify(err.status === 404 ? err.message : "刪除失敗，請稍後再試");
  }
}

onMounted(() => {
  loadCalendar();
  loadAnnouncements();
});
</script>

<template>
  <section class="m-6 max-w-5xl">
    <div class="flex items-start justify-between gap-4 flex-wrap">
      <div>
        <h1 class="text-[24px] lg:text-[28px] font-semibold">行事曆與公告</h1>
        <p class="mt-2 text-[14px] text-[#8d8574] max-w-[640px]">
          讓逛市集的人知道你會出現在哪裡。報名通過且已付款的市集會自動列入；在平台外出攤可以自己新增。新增行程、發公告、臨時不出攤時，追蹤你的會員都會收到通知，也會顯示在你的品牌頁。
        </p>
      </div>
      <button type="button" class="button primary" @click="openNewEvent()">
        新增行程
      </button>
    </div>

    <!-- 月曆 -->
    <div class="vendor-card mt-6">
      <div class="flex items-center justify-between mb-4">
        <button
          type="button"
          class="month-nav"
          aria-label="上個月"
          @click="changeMonth(-1)"
        >
          ‹
        </button>
        <h2 class="text-[18px] font-semibold m-0">{{ monthLabel }}</h2>
        <button
          type="button"
          class="month-nav"
          aria-label="下個月"
          @click="changeMonth(1)"
        >
          ›
        </button>
      </div>
      <div class="grid grid-cols-7 text-center text-[11px] text-[#9a9181] mb-1">
        <span v-for="w in WEEKDAYS" :key="w">{{ w }}</span>
      </div>
      <div class="grid grid-cols-7 gap-1">
        <template v-for="(cell, i) in cells" :key="i">
          <span v-if="!cell" class="day-cell empty"></span>
          <button
            v-else
            type="button"
            class="day-cell"
            :class="{ today: cell.key === today, past: cell.key < today }"
            :disabled="cell.key < today"
            :aria-label="`${cell.key} 新增行程`"
            @click="openNewEvent(cell.key)"
          >
            <span class="day-number">{{ cell.day }}</span>
            <span
              v-for="item in itemsByDay[cell.key]"
              :key="item.source + item.id"
              class="day-chip"
              :class="[item.source, { cancelled: item.isCancelled }]"
              :title="item.title"
              >{{ item.title }}</span
            >
          </button>
        </template>
      </div>
      <p class="mt-3 mb-0 text-[11px] text-[#9a9181] flex gap-4 flex-wrap">
        <span><i class="legend market"></i>平台市集</span>
        <span><i class="legend event"></i>自填行程</span>
        <span><i class="legend cancelled"></i>臨時不出攤</span>
        <span>點日期可以直接新增那天的行程</span>
      </p>
    </div>

    <!-- 這個月的行程 -->
    <h2 class="text-[18px] font-semibold mt-8 mb-3">{{ monthLabel }}的行程</h2>
    <div
      v-if="!calendarLoaded || calendarError || !entries.length"
      class="empty-box"
    >
      <template v-if="!calendarLoaded">行事曆載入中…</template>
      <template v-else-if="calendarError">{{ calendarError }}</template>
      <template v-else>這個月還沒有行程。</template>
    </div>
    <ul v-else class="m-0 p-0 list-none grid gap-3">
      <li
        v-for="entry in entries"
        :key="entry.source + entry.id"
        class="entry"
        :class="{ cancelled: entry.isCancelled }"
      >
        <div class="min-w-0 flex-1">
          <p class="m-0 text-[12px] text-[#9a9181] flex flex-wrap gap-x-3 gap-y-1">
            <span class="text-brand font-semibold">{{
              formatDays(entry.startDate, entry.endDate)
            }}</span>
            <span v-if="formatTime(entry)">{{ formatTime(entry) }}</span>
            <span class="badge" :class="entry.source">{{
              entry.source === "market" ? "平台市集" : "自填行程"
            }}</span>
            <span v-if="entry.boothNumber" class="badge booth"
              >攤位 {{ entry.boothNumber }}</span
            >
            <span v-if="entry.isCancelled" class="badge cancelled"
              >臨時不出攤</span
            >
          </p>
          <p class="m-0 mt-1 text-[15px] font-semibold entry-title">
            <RouterLink
              v-if="entry.source === 'market'"
              :to="'/market/' + entry.id"
              class="hover:text-brand"
              >{{ entry.title }}</RouterLink
            >
            <template v-else>{{ entry.title }}</template>
          </p>
          <p
            v-if="formatPlace(entry)"
            class="m-0 mt-1 text-[12px] text-[#8d8574] flex items-center gap-1"
          >
            <Icon name="pin" :size="13" />{{ formatPlace(entry) }}
          </p>
          <p v-if="entry.note" class="m-0 mt-1 text-[12px] text-[#6f6b5d]">
            {{ entry.note }}
          </p>
          <p v-if="entry.isCancelled" class="m-0 mt-1 text-[12px] text-[#a94f3d]">
            原因：{{ entry.cancelReason }}
          </p>
        </div>
        <div class="flex gap-2 shrink-0 flex-wrap justify-end">
          <template v-if="isActive(entry)">
            <button
              v-if="entry.source === 'event'"
              type="button"
              class="small-button"
              @click="openEditEvent(entry)"
            >
              編輯
            </button>
            <button
              type="button"
              class="small-button warn"
              @click="openCancel(entry)"
            >
              臨時不出攤
            </button>
          </template>
          <button
            v-if="entry.source === 'event'"
            type="button"
            class="small-button"
            @click="deleteEvent(entry)"
          >
            刪除
          </button>
        </div>
      </li>
    </ul>

    <!-- 公告 -->
    <h2 class="text-[18px] font-semibold mt-10 mb-3">公告</h2>
    <form class="vendor-card" @submit.prevent="postAnnouncement">
      <label class="form-label"
        >標題*<input
          v-model="announcementForm.title"
          class="form-field w-full"
          maxlength="50"
          placeholder="例如：秋季新品上市"
        /><span v-if="announcementErrors.title" class="field-error">{{
          announcementErrors.title
        }}</span></label
      >
      <label class="form-label"
        >內容*<textarea
          v-model="announcementForm.content"
          class="form-field w-full min-h-28"
          maxlength="500"
          placeholder="想讓追蹤你的會員知道的事，最多 500 字"
        ></textarea
        ><span class="text-[10px] text-[#9a9181] self-end"
          >{{ announcementForm.content.length }} / 500</span
        ><span v-if="announcementErrors.content" class="field-error">{{
          announcementErrors.content
        }}</span></label
      >
      <div class="flex justify-end">
        <button type="submit" class="button primary" :disabled="posting">
          {{ posting ? "發布中…" : "發布公告" }}
        </button>
      </div>
    </form>

    <p v-if="announcementError" class="empty-box mt-4">{{ announcementError }}</p>
    <ul v-else-if="announcements.length" class="m-0 mt-4 p-0 list-none grid gap-3">
      <li v-for="a in announcements" :key="a.announcementId" class="entry">
        <div class="min-w-0 flex-1">
          <p class="m-0 text-[11px] text-[#9a9181]">
            {{ formatDateTime(a.createdTime).slice(0, 16) }}
          </p>
          <p class="m-0 mt-1 text-[15px] font-semibold">{{ a.title }}</p>
          <p class="m-0 mt-1 text-[13px] text-[#6f6b5d] whitespace-pre-line">
            {{ a.content }}
          </p>
        </div>
        <button
          type="button"
          class="small-button shrink-0"
          @click="deleteAnnouncement(a)"
        >
          刪除
        </button>
      </li>
    </ul>
    <p v-else class="empty-box mt-4">還沒有發布過公告。</p>
    <div
      v-if="announcements.length < announcementTotal"
      class="mt-4 text-center"
    >
      <button
        type="button"
        class="button secondary"
        @click="loadAnnouncements(announcementPage + 1)"
      >
        載入更多公告
      </button>
    </div>

    <!-- 新增／修改行程 -->
    <BaseModal :show="showEventForm" @close="!savingEvent && (showEventForm = false)">
      <h2 class="text-[22px] font-semibold">
        {{ editingId ? "修改行程" : "新增行程" }}
      </h2>
      <p class="mt-2 mb-5 text-[13px] text-[#8d8574]">
        {{
          editingId
            ? "修改不會重新通知追蹤者。"
            : "平台外的出攤地點，例如其他市集或固定街角。新增後會通知追蹤你的會員。"
        }}
      </p>
      <form @submit.prevent="saveEvent">
        <label class="form-label"
          >行程名稱*<input
            v-model="eventForm.title"
            class="form-field w-full"
            maxlength="50"
            placeholder="例如：信義區週末快閃"
          /><span v-if="eventErrors.title" class="field-error">{{
            eventErrors.title
          }}</span></label
        >
        <div class="form-row">
          <label class="form-label"
            >日期*<input
              v-model="eventForm.eventDate"
              type="date"
              :min="today"
              class="form-field w-full"
            /><span v-if="eventErrors.eventDate" class="field-error">{{
              eventErrors.eventDate
            }}</span></label
          >
          <label class="form-label"
            >開始*<input
              v-model="eventForm.startTime"
              type="time"
              class="form-field w-full"
            /><span v-if="eventErrors.startTime" class="field-error">{{
              eventErrors.startTime
            }}</span></label
          >
          <label class="form-label"
            >結束*<input
              v-model="eventForm.endTime"
              type="time"
              class="form-field w-full"
            /><span v-if="eventErrors.endTime" class="field-error">{{
              eventErrors.endTime
            }}</span></label
          >
        </div>
        <div class="form-row">
          <label class="form-label"
            >縣市*<select v-model="eventForm.city" class="form-field w-full">
              <option value="" disabled>請選擇</option>
              <option v-for="c in CITIES" :key="c" :value="c">{{ c }}</option>
            </select
            ><span v-if="eventErrors.city" class="field-error">{{
              eventErrors.city
            }}</span></label
          >
          <label class="form-label"
            >鄉鎮市區<input
              v-model="eventForm.district"
              class="form-field w-full"
              maxlength="10"
              placeholder="例如：信義區"
          /></label>
        </div>
        <label class="form-label"
          >地點<input
            v-model="eventForm.address"
            class="form-field w-full"
            maxlength="100"
            placeholder="路名、門牌或地標"
          /><span v-if="eventErrors.address" class="field-error">{{
            eventErrors.address
          }}</span></label
        >
        <label class="form-label"
          >說明<textarea
            v-model="eventForm.note"
            class="form-field w-full min-h-20"
            maxlength="200"
            placeholder="例如：這次會帶新品"
          ></textarea
          ><span v-if="eventErrors.note" class="field-error">{{
            eventErrors.note
          }}</span></label
        >
        <div class="mt-2 flex justify-end gap-3">
          <button
            type="button"
            class="button secondary"
            :disabled="savingEvent"
            @click="showEventForm = false"
          >
            取消
          </button>
          <button type="submit" class="button primary" :disabled="savingEvent">
            {{ savingEvent ? "儲存中…" : editingId ? "儲存" : "新增並通知" }}
          </button>
        </div>
      </form>
    </BaseModal>

    <!-- 臨時不出攤 -->
    <BaseModal :show="!!cancelTarget" @close="!cancelling && (cancelTarget = null)">
      <template v-if="cancelTarget">
        <h2 class="text-[22px] font-semibold">確定這場不出攤？</h2>
        <p class="mt-3 text-[14px] text-[#6b675f]">
          「{{ cancelTarget.title }}」{{
            formatDays(cancelTarget.startDate, cancelTarget.endDate)
          }}
          會標示為臨時不出攤，並通知追蹤你的會員<template
            v-if="cancelTarget.source === 'market'"
            >與收藏這場市集的會員</template
          >。送出後不能撤回。
        </p>
        <p
          v-if="cancelTarget.source === 'market'"
          class="mt-2 text-[12px] text-[#8d8574]"
        >
          這只會通知逛市集的人，不會取消報名或退費；需要時請另外聯絡主辦方。
        </p>
        <label class="form-label mt-4"
          >原因*<input
            v-model="cancelReason"
            class="form-field w-full"
            maxlength="100"
            placeholder="例如：颱風停辦、身體不適"
          /><span v-if="cancelError" class="field-error">{{
            cancelError
          }}</span></label
        >
        <div class="mt-2 flex justify-end gap-3">
          <button
            type="button"
            class="button secondary"
            :disabled="cancelling"
            @click="cancelTarget = null"
          >
            先不要
          </button>
          <button
            type="button"
            class="button primary"
            :disabled="cancelling"
            @click="confirmCancel"
          >
            {{ cancelling ? "送出中…" : "確定並通知" }}
          </button>
        </div>
      </template>
    </BaseModal>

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
@media (max-width: 640px) {
  .vendor-card {
    padding: 16px 12px;
  }
}
.field-error {
  color: var(--orange);
  font-size: 10px;
  margin: 4px 0 0;
}
.month-nav {
  width: 34px;
  height: 34px;
  border-radius: 999px;
  border: 1px solid #e2dacd;
  background: #fffef9;
  font-size: 20px;
  line-height: 1;
  color: #6f6b5d;
}
.month-nav:hover {
  border-color: var(--orange);
  color: var(--orange);
}
.day-cell {
  min-height: 78px;
  min-width: 0;
  display: flex;
  flex-direction: column;
  gap: 2px;
  align-items: stretch;
  text-align: left;
  padding: 4px;
  border-radius: 6px;
  border: 1px solid #efe8db;
  background: #fffef9;
  overflow: hidden;
}
.day-cell.empty {
  border-color: transparent;
  background: transparent;
}
button.day-cell:not(:disabled):hover {
  border-color: var(--orange);
}
.day-cell.past {
  background: #f7f3ea;
  cursor: default;
}
.day-cell.today .day-number {
  background: var(--orange);
  color: #fff;
}
.day-number {
  align-self: flex-start;
  min-width: 20px;
  height: 20px;
  padding: 0 4px;
  border-radius: 999px;
  font-size: 11px;
  line-height: 20px;
  text-align: center;
  color: #6f6b5d;
}
.day-chip {
  display: block;
  font-size: 10px;
  line-height: 1.5;
  padding: 0 4px;
  border-radius: 3px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}
.day-chip.market,
.legend.market {
  background: #f3e3d4;
  color: #a2552c;
}
.day-chip.event,
.legend.event {
  background: #e5e9da;
  color: #5c6b48;
}
.day-chip.cancelled,
.legend.cancelled {
  background: #eee9e1;
  color: #9a9181;
  text-decoration: line-through;
}
.legend {
  display: inline-block;
  width: 10px;
  height: 10px;
  border-radius: 2px;
  margin-right: 5px;
  vertical-align: -1px;
}
/* 手機上月曆格子太小，只顯示色塊 */
@media (max-width: 640px) {
  .day-cell {
    min-height: 52px;
  }
  .day-chip {
    font-size: 0;
    height: 5px;
    padding: 0;
  }
}
.empty-box {
  padding: 28px 20px;
  text-align: center;
  color: #8d8574;
  font-size: 14px;
  background: #fffdf7;
  border: 1px dashed #d8cdbd;
  border-radius: 8px;
  margin: 0;
}
.entry {
  display: flex;
  gap: 16px;
  align-items: flex-start;
  padding: 16px 18px;
  background: #fffdf7;
  border: 1px solid #e2dacd;
  border-radius: 8px;
}
@media (max-width: 640px) {
  .entry {
    flex-direction: column;
    gap: 10px;
  }
}
.entry.cancelled .entry-title {
  text-decoration: line-through;
  color: #9a9181;
}
.badge {
  border-radius: 3px;
  font-size: 10px;
  padding: 1px 7px;
}
.badge.market {
  background: #f3e3d4;
  color: #a2552c;
}
.badge.event,
.badge.booth {
  background: #e5e9da;
  color: #5c6b48;
}
.badge.cancelled {
  background: #f8e7e3;
  color: #a94f3d;
}
.small-button {
  border: 1px solid #ddd3c2;
  background: #fffef9;
  border-radius: 4px;
  padding: 5px 12px;
  font-size: 12px;
  color: #5d6152;
}
.small-button:hover {
  border-color: var(--orange);
  color: var(--orange);
}
.small-button.warn {
  border-color: #ecd3cc;
  color: #a94f3d;
}
</style>
