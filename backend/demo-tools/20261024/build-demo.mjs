import fs from 'node:fs';
import path from 'node:path';
import assert from 'node:assert/strict';
import { fileURLToPath } from 'node:url';

const root = process.cwd();
const work = path.dirname(fileURLToPath(import.meta.url));
const original = JSON.parse(fs.readFileSync(path.join(work, 'before.normalized.json'), 'utf8'));
// Assigned once through dbo.SeqMarketNo, then reused across rehearsal resets.
// Never derive a business number from MarketID or manufacture a demo prefix.
const marketNumbers = JSON.parse(fs.readFileSync(path.join(work, 'market-numbers.json'), 'utf8'));
assert.equal(marketNumbers.Database, 'marketpiedb');
const reservedNumbers = Object.values(marketNumbers.Numbers);
assert(reservedNumbers.every(n => /^MKT[0-9]{8}$/.test(n) && Number(n.slice(3)) > 0), 'Invalid reserved MarketNo.');
assert.equal(new Set(reservedNumbers).size, reservedNumbers.length, 'Duplicate reserved MarketNo.');
const asOf = process.argv[2] || new Date().toLocaleDateString('en-CA', { timeZone: 'Asia/Taipei' });
assert(asOf >= '2026-10-24' && asOf <= '2026-11-04', 'This rehearsal baseline is for October 24 through November 4, 2026.');
const stamp = (d, time = '00:00:00') => `${d}T${time}`;
const day = (d, n) => new Date(Date.parse(d + 'T00:00:00Z') + n * 86400000).toISOString().slice(0, 10);
const today = new Date().toLocaleDateString('en-CA', { timeZone: 'Asia/Taipei' });
const current = asOf === today ? new Date(Date.now() + 8 * 3600000).toISOString().slice(0, 19) : stamp(asOf, '08:00:00');
const protectedTables = ['Categories', 'DocumentTypes', 'Permissions', 'RolePermissions', 'Roles'];
const data = Object.fromEntries(Object.keys(original).filter(k => !protectedTables.includes(k) && k !== 'Accounts').map(k => [k, []]));
const clone = x => JSON.parse(JSON.stringify(x));
const find = (table, key, id) => clone(original[table].find(x => x[key] === id));
const add = (table, row) => { data[table].push(row); return row; };
const docRoot = path.join(root, 'prjMarketPie', 'App_Data', 'vendor-documents');
const assetRoot = path.join(root, 'prjMarketPie', 'wwwroot');
const assetWrites = [];
const vendorIDs = [7, 9, 10, 11, 12, 13, 14];
const organizerIDs = [8, 9, 10, 11];
const vendorDefs = {
  7: ['棉花熊插畫工作室', '以柔和色彩描繪旅行與日常，提供插畫明信片、貼紙及紙品。紙品採少量印製，歡迎現場挑選喜歡的圖案。', [10]],
  9: ['浪花咖啡', '以現磨咖啡陪伴週末散步，提供美式、拿鐵與手沖單品。歡迎自備杯，品嚐不同產區的風味。', [2]],
  10: ['木木手作', '以帆布、陶器與小型植栽打造日常用品。重視材質與耐用性，現場分享作品保養及植栽照護方式。', [13, 14, 23]],
  11: ['日和甜點室', '以當季水果製作草莓大福與手作甜點，少量備料、當日供應。現場提供保存方式與過敏原說明。', [1]],
  12: ['山霧手沖', '專注咖啡豆烘焙與現場沖煮，提供美式咖啡與鮮奶拿鐵。以清楚的風味介紹陪你找到喜歡的咖啡。', [2]],
  13: ['月石飾物', '以天然石與金屬配件製作手鍊及飾物，依材質搭配色彩。提供尺寸調整、材質說明與日常保養建議。', [9]],
  14: ['紙上散步', '從動物與日常小事發想插畫紙品，提供水豚主題貼紙與明信片。希望讓手帳與每一封問候多一點溫度。', [10]],
};
const orgDescriptions = {
  8: '以散步、手作與生活美感為主題，策劃適合親友相聚的週末市集，協助小型品牌與在地生活交流。',
  9: '關注友善環境、地方飲食與職人手藝，透過清楚的招募規範與活動安排，讓品牌安心參與。',
  10: '從街區故事出發，集合紙品、選物與生活器物品牌，讓市集成為認識城市文化的入口。',
  11: '以親切的交流空間與原創品牌為核心，籌備小型生活市集，讓第一次出攤也能從容開始。',
};
for (const id of organizerIDs) {
  const r = find('Organizers', 'OrganizerID', id);
  Object.assign(r, { Description: orgDescriptions[id], Email: `organizer${id}@example.com`, OrganizerWeb: null, TaxID: null });
  add('Organizers', r);
}
for (const id of vendorIDs) {
  const r = find('Vendors', 'VendorID', id);
  const [name, description, categories] = vendorDefs[id];
  const contactNames = { 7: '陳予安', 9: '林子恆', 10: '陳柏言', 11: '林映彤', 12: '許承霖', 13: '吳美雅', 14: '周以晴' };
  Object.assign(r, { VendorName: name, ContactName: contactNames[id], ContactPhone: `090000${String(id).padStart(4, '0')}`, Description: description, Email: `brand${id}@example.com`, VendorWeb: null, TaxID: null, CategoryID: categories[0] });
  add('Vendors', r);
  categories.forEach(CategoryID => add('VendorCategories', { VendorID: id, CategoryID, CreatedTime: r.CreatedTime }));
  original.VendorImages.filter(x => x.VendorID === id).forEach(x => add('VendorImages', { ...clone(x), CreatedTime: r.CreatedTime }));
}
for (const s of original.Staffs) {
  add('Staffs', { ...s, StaffName: ({ 1: '平台管理員', 2: '營運管理員', 3: '客服專員' })[s.StaffID] || s.StaffName });
}
const memberNames = { 1: ['陳小美', '小美的市集日常'], 2: ['林柏傑', '阿傑'], 3: ['吳庭安', '週末散步'], 4: ['林以安', '以安'] };
for (const m of original.Members) add('Members', { ...m, Name: memberNames[m.MemberID][0], NickName: memberNames[m.MemberID][1], ProfileImage: null });
data.CategoryRequiredDocuments = clone(original.CategoryRequiredDocuments);
const accountIDs = [...new Set(['Staffs', 'Organizers', 'Vendors', 'Members'].flatMap(t => data[t].map(x => x.AccountID)))].sort((a, b) => a - b);
add('AccountSuspensions', { SuspensionID: 2001, AccountID: 31, StaffID: 1, Reason: '經客服確認重複提交不當訊息，暫停使用至申訴完成。', StartTime: stamp('2026-10-22', '10:00:00'), EndTime: stamp('2026-11-08', '23:59:59'), IsActive: true, CreatedTime: stamp('2026-10-22', '10:00:00') });

