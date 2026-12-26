<script setup>
import { computed, onMounted, ref } from "vue";
import { onBeforeRouteLeave } from "vue-router";
import Icon from "@/components/AppIcon.vue";
import ConfirmDialog from "@/components/ConfirmDialog.vue";
import { getCategories } from "@/services/categoryService";
import { groupCategories } from "@/data/categoryGroups";
import { useConfirm } from "@/composables/useConfirm";
import { useVendorStore } from "@/stores/vendor";
import { useUiStore } from "@/stores/ui";

const vendor = useVendorStore();
const { notify } = useUiStore();
const { dialog, confirm, answer } = useConfirm();

// 攤商註冊時後端就建立了攤位，所以只有編輯模式
const form = ref(null);
// 原始值：用來比對表單有沒有改過
const original = ref("");
const loadError = ref("");
const saving = ref(false);
const uploading = ref(0);
// 後端 400 回傳的欄位錯誤，key 例如 phone、products[0].price、photos[2]
const errors = ref({});

const vendorCategories = ref([]);
// 25 個分類依群組分區顯示
const categoryGroups = computed(() => groupCategories(vendorCategories.value));
async function loadCategories() {
  try {
    vendorCategories.value = await getCategories();
  } catch {
    notify("載入分類失敗，請重新整理頁面");
  }
}

// 新增的商品還沒有 id，用 key 當 v-for 的 key，送出前拿掉
let nextKey = 0;
function toForm(stall) {
  return {
    brand: stall.brand ?? "",
    owner: stall.owner ?? "",
    phone: stall.phone ?? "",
    description: stall.description ?? "",
    logo: stall.logo ?? "",
    categoryIds: [...(stall.categoryIds ?? [])],
    photos: [...(stall.photos ?? [])],
    products: (stall.products ?? []).map((p) => ({
      ...p,
      name: p.name ?? "",
      description: p.description ?? "",
      picture: p.picture ?? "",
      key: `p${p.id}`,
    })),
  };
}
function toPayload(data) {
  return {
    ...data,
    products: data.products.map(({ key, ...p }) => ({
      ...p,
      price: Number(p.price),
    })),
  };
}
function resetForm(stall) {
  form.value = toForm(stall);
  original.value = JSON.stringify(form.value);
}

onMounted(async () => {
  loadCategories();
  try {
    resetForm(await vendor.fetchStall({ force: true }));
  } catch (err) {
    // 401 由 http.js 導回首頁；403、404 顯示後端的訊息
    loadError.value =
      err.status === 401
        ? "請先登入"
        : [403, 404].includes(err.status)
          ? err.message
          : "載入失敗，請重新整理頁面";
  }
});

const dirty = computed(
  () => form.value && JSON.stringify(form.value) !== original.value,
);
const phoneInvalid = computed(
  () => form.value.phone !== "" && !/^09\d{8}$/.test(form.value.phone),
);
const priceValid = (price) =>
  Number.isInteger(Number(price)) && Number(price) >= 1 && price !== "";
const productsValid = computed(
  () =>
    form.value.products.length > 0 &&
    form.value.products.every(
      (p) =>
        p.name.trim() &&
        p.description.trim() &&
        priceValid(p.price) &&
        p.picture,
    ),
);
const valid = computed(
  () =>
    form.value.brand.trim().length >= 2 &&
    form.value.owner.trim() !== "" &&
    /^09\d{8}$/.test(form.value.phone) &&
    form.value.categoryIds.length > 0 &&
    form.value.description.trim() !== "" &&
    form.value.logo !== "" &&
    form.value.photos.length >= 3 &&
    productsValid.value,
);
const canSubmit = computed(
  () => valid.value && dirty.value && !saving.value && !uploading.value,
);

const fieldError = (key) => errors.value[key]?.[0];
// 畫面上有地方顯示的錯誤 key
const FIELD_KEY =
  /^(brand|owner|phone|description|logo|categoryIds|photos(\[\d+\])?|products(\[\d+\]\.(name|price|description|picture))?)$/;
