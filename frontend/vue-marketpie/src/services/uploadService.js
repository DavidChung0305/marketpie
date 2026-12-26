import { http } from "./http";

//攤商圖片上傳
// 回傳 { url }，表單只存這個網址
export function uploadImage(file) {
  const form = new FormData();
  form.append("file", file);
  return http("/api/uploads/images", { method: "POST", body: form });
}

// 主辦方圖片上傳
export function uploadOrganizerImage(file) {
  const form = new FormData();
  form.append("file", file);

  return http("/api/organizer/uploads/images", {
    method: "POST",
    body: form,
  });
}
