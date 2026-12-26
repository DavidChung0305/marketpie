import { http } from "./http";

    /**
     * 取得前台首頁有效的跑馬燈公告
     * @returns {Promise<Array<{ id: number, content: string, targetType: string, targetPath: string|null }>>}
     */
    export function getActiveAnnouncements() {
      return http("/api/announcements/active");
    }