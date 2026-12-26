import { http } from "./http";

// 攤商自己的市集報名，後端從 Cookie 認人
export const getMyApplications = () => http("/api/applications");
export const getApplication = (id) => http(`/api/applications/${id}`);

// 報名頁資料：市集摘要、可選分類與應附文件、能否報名與原因
export const getApplyForm = (marketId) =>
  http(`/api/applications/form/${marketId}`);

// 欄位錯誤回 400；報名條件不符回 409（message 是原因，data.code 是原因代碼）
export const createApplication = (data) =>
  http("/api/applications", { method: "POST", body: data });

// 只有待審核可以取消
export const cancelApplication = (id) =>
  http(`/api/applications/${id}`, { method: "DELETE" });
