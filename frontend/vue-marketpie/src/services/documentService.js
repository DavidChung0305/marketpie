import { http } from "./http";

// 攤商自己的法規文件，後端從 Cookie 認人；回傳的檔案網址 fileUrl 由後端產生
export const getMyDocuments = () => http("/api/vendor/documents");

// 上傳或更新；只改字號或期限時可以不附檔案。回傳更新後的文件狀態
export function saveDocument(documentTypeId, { file, documentNo, expiryDate }) {
  const form = new FormData();
  if (file) form.append("file", file);
  if (documentNo) form.append("documentNo", documentNo);
  if (expiryDate) form.append("expiryDate", expiryDate);
  return http(`/api/vendor/documents/${documentTypeId}`, {
    method: "PUT",
    body: form,
  });
}

export const deleteDocument = (documentTypeId) =>
  http(`/api/vendor/documents/${documentTypeId}`, { method: "DELETE" });