// photos（張數不足）和 photos[2]（某張網址無效）都顯示在照片區下方
const photoErrors = computed(() => [
  ...new Set(
    Object.entries(errors.value)
      .filter(([key]) => key === "photos" || key.startsWith("photos["))
      .map(([, messages]) => messages[0]),
  ),
]);

const IMAGE_TYPES = ["image/jpeg", "image/png", "image/webp"];
async function upload(file) {
  if (!IMAGE_TYPES.includes(file.type))
    throw new Error("只能上傳 JPG、PNG 或 WebP 圖片");
  if (file.size > 5 * 1024 * 1024) throw new Error("圖片不可超過 5MB");
  uploading.value++;
  try {
    return await vendor.uploadImage(file);
  } catch (err) {
    throw new Error(err.data?.errors?.file?.[0] || "圖片上傳失敗，請稍後再試");
  } finally {
    uploading.value--;
  }
}
async function pickLogo(event) {
  const [file] = event.target.files;
  event.target.value = "";
  if (!file) return;
  try {
    form.value.logo = await upload(file);
  } catch (err) {
    notify(err.message);
  }
}
async function pickPhotos(event) {
  const files = [...event.target.files];
  event.target.value = "";
  const results = await Promise.allSettled(files.map(upload));
  form.value.photos.push(
    ...results.filter((r) => r.status === "fulfilled").map((r) => r.value),
  );
  const failed = results.find((r) => r.status === "rejected");
  if (failed) notify(failed.reason.message);
}
async function pickPicture(product, event) {
  const [file] = event.target.files;
  event.target.value = "";
  if (!file) return;
  try {
    product.picture = await upload(file);
  } catch (err) {
    notify(err.message);
  }
}
// 刪除後順序會變，photos[2]、products[0] 這類錯誤就對不上了，一起清掉
function removePhoto(i) {
  form.value.photos.splice(i, 1);
  errors.value = {};
}
function removeProduct(i) {
  form.value.products.splice(i, 1);
  errors.value = {};
}
function addProduct() {
  form.value.products.push({
    key: `new${++nextKey}`,
    name: "",
    price: "",
    description: "",
    picture: "",
  });
}

async function submit() {
  if (!valid.value) {
    notify("請先確認必填欄位皆已完整填寫。");
    return;
  }
  saving.value = true;
  errors.value = {};
  try {
    // 用後端回傳的資料重設表單（新商品會拿到 id）
    resetForm(await vendor.saveStall(toPayload(form.value)));
    notify("資料更新成功！");
  } catch (err) {
    if (err.status === 400 && err.data?.errors) {
      errors.value = err.data.errors;
      // 有欄位對不上（例如 $.products[0].price 這種 JSON 格式錯誤）就整頁提示後端的 title
      const unmatched = Object.keys(errors.value).some(
        (key) => !FIELD_KEY.test(key),
      );
      notify(unmatched ? err.message : "資料格式有誤，請檢查標示的欄位");
    } else if (err.status !== 401) {
      notify(
        [403, 404].includes(err.status) ? err.message : "系統忙碌，請稍後再試",
      );
    }
  } finally {
    saving.value = false;
  }
}
function discard() {
  form.value = JSON.parse(original.value);
  errors.value = {};
}

// 有未儲存的變更時，離開頁面前先確認
onBeforeRouteLeave(
  () =>
    !dirty.value ||
    confirm({
      title: "還有變更沒有儲存",
      message: "離開這個頁面，剛才修改的攤位資料不會保留。",
      confirmText: "不儲存，離開",
      cancelText: "留在這頁",
    }),
);
</script>