// Use the original product pictures, with coherent names, prices and descriptions.
const productDefs = [
  [23, 7, '海邊散步插畫明信片', 60, '棉花熊旅行系列紙品，適合收藏、寄送與裝飾手帳。'],
  [11, 9, '經典美式咖啡', 90, '現磨義式濃縮搭配熱水，保留乾淨的咖啡香氣。'],
  [12, 9, '卡布奇諾', 120, '義式濃縮與鮮奶、綿密奶泡搭配，現點現做。'],
  [13, 9, '奶蓋咖啡', 130, '冷萃咖啡搭配微鹹奶蓋，含乳製品，請依個人飲食需求選購。'],
  [14, 10, '手作帆布提袋', 380, '厚實帆布製作的日常提袋，可收納書本與隨身用品。'],
  [15, 10, '黃金葛桌上盆栽', 280, '適合室內明亮散射光，附簡明照護說明。'],
  [16, 10, '陶製小獸擺飾', 680, '手作陶器，表面紋理與釉色各有差異，適合作為桌上裝飾。'],
  [17, 11, '草莓大福', 80, '新鮮草莓搭配柔軟麻糬，當日製作；建議冷藏並於當日食用。'],
  [18, 12, '鮮奶拿鐵', 110, '濃縮咖啡與鮮奶調製，口感滑順，含乳製品。'],
  [19, 12, '山霧美式咖啡', 80, '現場沖煮的經典黑咖啡，可選冰飲或熱飲。'],
  [20, 13, '天然石配色手鍊', 480, '依不同天然石搭配色彩，可現場調整尺寸並提供保養說明。'],
  [21, 14, '水豚日常插畫貼紙', 50, '以水豚為主角的紙品設計，適合手帳、卡片與禮物包裝。'],
];
for (const [id, vendor, name, price, description] of productDefs) {
  const r = find('VendorProducts', 'ProductID', id);
  Object.assign(r, { VendorID: vendor, ProductName: name, UnitPrice: price, ProductDescription: description, CreatedTime: data.Vendors.find(v => v.VendorID === vendor).CreatedTime });
  add('VendorProducts', r);
}

function pdf(lines) {
  const esc = s => s.replaceAll('\\', '\\\\').replaceAll('(', '\\(').replaceAll(')', '\\)');
  const content = 'BT /F1 16 Tf 55 760 Td ' + lines.map((s, i) => (i ? '0 -32 Td ' : '') + '(' + esc(s) + ') Tj').join('\n') + '\nET';
  const objects = [
    '<< /Type /Catalog /Pages 2 0 R >>',
    '<< /Type /Pages /Kids [3 0 R] /Count 1 >>',
    '<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>',
    '<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>',
    `<< /Length ${Buffer.byteLength(content)} >>\nstream\n${content}\nendstream`,
  ];
  let body = '%PDF-1.4\n'; const offsets = [0];
  objects.forEach((s, i) => { offsets.push(Buffer.byteLength(body)); body += `${i + 1} 0 obj\n${s}\nendobj\n`; });
  const xref = Buffer.byteLength(body);
  body += `xref\n0 ${objects.length + 1}\n0000000000 65535 f \n` + offsets.slice(1).map(n => `${String(n).padStart(10, '0')} 00000 n \n`).join('');
  return Buffer.from(body + `trailer\n<< /Size ${objects.length + 1} /Root 1 0 R >>\nstartxref\n${xref}\n%%EOF\n`);
}
for (const id of [9, 11, 12]) {
  const filename = 'demo-food-registration.pdf';
  assetWrites.push({ path: path.join(docRoot, String(id), filename), bytes: pdf(['MARKETPIE DEMONSTRATION DOCUMENT', 'DEMO SAMPLE - NOT A VALID CERTIFICATE', 'For classroom presentation and rehearsal only.', `Vendor reference: ${id}`, `Sample registration number: DEMO-FOOD-${id}`, 'No real government approval or registration is represented.']) });
  add('VendorDocuments', { VendorDocumentID: 2000 + id, VendorID: id, DocumentType: '食品業者登錄', DocumentName: '食品業者登錄_展示範本.pdf', DocumentPicture: `${id}/${filename}`, ExpiryDate: null, VerificationStatus: 0, StaffID: null, CreatedTime: stamp('2026-10-20', '08:00:00'), DocumentTypeID: 1, DocumentNo: `DEMO-FOOD-${id}` });
}

