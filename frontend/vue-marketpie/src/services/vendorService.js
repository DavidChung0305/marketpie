import { http } from "./http";

export const getMyStall = () => http("/api/vendor/stall");
export const updateStall = (data) =>
  http("/api/vendor/stall", { method: "PUT", body: data });