<template>
  <section class="m-6 max-w-5xl">
    <div class="flex items-start justify-between gap-4">
      <div>
        <h1 class="text-2xl lg:text-[28px] font-semibold">我的攤位</h1>
        <p class="mt-2 text-[14px] text-[#8d8574]">
          整理品牌資訊與商品，讓主辦與逛市集的人更認識你。
        </p>
      </div>
      <span
        v-if="form"
        class="shrink-0 rounded-full px-3 py-1 text-[13px]"
        :class="
          dirty ? 'bg-[#f3e8d8] text-[#8b684d]' : 'bg-[#edf1e7] text-[#626952]'
        "
        >{{ dirty ? "有未儲存的變更" : "已儲存" }}</span
      >
    </div>

    <!-- 資料完整的攤位會自動公開在特色品牌頁，先讓攤商知道 -->
    <p
      v-if="form"
      class="mt-4 mb-0 flex items-start gap-2.5 rounded-lg border border-[#e3d7c4] bg-[#f6f0e4] px-4 py-3 text-[13px] leading-[1.8] text-[#7a6a52]"
    >
      <Icon
        name="star"
        :size="16"
        class="mt-[3px] shrink-0 text-[var(--orange)]"
      />
      <span>
        品牌名稱、介紹、大頭照與至少 3 張攤位照片都填好後，你的品牌會公開在
        <RouterLink to="/brands" class="text-[var(--orange)] underline"
          >特色品牌</RouterLink
        >
        頁面（負責人、電話不會公開，商品不顯示價格）。
      </span>
    </p>

    <div
      v-if="loadError || !form"
      class="mt-6 py-10 px-5 text-center text-[#8d8574] text-[15px] bg-[#fffdf7] border border-dashed border-[#d8cdbd] rounded-lg"
    >
      {{ loadError || "攤位資料載入中…" }}
    </div>

    <form v-else class="mt-6 grid gap-6" @submit.prevent="submit">
      <!-- 基本資料 -->
      <fieldset class="vendor-card">
        <legend class="vendor-card-title">基本資料</legend>
        <div class="form-row">
          <label class="form-label"
            >品牌名稱*<input
              class="form-field w-full"
              v-model="form.brand"
              maxlength="60"
              placeholder="品牌名稱最少 2 個字"
            /><span v-if="fieldError('brand')" class="field-error">{{
              fieldError("brand")
            }}</span></label
          >
          <label class="form-label"
            >負責人姓名*<input
              class="form-field w-full"
              v-model="form.owner"
              maxlength="40"
            /><span v-if="fieldError('owner')" class="field-error">{{
              fieldError("owner")
            }}</span></label
          >
        </div>
        <div class="form-row">
          <label class="form-label"
            >聯絡電話*<input
              class="form-field w-full"
              :class="{ 'border-brand!': phoneInvalid }"
              v-model="form.phone"
              inputmode="numeric"
              maxlength="10"
              placeholder="0912345678"
            /><span v-if="phoneInvalid" class="field-error"
              >請輸入 09 開頭的 10 碼手機號碼（僅限數字）</span
            ><span v-else-if="fieldError('phone')" class="field-error">{{
              fieldError("phone")
            }}</span></label
          >
          <label class="form-label"
            >Email<input
              class="form-field w-full opacity-60"
              :value="vendor.stall?.email || ''"
              disabled
          /></label>
        </div>
        <div class="form-label">
          攤商分類*（可複選）
          <div v-for="group in categoryGroups" :key="group.name" class="mt-1">
            <p class="text-[11px] text-muted mt-0 mb-1.5">{{ group.name }}</p>
            <div class="flex flex-wrap gap-2">
              <label
                v-for="c in group.categories"
                :key="c.categoryId"
                class="category-chip"
                :class="{ active: form.categoryIds.includes(c.categoryId) }"
              >
                <input
                  class="sr-only"
                  type="checkbox"
                  :value="c.categoryId"
                  v-model="form.categoryIds"
                />{{ c.categoryName }}
              </label>
            </div>
          </div>
          <span v-if="fieldError('categoryIds')" class="field-error">{{
            fieldError("categoryIds")
          }}</span>
          <span class="text-[10px] text-muted"
            >食品、手工皂與保養品、寵物食品等分類需要附上法規文件，可在<RouterLink
              :to="{ name: 'vendor-documents' }"
              class="text-[var(--orange)]"
              >我的文件</RouterLink
            >查看與上傳。</span
          >
        </div>
        <label class="form-label mb-0"
          >品牌介紹*<textarea
            class="form-field w-full min-h-30 [resize:vertical]"
            v-model="form.description"
            maxlength="500"
            placeholder="請輸入品牌介紹、營業項目等資訊"
          ></textarea
          ><span class="text-[10px] text-muted text-right"
            >{{ form.description.length }} / 500</span
          ><span v-if="fieldError('description')" class="field-error">{{
            fieldError("description")
          }}</span>
        </label>
      </fieldset>

      <!-- 照片 -->
      <fieldset class="vendor-card">
        <legend class="vendor-card-title">照片</legend>
        <p class="text-[11px] mt-0 mb-2.5">攤商大頭照*</p>
        <label class="photo-slot rounded-full w-24 h-24">
          <img v-if="form.logo" :src="form.logo" alt="攤商大頭照預覽" />
          <span v-else>＋ 上傳</span>
          <input
            class="hidden"
            type="file"
            accept="image/jpeg,image/png,image/webp"
            @change="pickLogo"
          />
        </label>
        <p v-if="fieldError('logo')" class="field-error">
          {{ fieldError("logo") }}
        </p>
        <p class="text-[11px] mt-6 mb-2.5">
          攤位照片*（最少 3 張）<span
            class="ml-2"
            :class="form.photos.length < 3 ? 'text-brand' : 'text-muted'"
            >目前 {{ form.photos.length }} 張</span
          >
        </p>
        <div class="flex flex-wrap gap-3">
          <div
            v-for="(url, i) in form.photos"
            :key="i + url"
            class="relative w-32 h-24 mobile:w-[calc(50%_-_6px)]"
          >
            <img
              class="w-full h-full object-cover rounded-[5px]"
              :class="{ 'outline-2 outline-brand': fieldError(`photos[${i}]`) }"
              :src="url"
              :alt="'攤位照片 ' + (i + 1)"
              :title="fieldError(`photos[${i}]`)"
            />
            <button
              type="button"
              class="absolute top-1 right-1 bg-[#fffaf0ed] rounded-full p-1"
              aria-label="刪除照片"
              @click="removePhoto(i)"
            >
              <Icon name="close" :size="14" />
            </button>
          </div>
          <label class="photo-slot w-32 h-24 mobile:w-[calc(50%_-_6px)]">
            <span>＋ 新增照片</span>
            <input
              class="hidden"
              type="file"
              accept="image/jpeg,image/png,image/webp"
              multiple
              @change="pickPhotos"
            />
          </label>
        </div>
        <p v-for="message in photoErrors" :key="message" class="field-error">
          {{ message }}
        </p>
        <p class="text-[10px] text-muted mt-3 mb-0">
          支援 JPG、PNG、WebP，每張不超過 5MB。<span v-if="uploading"
            >圖片上傳中…</span
          >
        </p>
      </fieldset>

      <!-- 商品管理 -->
      <fieldset class="vendor-card">
        <legend class="vendor-card-title">商品管理*</legend>
        <div v-if="!form.products.length" class="record-empty mt-0">
          目前沒有商品，至少新增一項商品。
        </div>
        <p v-if="fieldError('products')" class="field-error">
          {{ fieldError("products") }}
        </p>
        <div
          v-for="(p, i) in form.products"
          :key="p.key"
          class="bg-[#f7f3ea] rounded-[5px] p-4 mb-3 flex gap-4 mobile:flex-col"
        >
          <div>
            <label class="photo-slot w-24 h-24 rounded-[5px] bg-[#fffdf8]">
              <img v-if="p.picture" :src="p.picture" alt="商品圖片預覽" />
              <span v-else>＋ 商品圖片*</span>
              <input
                class="hidden"
                type="file"
                accept="image/jpeg,image/png,image/webp"
                @change="pickPicture(p, $event)"
              />
            </label>
            <p
              v-if="fieldError(`products[${i}].picture`)"
              class="field-error w-24"
            >
              {{ fieldError(`products[${i}].picture`) }}
            </p>
          </div>
          <div class="flex-1 min-w-0">
            <div class="form-row">
              <label class="form-label"
                >名稱*<input
                  class="form-field w-full"
                  v-model="p.name"
                  maxlength="50"
                /><span
                  v-if="fieldError(`products[${i}].name`)"
                  class="field-error"
                  >{{ fieldError(`products[${i}].name`) }}</span
                ></label
              >
              <label class="form-label max-w-40 mobile:max-w-none"
                >價格*<input
                  class="form-field w-full"
                  v-model="p.price"
                  type="number"
                  min="1"
                  step="1"
                  placeholder="元"
                /><span
                  v-if="fieldError(`products[${i}].price`)"
                  class="field-error"
                  >{{ fieldError(`products[${i}].price`) }}</span
                ></label
              >
            </div>
            <label class="form-label"
              >商品說明*<textarea
                class="form-field w-full min-h-17.5 [resize:vertical]"
                v-model="p.description"
                maxlength="500"
              ></textarea
              ><span
                v-if="fieldError(`products[${i}].description`)"
                class="field-error"
                >{{ fieldError(`products[${i}].description`) }}</span
              >
            </label>
            <button
              type="button"
              class="text-link text-muted"
              @click="removeProduct(i)"
            >
              刪除這項商品
            </button>
          </div>
        </div>
        <button type="button" class="button secondary" @click="addProduct">
          ＋ 新增商品
        </button>
      </fieldset>

      <div class="text-center">
        <div class="flex justify-center gap-3">
          <button
            type="button"
            class="button secondary"
            :disabled="!dirty || saving"
            @click="discard"
          >
            取消變更
          </button>
          <button
            type="submit"
            class="button primary min-w-50"
            :disabled="!canSubmit"
          >
            {{ saving ? "儲存中…" : "儲存變更" }}
            <Icon name="arrow" :size="18" />
          </button>
        </div>
        <p class="demo-note">
          <template v-if="!valid"
            >無法儲存？請先確認必填欄位皆已完整填寫：至少選 1
            個分類、攤位照片至少 3 張、至少 1
            項商品，且商品的圖片、名稱、說明和價格（正整數）都要填寫。</template
          >
          <template v-else-if="!dirty">目前沒有變更。</template>
        </p>
      </div>
    </form>

    <ConfirmDialog :dialog="dialog" @answer="answer" />
  </section>
</template>

<style scoped>
/* 卡片樣式和主辦後台一致 */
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
  font-size: 10px;
  margin: 4px 0 0;
}

.category-chip {
  border: 1px solid #ddd3c2;
  background: #fffef9;
  border-radius: 999px;
  padding: 6px 12px;
  font-size: 11px;
  color: #5d6152;
  cursor: pointer;
}

.category-chip:hover,
.category-chip:has(:focus-visible) {
  border-color: var(--orange);
}

.category-chip.active {
  border-color: var(--orange);
  background: var(--orange);
  color: #fff;
}

.photo-slot {
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: hidden;
  border: 1px dashed #cdbfa9;
  background: #f7f3ea;
  color: #8b8374;
  font-size: 11px;
  cursor: pointer;
}

.photo-slot:hover {
  border-color: var(--orange);
  color: var(--orange);
}

.photo-slot img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.button:disabled {
  opacity: 0.45;
  cursor: not-allowed;
  transform: none;
}

@media (max-width: 640px) {
  .vendor-card {
    padding: 18px 16px;
  }
}
</style>
