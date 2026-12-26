<script setup>
import { computed, ref, watch } from "vue";
import { formatDate } from "@/data/applyStatus";

// 一份法規文件：狀態、已上傳的內容、上傳／更新表單
// 「我的文件」和報名頁共用；不呼叫 API，由父層接 save / remove 事件
const props = defineProps({
  // 後端的 DocumentStatusDTO
  document: { type: Object, required: true },
  saving: { type: Boolean, default: false },
  // 後端 400 回傳的欄位錯誤，key 是 file、documentNo、expiryDate
  errors: { type: Object, default: () => ({}) },
  // 報名頁不提供刪除
  removable: { type: Boolean, default: false },
});
const emit = defineEmits(["save", "remove"]);

const STATUS = {
  uploaded: { label: "已上傳", class: "bg-[#e5e9da] text-[#6e795d]" },
  expired: { label: "已過期", class: "bg-[#f6e1d5] text-brand" },
  missing: { label: "未上傳", class: "bg-[#ebe8e2] text-[#9a958a]" },
};
const status = computed(() => STATUS[props.document.status]);
const hasFile = computed(() => !!props.document.fileUrl);

const editing = ref(false);
const form = ref({});
const localError = ref("");
function openEditor() {
  form.value = {
    file: null,
    documentNo: props.document.documentNo || "",
    expiryDate: props.document.expiryDate?.slice(0, 10) || "",
  };
  localError.value = "";
  editing.value = true;
}
// 存檔成功後父層會換成新的文件資料，這時關閉表單
watch(
  () => props.document,
  () => (editing.value = false),
);

// 有效期限不能早於今天；用本地日期，避免 toISOString 換成 UTC 少一天
const today = (() => {
  const d = new Date();
  const pad = (n) => String(n).padStart(2, "0");
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
})();

const FILE_TYPES = ["image/jpeg", "image/png", "image/webp", "application/pdf"];
function pickFile(event) {
  const [file] = event.target.files;
  localError.value = "";
  if (file && !FILE_TYPES.includes(file.type)) {
    localError.value = "只接受 JPG、PNG、WebP 或 PDF 檔案";
    event.target.value = "";
    form.value.file = null;
  } else if (file && file.size > 5 * 1024 * 1024) {
    localError.value = "檔案不可超過 5MB";
    event.target.value = "";
    form.value.file = null;
  } else {
    form.value.file = file || null;
  }
}

const valid = computed(
  () =>
    (form.value.file || hasFile.value) &&
    (!props.document.needNumber || form.value.documentNo.trim()) &&
    (!props.document.needExpiry ||
      (form.value.expiryDate && form.value.expiryDate >= today)),
);

function save() {
  if (!valid.value || props.saving) return;
  emit("save", {
    file: form.value.file,
    documentNo: form.value.documentNo.trim(),
    expiryDate: form.value.expiryDate,
  });
}
</script>

