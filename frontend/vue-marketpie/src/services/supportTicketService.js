import { http } from "./http";

//取得歷史紀錄
export const getMyTickets = () => http("/api/support-tickets");

//送出新客服案件
export const createTicket = (data) =>
  http("/api/support-tickets", { method: "POST", body: data });
