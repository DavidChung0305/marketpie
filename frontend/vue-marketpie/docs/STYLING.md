# 樣式維護

使用 Tailwind CSS 4.3.3 Play CDN。所有調整都在 `vue-marketpie` 內進行。

## 修改位置

| 需求 | 修改位置 |
| --- | --- |
| 品牌色、文字色、字型 | `src/assets/styles/theme.css` 的 `@theme` |
| 全站按鈕、表單欄位、卡片網格、紀錄列表 | `theme.css` 的共用 `@utility` |
| 單一頁面的間距、排版、尺寸 | 該頁 Vue 模板的 Tailwind class |
| 所有內頁標題橫幅 | `src/components/PageBanner.vue` |
| 攤商／主辦方後台外框與側邊選單 | `src/layouts/VendorLayout.vue`、`OrganizerLayout.vue`，`src/components/VendorSidebar.vue`、`OrganizerSidebar.vue` |
| 導覽與頁尾的品牌標誌 | `src/components/AppBrand.vue` |
| 市集卡片 | `src/components/MarketCard.vue` |
| 表單流程與彈窗 | `src/components/AppModal.vue` |
| 全站基礎樣式、焦點框、減少動態效果 | `src/assets/styles/main.css` |
| 圖片類別與跨頁共用互動 | `src/assets/styles/components.css` |
| 特殊裝飾或複雜狀態選擇器 | 所屬元件的 `<style scoped>` |

不要為了縮短單一模板，就把所有局部 class 包成新的全站工具類別。共用 `@utility` 用於確實重複、需要一起調整的設計，例如 `button`、`form-field`、`form-label`、`card-grid`。

```vue
<PageBanner
  eyebrow="EXPLORE"
  title="探索市集"
  description="找到下一個週末提案。"
  sun
/>

<label class="form-label">
  聯絡人姓名
  <input class="form-field w-full" required />
</label>
```

## 響應式排版

保留原設計的斷點，包含邊界值。`compact`、`tablet`、`mobile` 都是「此寬度以下」，與 Tailwind 預設 `md:` 的方向不同。

| 前綴 | 生效條件 |
| --- | --- |
| 無前綴 | 基本樣式 |
| `wide:` | 寬度 ≥ 1450px |
| `compact:` | 寬度 ≤ 1100px |
| `tablet:` | 寬度 ≤ 850px |
| `mobile:` | 寬度 ≤ 640px |

例如 `grid grid-cols-3 tablet:grid-cols-2 mobile:grid-cols-1`，代表一般三欄、平板兩欄、手機一欄。修改共用斷點時，要一起確認首頁與內頁。

## CSS 與 CDN 的邊界

- `theme.css` 透過 `?raw` 讀取，只交給 CDN 編譯器處理。不要直接當作一般 CSS import，Vite 沒有安裝 Tailwind 插件。
- `theme.css` 只匯入 Tailwind 的 theme 和 utilities，刻意不載入 Preflight，以保留原本的標題、表單及清單預設行為。
- `main.css` 的基礎設定放在 `base` layer，模板 utilities 可以覆寫。品牌值集中於 `@theme`，原有 CSS 變數只是相容別名。
- 少量未分層的共用／scoped CSS 用於特殊狀態，優先於 utilities。修改同一屬性時，先檢查是否存在這些規則。
- Vue 的動態 Tailwind class 請使用完整字串，例如 `saved ? 'text-brand' : 'text-muted'`，方便未來改為建置時產生 CSS。既有 `photo-*` 是 `components.css` 明確定義的圖片類別。
- `main.js` 固定 CDN 版本，並避免熱更新時重複載入編譯器。升版時應重新執行瀏覽器測試。

## 語意 class 與驗證

部分語意 class（例如 `modal`、`modal-close`、`heart-button`）是焦點控制的定位依據；它們可以和 Tailwind 工具類別並存。若改名，需同步更新相依程式。

修改完成後執行 `npm run build`，再實際用瀏覽器開啟頁面確認。建置只檢查 Vue 和資源路徑，CDN 實際產生的樣式要在瀏覽器裡看。（`npm run test:browser` 指向的 `tests/check-browser.mjs` 目前不在 repo 裡。）