<template>
  <div class="rounded-lg border border-[#e2dacd] bg-[#fffdf7] p-5">
    <div class="flex flex-wrap items-center gap-2">
      <h3 class="m-0 text-[17px] font-semibold">{{ document.name }}</h3>
      <span
        class="rounded-[4px] px-2 py-0.5 text-[11px]"
        :class="
          document.isRequired
            ? 'bg-[#c86132] text-white'
            : 'border border-[#d8cdbd] text-[#8d8574]'
        "
        >{{ document.isRequired ? "必附" : "選附" }}</span
      >
      <span
        class="ml-auto rounded-full px-2.5 py-0.5 text-[12px]"
        :class="status.class"
        >{{ status.label }}</span
      >
    </div>
    <p
      v-if="document.description"
      class="mt-1.5 mb-0 text-[13px] text-[#8d8574]"
    >
      {{ document.description }}
    </p>
    <p
      v-if="document.categories.length"
      class="mt-1 mb-0 text-[12px] text-[#a9a294]"
    >
      需要的分類：{{ document.categories.join("、") }}
    </p>
    <p
      v-if="!document.isRequired && document.status !== 'uploaded'"
      class="mt-1 mb-0 text-[12px] text-[#a9a294]"
    >
      選附文件不上傳也能報名，但有些市集會要求。
    </p>

    <!-- 已上傳的內容 -->
    <dl
      v-if="hasFile"
      class="mt-4 mb-0 grid grid-cols-1 gap-x-6 gap-y-2 text-[14px] sm:grid-cols-3"
    >
      <div v-if="document.needNumber">
        <dt class="text-[12px] text-[#989382]">字號</dt>
        <dd class="m-0">{{ document.documentNo || "—" }}</dd>
      </div>
      <div v-if="document.needExpiry">
        <dt class="text-[12px] text-[#989382]">有效期限</dt>
        <dd
          class="m-0"
          :class="{ 'text-brand': document.status === 'expired' }"
        >
          {{ formatDate(document.expiryDate) || "—" }}
        </dd>
      </div>
      <div class="min-w-0">
        <dt class="text-[12px] text-[#989382]">
          檔案（{{ formatDate(document.uploadedTime) }} 上傳）
        </dt>
        <dd class="m-0 truncate">
          <a
            :href="document.fileUrl"
            target="_blank"
            rel="noopener"
            class="text-[var(--orange)] hover:underline"
          >
            {{
              document.fileName ||
              (document.fileType === "pdf" ? "查看 PDF" : "查看圖片")
            }}
          </a>
        </dd>
      </div>
    </dl>

    <!-- 上傳／更新表單：報名頁會把這個元件放在報名表的 <form> 裡，不能再用 <form>（巢狀表單會被瀏覽器忽略） -->
    <div v-if="editing" class="mt-4 border-t border-[#e2dacd] pt-4">
      <label class="form-label">
        檔案{{ hasFile ? "（不換檔案可以不選）" : "*" }}
        <input
          type="file"
          accept="image/jpeg,image/png,image/webp,application/pdf"
          @change="pickFile"
        />
        <span class="text-[11px] text-muted"
          >支援 JPG、PNG、WebP、PDF，不超過 5MB。</span
        >
        <span v-if="localError || errors.file" class="field-error">{{
          localError || errors.file[0]
        }}</span>
      </label>
      <div class="form-row">
        <label v-if="document.needNumber" class="form-label">
          字號*
          <input
            v-model="form.documentNo"
            class="form-field w-full"
            maxlength="50"
            @keydown.enter.prevent="save"
          />
          <span v-if="errors.documentNo" class="field-error">{{
            errors.documentNo[0]
          }}</span>
        </label>
        <label v-if="document.needExpiry" class="form-label">
          有效期限*
          <input
            v-model="form.expiryDate"
            type="date"
            :min="today"
            class="form-field w-full"
            @keydown.enter.prevent="save"
          />
          <span v-if="errors.expiryDate" class="field-error">{{
            errors.expiryDate[0]
          }}</span>
        </label>
      </div>
      <div class="flex gap-3">
        <button
          type="button"
          class="button primary"
          :disabled="!valid || saving"
          @click="save"
        >
          {{ saving ? "儲存中…" : "儲存" }}
        </button>
        <button
          type="button"
          class="button secondary"
          :disabled="saving"
          @click="editing = false"
        >
          取消
        </button>
      </div>
    </div>

    <div v-else class="mt-4 flex gap-3">
      <button type="button" class="button secondary" @click="openEditor">
        {{ hasFile ? "更新文件" : "上傳文件" }}
      </button>
      <button
        v-if="removable && hasFile"
        type="button"
        class="text-link text-muted"
        :disabled="saving"
        @click="emit('remove')"
      >
        刪除
      </button>
    </div>
  </div>
</template>

<style scoped>
.field-error {
  color: var(--orange);
  font-size: 11px;
  margin: 4px 0 0;
}
.button:disabled {
  opacity: 0.45;
  cursor: not-allowed;
  transform: none;
}
</style>