const posters = Object.fromEntries(original.Markets.filter(m => m.MarketID >= 1038).map(m => [m.MarketID, m.PosterUrl]));
const marketDefs = [
  [1038, 8, '秋日河岸散步市集', '2026-11-14', '2026-11-15', '2026-10-19', '2026-11-10', 1, 3, 600, 12, [1, 2, 9, 10, 13, 14, 23], 1038, '臺北市', '大同區', '大稻埕河岸活動區', '沿著河岸散步，帶一杯手沖咖啡，認識甜點、陶器、插畫與手作飾物的溫暖。歡迎自備杯與購物袋。'],
  [1039, 8, '冬日紙感插畫市集', '2026-11-28', '2026-11-29', '2026-10-24', '2026-11-20', 0, 0, 550, 12, [9, 10, 13, 14], 1039, '臺北市', '中正區', '華山文創園區戶外廣場', '以紙張觸感與原創故事為主題，集合插畫、紙品與小型手作品牌。挑選一張明信片，寄給惦記的人。'],
  [1040, 8, '暖冬花草禮物市集', '2026-12-26', '2026-12-26', '2026-10-20', '2026-12-19', 1, 3, 750, 24, [1, 9, 10, 11, 13, 14, 23], 1040, '高雄市', '鹽埕區', '駁二藝術特區戶外廣場', '以花草、紙品與手作禮物為歲末留下溫柔記憶，集合植栽、香氛與陶器品牌，鼓勵使用可重複利用的包裝。'],
  [1041, 8, '歲末老派收藏市集', '2026-12-19', '2026-12-19', '2026-10-20', '2026-10-22', 1, 3, 700, 20, [2, 9, 10, 13, 20, 21], 1041, '臺南市', '中西區', '海安路街區活動廣場', '從咖啡、插畫到有故事的生活器物，透過慢慢挑選與品牌交流，發現老派生活的細節。'],
  [1042, 8, '小農豐收餐桌市集', '2026-12-12', '2026-12-13', '2026-10-24', '2026-12-05', 0, 4, 500, 24, [1, 2, 17, 18, 23], 1042, '臺中市', '西區', '草悟道周邊活動廣場', '從產地到餐桌，認識當季蔬果與小農加工品，透過試吃及交流了解每一份食材的故事。'],
  [1043, 9, '森光週末手作聚', '2026-11-21', '2026-11-22', '2026-10-24', '2026-11-14', 0, 1, 650, 16, [1, 2, 9, 10, 13, 14], 1038, '臺中市', '西區', '審計新村周邊活動區', '邀請甜點、咖啡與手作品牌共度輕鬆週末，讓每件作品背後的故事有機會被聽見。'],
  [1044, 9, '森光綠意生活節', '2026-11-28', '2026-11-29', '2026-10-24', '2026-11-20', 0, 2, 650, 16, [9, 10, 13, 14, 23], 1040, '新竹市', '東區', '城市綠地活動廣場', '結合植栽、生活器物與插畫紙品，以綠意與手作打造可停留、可交流的城市角落。'],
  [1045, 10, '巷口咖啡與手作小聚', '2026-11-21', '2026-11-21', '2026-10-20', '2026-11-12', 1, 3, 900, 3, [1, 2, 9], 1038, '臺南市', '中西區', '巷口文化工作室前庭', '三個精選品牌的小型聚會，提供咖啡、甜點與天然石飾物，邀請大家近距離認識品牌。'],
  [1046, 10, '巷口紙品與選物日', '2026-12-05', '2026-12-06', '2026-11-06', '2026-11-28', 1, 3, 600, 12, [9, 10, 13, 14], 1039, '臺南市', '中西區', '文化街區戶外廣場', '以紙品、器物與手作為主題，邀請喜歡慢生活的朋友一起逛逛；品牌招募將於十一月六日開放。'],
  [1047, 8, '秋日品牌交流日', '2026-10-23', '2026-10-23', '2026-10-20', '2026-10-21', 3, 3, 500, 12, [1, 2, 9, 10, 13, 14], 1038, '臺北市', '大同區', '迪化街交流廣場', '已圓滿結束的品牌交流活動。咖啡、甜點與手作品牌分享創作歷程，留下熱鬧而溫暖的週末回憶。'],
  [1048, 9, '森光秋日交流會', '2026-11-28', '2026-11-28', '2026-10-20', '2026-11-20', 2, 3, 550, 12, [2, 10, 13, 14], 1042, '臺中市', '西區', '森光合作空間', '原訂舉行的品牌交流會因場地整修暫停辦理，已通知參與品牌並處理相關退款。'],
  [1049, 10, '巷口冬日選物會', '2026-12-06', '2026-12-06', '2026-10-20', '2026-11-28', 4, 3, 600, 12, [1, 9, 10, 13], 1041, '臺南市', '中西區', '巷口合作活動空間', '因場地使用確認未完成，由平台暫停公開活動資訊，已通知報名品牌並處理退款。'],
];
const categoriesByMarket = {};
assert.deepEqual(Object.keys(marketNumbers.Numbers).map(Number).sort((a, b) => a - b), marketDefs.map(m => m[0]).sort((a, b) => a - b), 'Market number reservation does not match the demo markets.');
for (const [id, org, name, start, end, appStart, appEnd, status, review, fee, limit, cats, poster, city, district, address, description] of marketDefs) {
  const created = stamp('2026-10-19', '23:00:00');
  const submitted = review === 0 ? null : stamp('2026-10-19', '23:10:00');
  let reviewed = [2, 3, 4].includes(review) ? stamp('2026-10-19', '23:20:00') : null;
  if (review === 2) reviewed = current;
  categoriesByMarket[id] = cats;
  const days = Math.round((Date.parse(end) - Date.parse(start)) / 86400000) + 1;
  const r = add('Markets', { MarketID: id, MarketNo: marketNumbers.Numbers[id], OrganizerID: org, MarketName: name, Description: description, PosterUrl: posters[poster], ContactEmail: `organizer${org}@example.com`, StartDate: stamp(start), EndDate: stamp(end), ApplicationStartDate: stamp(appStart), ApplicationEndDate: stamp(appEnd), City: city, District: district, Address: address, Status: status, ReviewStatus: review, ReviewNote: review === 2 ? '請補充雨天備案及各攤位用電配置，完成後可於期限內重新送審。' : review === 4 ? '申請場地與送審附件所列場地不一致，無法完成場地使用確認；本次刊登額度已歸還。' : status === 4 ? '場地使用確認未完成，平台暫停公開並通知已報名品牌。' : null, ReviewedTime: reviewed, ReviewedBy: reviewed ? 1 : null, BoothFee: fee, BoothLimit: limit, RecruitmentRequirements: `限本場招募類別；商品需具明確來源與品牌介紹。\n餐飲攤商請依報名分類提供有效文件，現場標示成分及過敏原。\n每攤 3 × 3 公尺，提供一桌二椅；用電需求請事先申報，禁止明火。\n活動開始前一小時進場，結束後一小時內撤場；自行分類帶走垃圾。\n攤位費為整場${days === 1 ? '一日' : '兩日'}費用。遇天候因素由主辦方通知調整。`, BoothLayoutUrl: `/uploads/demo/market-${id}-booths.svg`, SubmittedTime: submitted, CreatedTime: created, UpdatedTime: reviewed || created, BoothWidth: 3, BoothDepth: 3, CorrectionDeadline: review === 2 ? stamp(day(asOf, 7), '08:00:00') : null, BoothAssignmentStartedAt: null, BoothAssignmentPublishedAt: null });
  const originalMarket = original.Markets.find(m => m.MarketID === id);
  if (originalMarket) assert.equal(r.MarketNo, originalMarket.MarketNo, 'An original MarketNo must be preserved.');
  cats.forEach(CategoryID => add('MarketCategories', { MarketID: id, CategoryID }));
  for (let n = 0; n < days; n++) add('MarketSchedules', { MarketScheduleID: 5000 + data.MarketSchedules.length + 1, MarketID: id, ScheduleDate: day(start, n), StartTime: '11:00:00', EndTime: '18:00:00' });
  for (let n = 0; n < limit; n++) add('MarketBooths', { MarketBoothID: 5000 + data.MarketBooths.length + 1, MarketID: id, BoothNumber: `${n < Math.ceil(limit / 2) ? 'A' : 'B'}${String(n % Math.ceil(limit / 2) + 1).padStart(2, '0')}`, VendorApplicationID: null });
  add('MarketImages', { MarketImageID: 5000 + data.MarketImages.length + 1, MarketID: id, ImageUrl: posters[poster], SortOrder: 1, CreatedTime: created });
  const boxes = data.MarketBooths.filter(b => b.MarketID === id).map((b, n) => {
    const x = 50 + (n % Math.ceil(limit / 2)) * 120;
    const y = n < Math.ceil(limit / 2) ? 210 : 460;
    return `<rect x="${x}" y="${y}" width="104" height="130" rx="8" fill="#d7e5d8"/><text x="${x + 52}" y="${y + 58}" text-anchor="middle" font-size="24">${b.BoothNumber}</text><text x="${x + 52}" y="${y + 95}" text-anchor="middle" font-size="17">3 × 3 m</text>`;
  }).join('');
  const width = Math.max(1000, 100 + Math.ceil(limit / 2) * 120);
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="780" viewBox="0 0 ${width} 780"><rect width="100%" height="100%" fill="#f7f3e8"/><g font-family="Microsoft JhengHei, sans-serif" fill="#254d46"><text x="50" y="70" font-size="36">${name}</text><text x="50" y="118" font-size="24">攤位配置圖 · 共 ${limit} 攤 · 每攤 3 × 3 公尺</text><text x="50" y="162" font-size="18">A、B 兩列面向中央通道；服務台與休憩區不計入攤數</text>${boxes}<text x="50" y="410" font-size="27">入口 →　中央通道 4 m，請保持暢通　→ 出口</text><rect x="50" y="640" width="380" height="70" rx="8" fill="#e3e8e3"/><text x="75" y="685" font-size="22">服務台 · 急救聯絡點</text><text x="480" y="685" font-size="22">休憩區 · 飲水點 · 垃圾分類</text><text x="50" y="750" font-size="17">虛構場地示意，非實地丈量圖。攤位指派以主辦方公布結果為準。</text></g></svg>`;
  assetWrites.push({ path: path.join(assetRoot, 'uploads', 'demo', `market-${id}-booths.svg`), bytes: Buffer.from(svg) });
}
for (const m of data.Markets.filter(m => m.ReviewStatus === 2)) m.CorrectionDeadline = stamp(day(asOf, 7), current.slice(11));
const markets = Object.fromEntries(data.Markets.map(m => [m.MarketID, m]));

data.ListingPlans = clone(original.ListingPlans.filter(p => p.ListingPlanID <= 4));
data.ListingPlans.find(p => p.ListingPlanID === 4).Description = '已停止販售的年度刊登方案，保留作方案管理與歷史查詢。';
data.PromotionPlans = clone(original.PromotionPlans);
data.PromotionPlans.find(p => p.PromotionPlanID === 4).Description = '已停止販售的首頁曝光方案，保留作歷史方案查詢。';
let paymentID = 5000;
function payment(type, amount, paid, status = 1, transaction = null) {
  const id = ++paymentID;
  return add('Payments', { PaymentID: id, PaymentNo: `DM2026${String(id).padStart(8, '0')}`, Amount: amount, PaymentType: type, PaymentMethod: 1, PaymentStatus: status, TransactionNo: transaction || (status === 0 ? null : `DEMO-${id}`), PaidTime: status === 0 ? null : paid, ConfirmedTime: status === 0 ? null : paid, ConfirmedStaffID: status === 0 ? null : 1, CreatedTime: paid }).PaymentID;
}
const purchaseByOrg = {};
for (const [org, planID] of [[8, 3], [9, 2], [10, 3], [8, 1]]) {
  const plan = data.ListingPlans.find(p => p.ListingPlanID === planID);
  const purchased = stamp('2026-10-19', '22:50:00');
  const pid = payment(3, plan.Price, purchased);
  const id = 5000 + data.ListingPlanPurchases.length + 1;
  const expiry = new Date('2026-10-19T00:00:00Z'); expiry.setUTCMonth(expiry.getUTCMonth() + plan.ValidMonths);
  add('ListingPlanPurchases', { PurchaseID: id, OrganizerID: org, ListingPlanID: planID, PurchasePrice: plan.Price, PurchasedTime: purchased, PaymentID: pid, StartDate: stamp('2026-10-19'), ExpireDate: stamp(expiry.toISOString().slice(0, 10)) });
  if (!purchaseByOrg[org]) purchaseByOrg[org] = id;
}
for (const m of data.Markets.filter(m => m.ReviewStatus !== 0)) add('ListingCreditUsages', { CreditUsageID: 5000 + data.ListingCreditUsages.length + 1, MarketID: m.MarketID, PurchaseID: purchaseByOrg[m.OrganizerID], UsedTime: m.SubmittedTime, ReturnedTime: m.ReviewStatus === 4 ? m.ReviewedTime : null, ReturnReason: m.ReviewStatus === 4 ? '審核不通過' : null });
const pendingTime = asOf === new Date().toLocaleDateString('en-CA', { timeZone: 'Asia/Taipei' }) ? new Date(Date.now() + 8 * 3600000).toISOString().slice(0, 19) : stamp(asOf, '08:30:00');
payment(3, 500, pendingTime, 0, 'PENDING_ORG_11_PLAN_1');

// status: pending, unpaid, paid, rejected, expired, refunded.
const apps = [
  [1038, 11, 1, 'pending'], [1038, 12, 2, 'unpaid'], [1038, 13, 9, 'paid'], [1038, 14, 10, 'rejected'], [1038, 7, 10, 'expired'], [1038, 10, 13, 'refunded'],
  [1040, 7, 10, 'pending'], [1040, 10, 14, 'pending'], [1040, 11, 1, 'paid'], [1040, 13, 9, 'pending'],
  [1041, 9, 2, 'paid'], [1041, 12, 2, 'paid'], [1041, 14, 10, 'paid'], [1041, 10, 13, 'paid'], [1041, 7, 10, 'paid'], [1041, 13, 9, 'rejected'],
  [1045, 9, 2, 'paid'], [1045, 11, 1, 'paid'], [1045, 13, 9, 'paid'],
  [1047, 9, 2, 'paid'], [1047, 10, 13, 'paid'], [1047, 11, 1, 'paid'], [1047, 13, 9, 'paid'], [1047, 14, 10, 'paid'],
  [1048, 12, 2, 'refunded'], [1048, 7, 10, 'rejected'], [1049, 11, 1, 'refunded'], [1049, 14, 10, 'refunded'],
];
function snapshot(v, categoryID, applicationID, created) {
  const requirements = data.CategoryRequiredDocuments.filter(r => r.CategoryID === categoryID);
  const keys = {};
  const documents = requirements.map(r => {
    const type = original.DocumentTypes.find(t => t.DocumentTypeID === r.DocumentTypeID);
    const document = data.VendorDocuments.find(d => d.VendorID === v.VendorID && d.DocumentTypeID === r.DocumentTypeID);
    if (document) {
      const key = `${v.VendorID}/demo-application-${applicationID}-document-${r.DocumentTypeID}.pdf`;
      const source = assetWrites.find(a => a.path === path.join(docRoot, document.DocumentPicture));
      assetWrites.push({ path: path.join(docRoot, key), bytes: source.bytes }); keys[r.DocumentTypeID] = key;
    }
    return { documentTypeId: type.DocumentTypeID, name: type.DocumentName, description: type.Description, needNumber: type.NeedNumber, needExpiry: type.NeedExpiry, isRequired: r.IsRequired, categories: [original.Categories.find(c => c.CategoryID === categoryID).CategoryName], status: document ? 'uploaded' : 'missing', documentNo: document?.DocumentNo || null, expiryDate: document?.ExpiryDate || null, uploadedTime: document?.CreatedTime || null, fileName: document?.DocumentName || null, fileType: document ? 'pdf' : null, fileUrl: null };
  });
  return JSON.stringify({ brand: v.VendorName, owner: v.ContactName, phone: v.ContactPhone, email: v.Email, description: v.Description, web: v.VendorWeb, logo: v.LogoImage, photos: data.VendorImages.filter(i => i.VendorID === v.VendorID).map(i => i.ImageUrl), products: data.VendorProducts.filter(p => p.VendorID === v.VendorID).map(p => ({ name: p.ProductName, price: p.UnitPrice, description: p.ProductDescription, picture: p.ProductPicture })), documents, snapshotTime: created, backfilled: false, fileKeys: keys });
}
for (const [mid, vid, cid, state] of apps) {
  const id = 2000 + data.VendorApplications.length + 1;
  const v = data.Vendors.find(x => x.VendorID === vid);
  let created = stamp('2026-10-20', '09:00:00');
  let reviewed = state === 'pending' ? null : stamp('2026-10-20', '10:00:00');
  if (state === 'unpaid') reviewed = current;
  if (state === 'expired') { created = stamp('2026-10-19', '23:30:00'); reviewed = stamp('2026-10-19', '23:40:00'); }
  let pid = null;
  if (['paid', 'refunded'].includes(state)) pid = payment(1, markets[mid].BoothFee, stamp('2026-10-20', '11:00:00'), state === 'refunded' ? 2 : 1);
  const review = ({ pending: 0, unpaid: 1, paid: 1, rejected: 2, expired: 3, refunded: 1 })[state];
  add('VendorApplications', { VendorApplicationID: id, ApplicationNo: `APP${created.slice(2, 10).replaceAll('-', '')}${id}`, MarketID: mid, VendorID: vid, CategoryID: cid, ProductDescription: v.Description, NeedElectricity: cid === 2, ElectricityNote: cid === 2 ? '使用磨豆機與咖啡設備，預估總功率 1000W，需一般插座。' : null, SpecialRequest: null, BoothNumber: null, ReviewNote: state === 'rejected' ? '本場同類型品牌已達配置上限，謝謝參與，歡迎報名其他場次。' : review === 1 ? '品牌內容與招募類別相符，資料齊全。' : null, ReviewStatus: review, ReviewTime: reviewed, IsRead: state !== 'pending', PaymentID: pid, CreatedTime: created, UpdatedTime: state === 'expired' ? stamp('2026-10-24', '00:30:00') : reviewed, SubmittedSnapshot: snapshot(v, cid, id, created) });
}
for (const mid of [1041, 1045, 1047]) {
  const m = markets[mid]; m.BoothAssignmentStartedAt = stamp('2026-10-21', '12:00:00'); m.BoothAssignmentPublishedAt = stamp('2026-10-21', '14:00:00');
  const eligible = data.VendorApplications.filter(a => a.MarketID === mid && a.ReviewStatus === 1 && data.Payments.some(p => p.PaymentID === a.PaymentID && p.PaymentStatus === 1));
  const booths = data.MarketBooths.filter(b => b.MarketID === mid);
  eligible.forEach((a, i) => { a.BoothNumber = booths[i].BoothNumber; booths[i].VendorApplicationID = a.VendorApplicationID; });
}

// Related presentation data: favorites, calendars, announcements, support and history.
for (const [v, ids] of [[9, [1038, 1040, 1046]], [10, [1038, 1040]], [11, [1038, 1041]], [12, [1038, 1045]], [13, [1040, 1046]], [14, [1039, 1046]], [7, [1040, 1046]]]) for (const MarketID of ids.filter(id => markets[id].ReviewStatus === 3)) add('VendorMarketFavorites', { VendorID: v, MarketID, CreatedTime: stamp('2026-10-21', '17:00:00') });
for (const v of vendorIDs) for (const o of [8, v % 2 ? 9 : 10]) add('VendorOrganizerFollows', { VendorID: v, OrganizerID: o, CreatedTime: stamp('2026-10-21', '17:00:00') });
for (const [member, mids] of [[1, [1038, 1040, 1041]], [3, [1038, 1045]], [4, [1040, 1046]]]) for (const MarketID of mids) add('MemberMarketFavorites', { MemberID: member, MarketID, CreatedTime: stamp('2026-10-21', '17:00:00') });
for (const [member, vids] of [[1, [9, 11, 13]], [3, [7, 10, 14]], [4, [9, 12]]]) for (const VendorID of vids) add('MemberBrandFollows', { MemberID: member, VendorID, CreatedTime: stamp('2026-10-21', '17:00:00') });
for (const [vid, title, date, city, district, address, cancelled] of [[9, '信義週末咖啡快閃', '2026-11-08', '臺北市', '信義區', '合作選物店前庭', false], [10, '木木手作體驗日', '2026-11-07', '臺中市', '西區', '合作工作室', false], [14, '紙品交流小聚', '2026-11-01', '臺南市', '中西區', '合作書店', false], [12, '山霧咖啡試飲會', '2026-11-07', '高雄市', '鹽埕區', '合作咖啡空間', true]]) add('VendorEvents', { VendorEventID: 2000 + data.VendorEvents.length + 1, VendorID: vid, Title: title, EventDate: date, StartTime: '11:00:00', EndTime: '17:00:00', City: city, District: district, Address: address, Note: '平台外合作行程，實際安排以品牌公告為準。', IsNotified: true, IsCancelled: cancelled, CancelReason: cancelled ? '合作場地臨時整修，另行公告新日期。' : null, CancelledTime: cancelled ? stamp('2026-10-23', '10:00:00') : null, CreatedTime: stamp('2026-10-22', '09:00:00'), UpdatedTime: null });
for (const [vid, title, content] of [[9, '自備杯一起減少一次性容器', '接下來的市集與快閃活動都歡迎自備杯，現場也會介紹本週咖啡豆風味。'], [11, '甜點保存與過敏原說明', '草莓大福需冷藏並於當日食用，購買前可向我們詢問原料與過敏原資訊。'], [14, '十一月紙品交流行程', '十一月一日將到合作書店參加紙品交流，歡迎帶著手帳來聊聊喜歡的圖案。']]) add('VendorAnnouncements', { VendorAnnouncementID: 2000 + data.VendorAnnouncements.length + 1, VendorID: vid, Title: title, Content: content, CreatedTime: stamp('2026-10-22', '18:00:00') });
for (const [mid, title, content] of [[1038, '秋日河岸品牌招募中', '本場開放餐飲、插畫與手作品牌報名，請於十一月十日前完成申請。'], [1040, '暖冬禮物品牌招募中', '歡迎花草、紙品、甜點與手作品牌參與，攤位費為整場一日費用。'], [1041, '攤位安排已公布', '請已錄取並繳費的品牌至報名明細確認攤位編號，並於活動前一小時進場。'], [1047, '感謝參與秋日品牌交流日', '感謝品牌與來訪朋友共同完成活動，歡迎追蹤品牌並關注下一場市集。'], [1048, '活動暫停辦理', '因合作場地整修，本場暫停辦理，已通知報名品牌並完成相關退款安排。']]) add('MarketAnnouncements', { AnnouncementID: 2000 + data.MarketAnnouncements.length + 1, MarketID: mid, OrganizerID: markets[mid].OrganizerID, Title: title, Content: content, PublishTime: stamp('2026-10-23', '19:00:00'), ExpireTime: null, IsActive: true, CreatedTime: stamp('2026-10-23', '19:00:00') });
for (const [content, type, target] of [['秋日河岸散步市集開放招募，十一月十日前歡迎品牌報名。', 'Market', 1038], ['暖冬花草禮物市集：一起挑選有溫度的手作禮物。', 'Market', 1040], ['認識日和甜點室，查看品牌故事與出攤行程。', 'Brand', 11]]) add('SystemAnnouncements', { AnnouncementId: 2000 + data.SystemAnnouncements.length + 1, Content: content, TargetType: type, TargetId: target, StartDate: stamp('2026-10-24'), EndDate: stamp('2026-11-04', '23:59:59'), SortOrder: data.SystemAnnouncements.length + 1, IsActive: true, IsDeleted: false, CreatedTime: stamp('2026-10-24'), CreatedStaffId: 1 });
function notify(account, type, title, content, market = null, vendor = null, announcement = null, time = stamp('2026-10-23', '19:00:00')) {
  add('Notifications', { NotificationID: 5000 + data.Notifications.length + 1, AccountID: account, MarketID: market, NotificationType: type, Title: title, Content: content, IsRead: data.Notifications.length % 3 === 0, SendTime: time, ScheduledTime: null, CreatedTime: time, VendorID: vendor, VendorAnnouncementID: announcement });
}
for (const m of data.Markets.filter(m => [2, 3, 4].includes(m.ReviewStatus))) notify(data.Organizers.find(o => o.OrganizerID === m.OrganizerID).AccountID, 1, `市集審核結果：${m.MarketName}`, m.ReviewStatus === 3 ? '市集已審核通過，可於主辦專區查看招募與活動資訊。' : m.ReviewNote, m.MarketID, null, null, m.ReviewedTime);
for (const a of data.VendorApplications) {
  const v = data.Vendors.find(v => v.VendorID === a.VendorID); const m = markets[a.MarketID];
  if (a.ReviewStatus === 0) notify(data.Organizers.find(o => o.OrganizerID === m.OrganizerID).AccountID, 8, `新報名通知：${v.VendorName}`, `${v.VendorName}已報名「${m.MarketName}」，請前往報名管理審核。`, m.MarketID, v.VendorID, null, a.CreatedTime);
  if (a.ReviewStatus === 2) notify(v.AccountID, 2, `報名審核未通過：${m.MarketName}`, a.ReviewNote, m.MarketID, null, null, a.ReviewTime);
  if (a.VendorApplicationID === 2002) notify(v.AccountID, 3, `報名審核通過，請於期限內繳費：${m.MarketName}`, `請於 ${day(asOf, 4)} 23:59 前完成繳費；逾期將釋出名額。`, m.MarketID, null, null, a.ReviewTime);
  if (a.ReviewStatus === 3) notify(v.AccountID, 3, `逾期未繳費，報名已失效：${m.MarketName}`, '未於期限內完成繳費，報名已失效；招募期間內可重新報名。', m.MarketID, null, null, a.UpdatedTime);
}
for (const ann of data.VendorAnnouncements) for (const follow of data.MemberBrandFollows.filter(f => f.VendorID === ann.VendorID)) notify(data.Members.find(m => m.MemberID === follow.MemberID).AccountID, 6, ann.Title, ann.Content, null, ann.VendorID, ann.VendorAnnouncementID, ann.CreatedTime);
add('VendorMarketAbsences', { VendorID: 14, MarketID: 1041, Reason: '品牌因個人行程調整，本場臨時取消出攤，已通知主辦方與追蹤會員。', CreatedTime: stamp('2026-10-23', '18:00:00') });
notify(32, 7, '紙上散步取消本場出攤', '紙上散步因個人行程調整，取消參加歲末老派收藏市集，其餘品牌與市集仍照常舉行。', 1041, 14, null, stamp('2026-10-23', '18:00:00'));
for (const event of data.VendorEvents) for (const follow of data.MemberBrandFollows.filter(f => f.VendorID === event.VendorID)) notify(data.Members.find(m => m.MemberID === follow.MemberID).AccountID, event.IsCancelled ? 7 : 5, event.IsCancelled ? '品牌行程取消通知' : '品牌新增出攤行程', `${event.Title}：${event.IsCancelled ? event.CancelReason : event.EventDate}`, null, event.VendorID, null, event.CancelledTime || event.CreatedTime);
const tickets = [
  [41, 1038, '請協助確認進場動線', '想確認市集進場時是否需要分時段卸貨，並補充報到位置。', 0, null, null, 4],
  [45, 1038, '攤位費繳費期限確認', '已收到錄取通知，想確認繳費期限與付款後查詢方式。', 1, 3, '請依報名明細顯示的期限付款；付款成功後可於同一頁查看結果。', 7],
  [42, 1044, '補件需要提供哪些內容', '已收到退回修改通知，想確認雨天備案與用電配置的補充方式。', 2, 3, '請於主辦專區補充雨天備案及用電配置，於補件期限內重新送審。', 5],
  [45, 1048, '活動取消後退款確認', '收到活動暫停通知，請協助確認已繳攤位費的處理狀況。', 2, 3, '已核對此筆攤位費，付款紀錄已標示為已退款。', 7],
  [30, null, '如何追蹤喜歡的品牌', '希望收到品牌新的出攤行程與公告，請問在哪裡設定？', 2, 3, '可在品牌詳情按下追蹤，之後於收藏與通知查看相關資訊。', 1],
];
for (const [account, mid, subject, description, status, staff, reply, category] of tickets) {
  const id = 2000 + data.SupportTickets.length + 1;
  add('SupportTickets', { TicketID: id, TicketNo: `TKDEMO2026${id}`, AccountID: account, MarketID: mid, Subject: subject, Description: description, Status: status, StaffID: staff, Reply: reply, CreatedTime: current, UpdatedTime: status ? current : null, CategoryID: category });
}
add('MarketChangeRequests', { ChangeRequestID: 2001, MarketID: 1038, RequestContent: '請協助確認品牌卸貨與報到動線，活動日期、地址及攤位費均維持原設定。', Status: 0, AdminNote: null, CreatedTime: current, ProcessedTime: null, ProcessedBy: null });
for (const vid of [9, 10, 11, 13, 14]) {
  const id = 2000 + data.VendorRecords.length + 1;
  add('VendorRecords', { VendorRecordID: id, VendorID: vid, MarketID: 1047, AttendanceStatus: 1, ViolationRecord: null, VendorRating: 5, IsBlackListed: false, BlackListedReason: null, CreatedTime: stamp('2026-10-24', '07:00:00') });
  add('OrganizerRecords', { OrganizerRecordID: id, OrganizerID: 8, VendorID: vid, MarketID: 1047, OrganizerRating: 5, IsBlackListed: false, BlackListedReason: null, CreatedTime: stamp('2026-10-24', '07:00:00') });
}
for (const [mid, planID, start, end, status] of [[1038, 1, '2026-10-24', '2026-11-04', 1], [1040, 2, '2026-10-24', '2026-11-04', 1], [1047, 3, '2026-10-20', '2026-10-22', 2]]) {
  const p = data.PromotionPlans.find(p => p.PromotionPlanID === planID);
  const total = (Math.round((Date.parse(end) - Date.parse(start)) / 86400000) + 1) * p.DailyPrice;
  add('MarketPromotions', { MarketPromotionID: 2000 + data.MarketPromotions.length + 1, MarketID: mid, PromotionPlanID: planID, StartDate: stamp(start), EndDate: stamp(end), Status: status, PaymentID: payment(2, total, stamp('2026-10-20', '12:00:00')), DailyPrice: p.DailyPrice, TotalAmount: total, BannerImageUrl: markets[mid].PosterUrl, CreatedTime: stamp('2026-10-20', '12:00:00'), UpdatedTime: null });
}

// Validate before producing anything that can be applied to SQL Server.
const ids = (table, key) => new Set(data[table].map(x => x[key]));
const activeCategories = new Set(original.Categories.filter(c => c.IsActive).map(c => c.CategoryID));
for (const a of data.VendorApplications) {
  const m = markets[a.MarketID]; const v = data.Vendors.find(v => v.VendorID === a.VendorID);
  assert(m.ReviewStatus === 3 && categoriesByMarket[m.MarketID].includes(a.CategoryID));
  assert(vendorDefs[v.VendorID][2].includes(a.CategoryID) && activeCategories.has(a.CategoryID));
  assert(a.CreatedTime >= m.ApplicationStartDate && a.CreatedTime.slice(0, 10) <= m.ApplicationEndDate.slice(0, 10));
  assert(a.CreatedTime >= v.CreatedTime && a.CreatedTime >= m.ReviewedTime);
  const snap = JSON.parse(a.SubmittedSnapshot);
  assert(snap.photos.length >= 3 && snap.products.length > 0 && snap.documents.every(d => !d.isRequired || d.status === 'uploaded'));
  if (a.PaymentID) {
    const p = data.Payments.find(p => p.PaymentID === a.PaymentID);
    assert(a.ReviewStatus === 1 && p.PaymentType === 1 && p.Amount === m.BoothFee && p.PaidTime >= a.ReviewTime);
  }
}
for (const m of data.Markets) {
  assert(data.MarketBooths.filter(b => b.MarketID === m.MarketID).length === m.BoothLimit);
  const occupying = data.VendorApplications.filter(a => a.MarketID === m.MarketID && a.ReviewStatus === 1 && !data.Payments.some(p => p.PaymentID === a.PaymentID && p.PaymentStatus === 2));
  assert(occupying.length <= m.BoothLimit);
}
const urls = [...data.Vendors.map(v => v.LogoImage), ...data.VendorImages.map(i => i.ImageUrl), ...data.VendorProducts.map(p => p.ProductPicture), ...data.Markets.map(m => m.PosterUrl), ...data.Organizers.map(o => o.LogoImage)].filter(Boolean);
// DEMO_SKIP_ASSET_CHECK=1 only warns, for machines without the uploaded images.
const missingAssets = urls.filter(u => !fs.existsSync(path.join(assetRoot, u)));
if (process.env.DEMO_SKIP_ASSET_CHECK === '1') {
  if (missingAssets.length) console.warn(`Warning: ${missingAssets.length} missing assets skipped.`);
} else {
  for (const u of missingAssets) assert.fail(`Missing asset: ${u}`);
}
assert(!data.VendorApplications.some(a => a.MarketID === 1038 && a.VendorID === 9), 'Reserve vendor 9 for the live application demo.');
const generated = new Set();
for (const a of assetWrites) {
  if (generated.has(a.path)) continue;
  generated.add(a.path); fs.mkdirSync(path.dirname(a.path), { recursive: true }); fs.writeFileSync(a.path, a.bytes);
}
const plan = { AsOf: asOf, ProtectedTables: protectedTables, AccountStates: accountIDs.map(AccountID => ({ AccountID, Status: AccountID === 31 ? 1 : 0 })), Tables: data, AssetPaths: [...generated], Summary: Object.fromEntries(Object.entries(data).map(([k, v]) => [k, v.length])) };
fs.writeFileSync(path.join(work, `plan-${asOf}.json`), JSON.stringify(plan, null, 2));
console.log(JSON.stringify({ asOf, accounts: accountIDs.length, tables: plan.Summary, assets: generated.size }));
