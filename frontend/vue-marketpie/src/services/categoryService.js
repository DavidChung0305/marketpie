import { http } from "./http";

export const getCategories = () => http("/api/CategoryApi/GetCategories");
