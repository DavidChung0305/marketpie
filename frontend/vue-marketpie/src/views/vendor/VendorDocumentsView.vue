<script setup>
import { computed, onMounted, ref } from "vue";
import { storeToRefs } from "pinia";
import ConfirmDialog from "@/components/ConfirmDialog.vue";
import DocumentItem from "@/components/DocumentItem.vue";
import { useConfirm } from "@/composables/useConfirm";
import { useVendorStore } from "@/stores/vendor";
import { useUiStore } from "@/stores/ui";

const vendor = useVendorStore();
const { documents } = storeToRefs(vendor);
const { notify } = useUiStore();

const loaded = ref(false);
const loadError = ref("");
// 正在儲存的文件、各文件的欄位錯誤，key 是 documentTypeId
const saving = ref(null);
const errors = ref({});

// 應附哪些文件跟著攤位分類變，每次進頁面都重抓
onMounted(async () => {
  try {
    await vendor.fetchDocuments();
  } catch (err) {
    // 401 由 http.js 導向登入頁
    if (err.status !== 401)
      loadError.value = [403, 404].includes(err.status)
        ? err.message
        : "載入失敗，請重新整理頁面";
  } finally {
    loaded.value = true;
  }
});

// 必附的排前面
const sorted = computed(() =>
  [...documents.value].sort((a, b) => b.isRequired - a.isRequired),
);
const missingRequired = computed(() =>
  documents.value.filter((d) => d.isRequired && d.status !== "uploaded"),
);

async function save(doc, data) {
  saving.value = doc.documentTypeId;
  errors.value = { ...errors.value, [doc.documentTypeId]: {} };
  try {
    await vendor.saveDocument(doc.documentTypeId, data);
    notify(`${doc.name}已儲存`);
  } catch (err) {
    if (err.status === 400 && err.data?.errors)
      errors.value = { ...errors.value, [doc.documentTypeId]: err.data.errors };
    else if (err.status !== 401)
      notify(err.status === 404 ? err.message : "儲存失敗，請稍後再試");
  } finally {
    saving.value = null;
  }
}

const { dialog, confirm, answer } = useConfirm();
async function remove(doc) {
  const ok = await confirm({
    title: `確定要刪除「${doc.name}」？`,
    message: "刪除後，報名需要這份文件的分類前要重新上傳。",
    confirmText: "確定刪除",
    cancelText: "先不要",
  });
  if (!ok) return;
  saving.value = doc.documentTypeId;
  try {
    await vendor.deleteDocument(doc.documentTypeId);
    notify(`${doc.name}已刪除`);
  } catch (err) {
    if (err.status !== 401)
      notify(err.status === 404 ? err.message : "刪除失敗，請稍後再試");
  } finally {
    saving.value = null;
  }
}
</script>

<template>
  <section class="m-6 max-w-5xl">
    <h1 class="text-[24px] lg:text-[28px] font-semibold">我的文件</h1>
    <p class="mt-2 text-[14px] text-[#8d8574]">
      依你在「我的攤位」選的分類，列出報名市集需要附的法規文件。上傳一次，所有市集通用；檔案只有你和你報名市集的主辦方看得到。
    </p>

    <div
      v-if="!loaded || loadError || !documents.length"
      class="mt-6 py-10 px-5 text-center text-[#8d8574] text-[15px] bg-[#fffdf7] border border-dashed border-[#d8cdbd] rounded-lg"
    >
      <template v-if="!loaded">文件資料載入中…</template>
      <template v-else-if="loadError">{{ loadError }}</template>
      <template v-else>
        你目前的攤位分類不需要附文件。
        <RouterLink class="text-[var(--orange)]" :to="{ name: 'profile' }"
          >到我的攤位修改分類 →</RouterLink
        >
      </template>
    </div>

    <template v-else>
      <div
        v-if="missingRequired.length"
        class="mt-6 rounded-lg border border-[#ecd3cc] bg-[#f8e7e3] p-4 text-[14px] text-[#a94f3d]"
      >
        還缺 {{ missingRequired.length }} 份必附文件（{{
          missingRequired.map((d) => d.name).join("、")
        }}）， 報名需要這些文件的分類前請先上傳。
      </div>
      <div class="mt-6 grid gap-4">
        <DocumentItem
          v-for="doc in sorted"
          :key="doc.documentTypeId"
          :document="doc"
          :saving="saving === doc.documentTypeId"
          :errors="errors[doc.documentTypeId]"
          removable
          @save="save(doc, $event)"
          @remove="remove(doc)"
        />
      </div>
    </template>

    <ConfirmDialog :dialog="dialog" @answer="answer" />
  </section>
</template>
