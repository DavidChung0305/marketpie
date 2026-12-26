// 分類在畫面上依群組分區顯示，順序和後端 Database/20261006_UpdateCategories.sql 一致
// 沒有群組的分類放在「其他」；之後新增的群組排在最後
export const GROUP_ORDER = [
  "文創手作",
  "美食餐飲",
  "小農特產",
  "古董二手",
  "體驗服務",
  "其他",
];

// [{ categoryId, categoryName, categoryGroup }] → [{ name, categories: [...] }]
export function groupCategories(categories) {
  const groups = new Map(GROUP_ORDER.map((name) => [name, []]));
  for (const c of categories) {
    const name = c.categoryGroup || "其他";
    if (!groups.has(name)) groups.set(name, []);
    groups.get(name).push(c);
  }
  return [...groups]
    .filter(([, list]) => list.length)
    .map(([name, list]) => ({ name, categories: list }));
}
