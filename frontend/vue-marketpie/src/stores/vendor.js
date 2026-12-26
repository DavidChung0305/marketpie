import { ref } from "vue";
import { defineStore } from "pinia";
import * as vendorService from "@/services/vendorService";
import * as applyService from "@/services/applyService";
import * as documentService from "@/services/documentService";
import * as calendarService from "@/services/calendarService";
import { uploadImage as upload } from "@/services/uploadService";

export const useVendorStore = defineStore("vendor", () => {
  const stall = ref(null);
  const loaded = ref(false);
  const loading = ref(false);
  // 我的申請：審核狀態由主辦在後台修改，每次進頁面都重抓
  const applications = ref([]);
  const applicationsLoading = ref(false);
  // 我的文件：應附哪些文件跟著攤位分類變，每次進頁面都重抓
  const documents = ref([]);

  // Sidebar 和頁面可能同時要攤位資料，共用同一個進行中的請求
  let pending = null;

  // 攤商註冊時後端就會建立攤位，所以 404 也是錯誤，直接往上丟
  async function fetchStall({ force = false } = {}) {
    if (loaded.value && !force) return stall.value;
    if (pending && !force) return pending;
    loading.value = true;
    pending = vendorService
      .getMyStall()
      .then((data) => {
        stall.value = data;
        loaded.value = true;
        return data;
      })
      .finally(() => {
        loading.value = false;
        pending = null;
      });
    return pending;
  }

  // 用後端回傳的資料更新，不用表單的值
  async function saveStall(data) {
    stall.value = await vendorService.updateStall(data);
    loaded.value = true;
    return stall.value;
  }

  // 攤位圖片（大頭照、攤位照片、商品圖片）：先上傳，表單只存回傳的網址
  async function uploadImage(file) {
    const { url } = await upload(file);
    return url;
  }

  async function fetchApplications() {
    applicationsLoading.value = true;
    try {
      applications.value = await applyService.getMyApplications();
    } finally {
      applicationsLoading.value = false;
    }
    return applications.value;
  }

  // 404 = 找不到或不是自己的報名，回傳 null 讓頁面顯示找不到
  async function fetchApplication(id) {
    try {
      return await applyService.getApplication(id);
    } catch (err) {
      if (err.status === 404) return null;
      throw err;
    }
  }

  // 報名頁資料：攤位分類、文件、名額都可能變，每次都重抓，不放在 store
  // 404 = 找不到市集或市集不公開，回傳 null 讓頁面顯示找不到
  async function fetchApplyForm(marketId) {
    try {
      return await applyService.getApplyForm(marketId);
    } catch (err) {
      if (err.status === 404) return null;
      throw err;
    }
  }

  // 回傳新增的報名；我的申請列表下次進頁面會重抓
  function submitApplication(data) {
    return applyService.createApplication(data);
  }

  async function cancelApplication(id) {
    await applyService.cancelApplication(id);
    applications.value = applications.value.filter((a) => a.id !== id);
  }

  async function fetchDocuments() {
    documents.value = await documentService.getMyDocuments();
    return documents.value;
  }

  // 用後端回傳的文件狀態更新清單；報名頁上傳時清單可能還沒載入，就只回傳結果
  async function saveDocument(documentTypeId, data) {
    const saved = await documentService.saveDocument(documentTypeId, data);
    const i = documents.value.findIndex(
      (d) => d.documentTypeId === documentTypeId,
    );
    if (i >= 0) documents.value[i] = saved;
    return saved;
  }

  // 刪除後重抓：這份文件如果目前分類不需要，就會從清單消失
  async function deleteDocument(documentTypeId) {
    await documentService.deleteDocument(documentTypeId);
    return fetchDocuments();
  }

  // 行事曆與公告：只在「行事曆與公告」頁用，不放在 store，每次重抓
  const fetchCalendar = (range) => calendarService.getMyCalendar(range);
  const saveEvent = (id, data) =>
    id ? calendarService.updateEvent(id, data) : calendarService.createEvent(data);
  const deleteEvent = (id) => calendarService.deleteEvent(id);
  const cancelCalendarItem = (data) => calendarService.cancelCalendarItem(data);
  const fetchAnnouncements = (query) => calendarService.getMyAnnouncements(query);
  const createAnnouncement = (data) => calendarService.createAnnouncement(data);
  const deleteAnnouncement = (id) => calendarService.deleteAnnouncement(id);

  function $reset() {
    stall.value = null;
    loaded.value = false;
    applications.value = [];
    documents.value = [];
  }

  return {
    stall,
    loaded,
    loading,
    applications,
    applicationsLoading,
    fetchStall,
    saveStall,
    uploadImage,
    fetchApplications,
    fetchApplication,
    fetchApplyForm,
    submitApplication,
    cancelApplication,
    documents,
    fetchDocuments,
    saveDocument,
    deleteDocument,
    fetchCalendar,
    saveEvent,
    deleteEvent,
    cancelCalendarItem,
    fetchAnnouncements,
    createAnnouncement,
    deleteAnnouncement,
    $reset,
  };
});
