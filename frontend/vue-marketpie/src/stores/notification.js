import { defineStore } from "pinia";
import { ref, computed } from "vue";

export const useNotificationStore = defineStore("notification", () => {
  //假資料:報名通知
  //舊資料
  // const applications = ref([
  //     {
  //         id: 1,
  //         applicationNo: "APP20261001001",

  //         marketId: 1,
  //         vendorName: "小島甜點",
  //         marketName: "秋日散步市集",
  //         categoryName: "甜點烘焙",
  //         vendorLogoUrl: "/test-images/vendor-demo.jpg",

  //         productDescription: "販售手工餅乾、磅蛋糕與季節限定甜點。",

  //         needElectricity: true,
  //         electricityNote: "需要一組 110V 插座，主要供小型冷藏設備使用。",

  //         specialRequest: "希望攤位不要安排在陽光直射的位置。",

  //         boothNumber: null,

  //         reviewNote: null,
  //         reviewStatus: 0,

  //         appliedAt: "2026-10-01 09:30",
  //         reviewTime: null,

  //         isRead: false,

  //     },
  //     {
  //         id: 2,
  //         vendorName: "木木手作",
  //         marketId: 1,
  //         marketName: "秋日散步市集",
  //         appliedAt: "2026-09-30 15:20",
  //         reviewStatus: 0,
  //         isRead: false,
  //     },
  //     {
  //         id: 3,
  //         vendorName: "日光咖啡",
  //         marketId: 2,
  //         marketName: "週末生活節",
  //         appliedAt: "2026-09-29 11:10",
  //         reviewStatus: 1,
  //         isRead: true,
  //     },
  // ]);
  //新資料
  const applications = ref([
    // =====================================================
    // 市集 1：秋日散步市集
    // 測試重點：
    // 待審核、NEW、通過未付款、已付款待編號、已有攤商編號、未通過
    // =====================================================

    {
      id: 1,
      applicationNo: "APP20261001001",

      marketId: 1,
      vendorName: "小島甜點",
      marketName: "秋日散步市集",
      categoryName: "甜點烘焙",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "販售手工餅乾、磅蛋糕與季節限定甜點。",

      needElectricity: true,
      electricityNote: "需要一組 110V 插座，主要供小型冷藏設備使用。",

      specialRequest: "希望攤位不要安排在陽光直射的位置。",

      boothNumber: null,

      reviewNote: null,
      reviewStatus: 0,

      paymentStatus: null,

      appliedAt: "2026-10-01 09:30",
      reviewTime: null,

      isRead: false,

      // 261007新增，為測試OrganizerApplicationDetailView
      owner: "測試聯絡人",
      phone: "0912345678",
      email: "vendor@example.com",
      description: "以手工製作與在地食材為特色的甜點品牌。",

      // 放真正可讀取的照片網址
      photos: [],

      // 商品格式：{ id, name, price, description, picture }
      products: [],

      // 市集摘要
      market: {
        startDate: "2026-10-18T00:00:00",
        endDate: "2026-10-19T00:00:00",
        address: "測試市集地址",
        boothFee: 800,
        boothLayoutUrl: "/test-images/booth-layout-demo.png",
      },

      // null：尚未提供文件資料
      // []：已確認該報名分類沒有應附文件
      documents: null,
    },

    {
      id: 2,
      applicationNo: "APP20260930002",

      marketId: 1,
      vendorName: "木木手作",
      marketName: "秋日散步市集",
      categoryName: "手作文創",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "手工製作木質生活小物、手機架與桌面擺飾。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: null,

      boothNumber: null,

      reviewNote: null,
      reviewStatus: 0,

      paymentStatus: null,

      appliedAt: "2026-09-30 15:20",
      reviewTime: null,

      isRead: false,
    },

    {
      id: 3,
      applicationNo: "APP20260929003",

      marketId: 1,
      vendorName: "森日咖啡",
      marketName: "秋日散步市集",
      categoryName: "咖啡飲品",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "提供手沖咖啡、冷萃咖啡與季節限定特調飲品。",

      needElectricity: true,
      electricityNote: "需要 110V 插座供磨豆機及熱水設備使用。",

      specialRequest: "希望鄰近用水區域。",

      boothNumber: null,

      reviewNote: "商品內容符合本次市集主題。",
      reviewStatus: 1,

      // 已通過，但尚未付款
      paymentStatus: "unpaid",

      appliedAt: "2026-09-29 11:10",
      reviewTime: "2026-09-30 10:20",

      isRead: true,
    },

    {
      id: 4,
      applicationNo: "APP20260928004",

      marketId: 1,
      vendorName: "布布日常",
      marketName: "秋日散步市集",
      categoryName: "布作設計",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "販售手工帆布包、零錢包、杯套與生活布製品。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: "若可以，希望安排靠近入口的位置。",

      boothNumber: null,

      reviewNote: "品牌風格符合活動定位。",
      reviewStatus: 1,

      // ★ 已付款，但還沒給攤商編號
      paymentStatus: "paid",

      appliedAt: "2026-09-28 14:25",
      reviewTime: "2026-09-29 09:40",

      isRead: true,
    },

    {
      id: 5,
      applicationNo: "APP20260927005",

      marketId: 1,
      vendorName: "午後陶室",
      marketName: "秋日散步市集",
      categoryName: "陶藝器皿",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "手作陶杯、陶盤、花器與日常生活器皿。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: "商品較易碎，希望避免安排在人流轉角處。",

      // ★ 已付款＋已分配編號
      boothNumber: "A03",

      reviewNote: "商品完整度高，通過審核。",
      reviewStatus: 1,

      paymentStatus: "paid",

      appliedAt: "2026-09-27 16:40",
      reviewTime: "2026-09-28 11:30",

      isRead: true,
    },

    {
      id: 6,
      applicationNo: "APP20260926006",

      marketId: 1,
      vendorName: "城市香氛",
      marketName: "秋日散步市集",
      categoryName: "香氛生活",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "販售香氛蠟燭、擴香瓶及居家香氛用品。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: null,

      boothNumber: null,

      reviewNote: "商品類型與本次招募主題不符。",
      reviewStatus: 2,

      paymentStatus: null,

      appliedAt: "2026-09-26 10:15",
      reviewTime: "2026-09-27 13:10",

      isRead: true,
    },

    // =====================================================
    // 市集 2：週末生活節
    // =====================================================

    {
      id: 7,
      applicationNo: "APP20261002007",

      marketId: 2,
      vendorName: "日光咖啡",
      marketName: "週末生活節",
      categoryName: "咖啡飲品",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "手沖單品咖啡、拿鐵與自製氣泡飲。",

      needElectricity: true,
      electricityNote: "需要兩組 110V 插座。",

      specialRequest: "希望可以安排在較通風的位置。",

      boothNumber: null,

      reviewNote: null,
      reviewStatus: 0,

      paymentStatus: null,

      appliedAt: "2026-10-02 08:45",
      reviewTime: null,

      isRead: false,
    },

    {
      id: 8,
      applicationNo: "APP20261001008",

      marketId: 2,
      vendorName: "角落植物",
      marketName: "週末生活節",
      categoryName: "植栽園藝",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "小型觀葉植物、多肉植物與手作植栽盆器。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: "植物怕長時間曝曬，希望有遮陽的位置。",

      boothNumber: null,

      reviewNote: null,
      reviewStatus: 0,

      paymentStatus: null,

      appliedAt: "2026-10-01 17:30",
      reviewTime: null,

      isRead: true,
    },

    {
      id: 9,
      applicationNo: "APP20260930009",

      marketId: 2,
      vendorName: "慢慢烘焙",
      marketName: "週末生活節",
      categoryName: "甜點烘焙",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "每日手工製作可麗露、司康及巴斯克乳酪蛋糕。",

      needElectricity: true,
      electricityNote: "需要一組插座供展示冷藏櫃使用。",

      specialRequest: null,

      boothNumber: null,

      reviewNote: "商品內容符合活動需求。",
      reviewStatus: 1,

      // ★ 已付款待編號
      paymentStatus: "paid",

      appliedAt: "2026-09-30 13:15",
      reviewTime: "2026-10-01 10:00",

      isRead: true,
    },

    {
      id: 10,
      applicationNo: "APP20260929010",

      marketId: 2,
      vendorName: "旅人咖啡",
      marketName: "週末生活節",
      categoryName: "咖啡飲品",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "義式咖啡、手沖咖啡與旅行主題咖啡豆。",

      needElectricity: true,
      electricityNote: "咖啡機需要獨立電源。",

      specialRequest: "希望靠近用水設備。",

      boothNumber: "B02",

      reviewNote: "通過審核。",
      reviewStatus: 1,

      paymentStatus: "paid",

      appliedAt: "2026-09-29 10:20",
      reviewTime: "2026-09-30 14:20",

      isRead: true,
    },

    {
      id: 11,
      applicationNo: "APP20260928011",

      marketId: 2,
      vendorName: "小島畫室",
      marketName: "週末生活節",
      categoryName: "插畫設計",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "原創插畫明信片、貼紙、海報與紙製品。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: null,

      boothNumber: "B04",

      reviewNote: "品牌內容符合市集定位。",
      reviewStatus: 1,

      paymentStatus: "paid",

      appliedAt: "2026-09-28 09:50",
      reviewTime: "2026-09-29 16:10",

      isRead: true,
    },

    {
      id: 12,
      applicationNo: "APP20260927012",

      marketId: 2,
      vendorName: "黑熊雜貨",
      marketName: "週末生活節",
      categoryName: "生活選物",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "販售生活雜貨與進口選物商品。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: null,

      boothNumber: null,

      reviewNote: "商品來源資料不完整，請補充後再次報名。",
      reviewStatus: 2,

      paymentStatus: null,

      appliedAt: "2026-09-27 15:40",
      reviewTime: "2026-09-28 13:30",

      isRead: true,
    },

    // =====================================================
    // 市集 3：午後手作市集
    // 招商已結束
    // 用來測試「招商結束」頁籤
    // =====================================================

    {
      id: 13,
      applicationNo: "APP20260910013",

      marketId: 3,
      vendorName: "山海製所",
      marketName: "午後手作市集",
      categoryName: "手作文創",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "以臺灣山海為靈感製作木質與金屬生活用品。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: null,

      boothNumber: "C01",

      reviewNote: "通過審核。",
      reviewStatus: 1,

      paymentStatus: "paid",

      appliedAt: "2026-09-10 09:15",
      reviewTime: "2026-09-11 11:00",

      isRead: true,
    },

    {
      id: 14,
      applicationNo: "APP20260909014",

      marketId: 3,
      vendorName: "植日生工作室",
      marketName: "午後手作市集",
      categoryName: "植栽園藝",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "多肉植物、乾燥花及植物主題生活小物。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: "希望安排於半戶外區域。",

      boothNumber: "C02",

      reviewNote: "符合活動主題。",
      reviewStatus: 1,

      paymentStatus: "paid",

      appliedAt: "2026-09-09 14:20",
      reviewTime: "2026-09-10 10:30",

      isRead: true,
    },

    {
      id: 15,
      applicationNo: "APP20260908015",

      marketId: 3,
      vendorName: "糖霜小屋",
      marketName: "午後手作市集",
      categoryName: "甜點烘焙",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "造型糖霜餅乾、節慶甜點禮盒與手工餅乾。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: null,

      boothNumber: null,

      reviewNote: "通過審核，等待完成後續流程。",
      reviewStatus: 1,

      // ★ 已付款，但故意不給編號
      // 可以測試招商結束後是否還有漏掉的攤商
      paymentStatus: "paid",

      appliedAt: "2026-09-08 11:25",
      reviewTime: "2026-09-09 09:40",

      isRead: true,
    },

    {
      id: 16,
      applicationNo: "APP20260907016",

      marketId: 3,
      vendorName: "慢生活茶屋",
      marketName: "午後手作市集",
      categoryName: "茶飲",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "臺灣茶、冷泡茶與茶葉禮盒。",

      needElectricity: true,
      electricityNote: "需要一組 110V 插座。",

      specialRequest: null,

      boothNumber: "C04",

      reviewNote: "通過審核。",
      reviewStatus: 1,

      paymentStatus: "paid",

      appliedAt: "2026-09-07 16:50",
      reviewTime: "2026-09-08 13:20",

      isRead: true,
    },

    {
      id: 17,
      applicationNo: "APP20260906017",

      marketId: 3,
      vendorName: "城市香氛研究室",
      marketName: "午後手作市集",
      categoryName: "香氛生活",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "手工香氛蠟燭與室內擴香產品。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: null,

      boothNumber: null,

      reviewNote: "本場同類型品牌名額已滿。",
      reviewStatus: 2,

      paymentStatus: null,

      appliedAt: "2026-09-06 10:10",
      reviewTime: "2026-09-07 14:00",

      isRead: true,
    },

    {
      id: 18,
      applicationNo: "APP20260905018",

      marketId: 3,
      vendorName: "手作布包",
      marketName: "午後手作市集",
      categoryName: "布作設計",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",

      productDescription: "手工側背包、托特包、零錢包與生活布品。",

      needElectricity: false,
      electricityNote: null,

      specialRequest: null,

      boothNumber: null,

      reviewNote: "報名資料缺少完整商品說明。",
      reviewStatus: 2,

      paymentStatus: null,

      appliedAt: "2026-09-05 13:35",
      reviewTime: "2026-09-06 11:20",

      isRead: true,
    },
    // =====================================================
    // Scroll 測試資料
    // 市集 2：週末生活節
    // =====================================================

    // ---------- 待審核 ----------
    {
      id: 19,
      applicationNo: "APP20261003019",
      marketId: 2,
      vendorNo: "V0019",
      vendorName: "暖陽甜室",
      marketName: "週末生活節",
      categoryName: "甜點烘焙",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手工塔類、常溫蛋糕與季節甜點。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: null,
      reviewStatus: 0,
      paymentStatus: null,
      appliedAt: "2026-10-03 09:10",
      reviewTime: null,
      isRead: false,
    },
    {
      id: 20,
      applicationNo: "APP20261003020",
      marketId: 2,
      vendorNo: "V0020",
      vendorName: "木日選物",
      marketName: "週末生活節",
      categoryName: "生活選物",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "木製生活用品與居家選物。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: null,
      reviewStatus: 0,
      paymentStatus: null,
      appliedAt: "2026-10-03 09:35",
      reviewTime: null,
      isRead: false,
    },
    {
      id: 21,
      applicationNo: "APP20261003021",
      marketId: 2,
      vendorNo: "V0021",
      vendorName: "小山製菓",
      marketName: "週末生活節",
      categoryName: "甜點烘焙",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手工餅乾、費南雪與磅蛋糕。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: null,
      reviewStatus: 0,
      paymentStatus: null,
      appliedAt: "2026-10-03 10:20",
      reviewTime: null,
      isRead: true,
    },
    {
      id: 22,
      applicationNo: "APP20261003022",
      marketId: 2,
      vendorNo: "V0022",
      vendorName: "日常陶器",
      marketName: "週末生活節",
      categoryName: "陶藝器皿",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手作陶杯、餐盤與花器。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: "希望避免安排在人流轉角。",
      boothNumber: null,
      reviewNote: null,
      reviewStatus: 0,
      paymentStatus: null,
      appliedAt: "2026-10-03 11:15",
      reviewTime: null,
      isRead: true,
    },
    {
      id: 23,
      applicationNo: "APP20261003023",
      marketId: 2,
      vendorNo: "V0023",
      vendorName: "森森花房",
      marketName: "週末生活節",
      categoryName: "植栽園藝",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "乾燥花、盆栽與花藝生活小物。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: null,
      reviewStatus: 0,
      paymentStatus: null,
      appliedAt: "2026-10-03 13:40",
      reviewTime: null,
      isRead: false,
    },

    // ---------- 通過・待付款 ----------
    {
      id: 24,
      applicationNo: "APP20261002024",
      marketId: 2,
      vendorNo: "V0024",
      vendorName: "午後果實",
      marketName: "週末生活節",
      categoryName: "飲品",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "水果氣泡飲與季節果汁。",
      needElectricity: true,
      electricityNote: "需要一組 110V 插座。",
      specialRequest: null,
      boothNumber: null,
      reviewNote: "符合活動主題。",
      reviewStatus: 1,
      paymentStatus: "unpaid",
      appliedAt: "2026-10-02 09:20",
      reviewTime: "2026-10-03 09:30",
      isRead: true,
    },
    {
      id: 25,
      applicationNo: "APP20261002025",
      marketId: 2,
      vendorNo: "V0025",
      vendorName: "拾光飾品",
      marketName: "週末生活節",
      categoryName: "飾品設計",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手工耳環、項鍊與戒指。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "unpaid",
      appliedAt: "2026-10-02 10:40",
      reviewTime: "2026-10-03 10:00",
      isRead: true,
    },
    {
      id: 26,
      applicationNo: "APP20261002026",
      marketId: 2,
      vendorNo: "V0026",
      vendorName: "白日夢香氛",
      marketName: "週末生活節",
      categoryName: "香氛生活",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手工蠟燭、擴香與香氛噴霧。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "unpaid",
      appliedAt: "2026-10-02 12:30",
      reviewTime: "2026-10-03 10:20",
      isRead: true,
    },
    {
      id: 27,
      applicationNo: "APP20261002027",
      marketId: 2,
      vendorNo: "V0027",
      vendorName: "布里生活",
      marketName: "週末生活節",
      categoryName: "布作設計",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手作布包、杯套與生活用品。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "unpaid",
      appliedAt: "2026-10-02 14:15",
      reviewTime: "2026-10-03 11:00",
      isRead: true,
    },

    // ---------- 已付款・尚未安排 ----------
    {
      id: 28,
      applicationNo: "APP20261001028",
      marketId: 2,
      vendorNo: "V0028",
      vendorName: "米米甜點",
      marketName: "週末生活節",
      categoryName: "甜點烘焙",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "米製甜點與手工蛋糕。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-10-01 09:20",
      reviewTime: "2026-10-02 10:30",
      isRead: true,
    },
    {
      id: 29,
      applicationNo: "APP20261001029",
      marketId: 2,
      vendorNo: "V0029",
      vendorName: "森林木作",
      marketName: "週末生活節",
      categoryName: "手作文創",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手工木製器皿與生活用品。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-10-01 10:10",
      reviewTime: "2026-10-02 11:00",
      isRead: true,
    },
    {
      id: 30,
      applicationNo: "APP20261001030",
      marketId: 2,
      vendorNo: "V0030",
      vendorName: "小島茶屋",
      marketName: "週末生活節",
      categoryName: "茶飲",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "臺灣茶與冷泡茶。",
      needElectricity: true,
      electricityNote: "需要一組插座。",
      specialRequest: null,
      boothNumber: null,
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-10-01 11:25",
      reviewTime: "2026-10-02 11:40",
      isRead: true,
    },
    {
      id: 31,
      applicationNo: "APP20261001031",
      marketId: 2,
      vendorNo: "V0031",
      vendorName: "慢日皮件",
      marketName: "週末生活節",
      categoryName: "皮件設計",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手工皮夾、卡套與鑰匙圈。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-10-01 13:30",
      reviewTime: "2026-10-02 13:00",
      isRead: true,
    },
    {
      id: 32,
      applicationNo: "APP20261001032",
      marketId: 2,
      vendorNo: "V0032",
      vendorName: "山丘花藝",
      marketName: "週末生活節",
      categoryName: "花藝",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "乾燥花束與桌上花藝。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: null,
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-10-01 14:20",
      reviewTime: "2026-10-02 13:40",
      isRead: true,
    },

    // ---------- 已付款・已安排 ----------
    {
      id: 33,
      applicationNo: "APP20260930033",
      marketId: 2,
      vendorNo: "V0033",
      vendorName: "島嶼果醬",
      marketName: "週末生活節",
      categoryName: "食品",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手工水果果醬。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: "B05",
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-09-30 09:10",
      reviewTime: "2026-10-01 09:30",
      isRead: true,
    },
    {
      id: 34,
      applicationNo: "APP20260930034",
      marketId: 2,
      vendorNo: "V0034",
      vendorName: "晴天插畫",
      marketName: "週末生活節",
      categoryName: "插畫設計",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "原創插畫與紙製品。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: "B06",
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-09-30 10:30",
      reviewTime: "2026-10-01 10:00",
      isRead: true,
    },
    {
      id: 35,
      applicationNo: "APP20260930035",
      marketId: 2,
      vendorNo: "V0035",
      vendorName: "暖木工房",
      marketName: "週末生活節",
      categoryName: "木作",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "木製餐具與生活用品。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: "B07",
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-09-30 11:40",
      reviewTime: "2026-10-01 10:30",
      isRead: true,
    },
    {
      id: 36,
      applicationNo: "APP20260930036",
      marketId: 2,
      vendorNo: "V0036",
      vendorName: "日日織品",
      marketName: "週末生活節",
      categoryName: "布作設計",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手工編織與布製生活用品。",
      needElectricity: false,
      electricityNote: null,
      specialRequest: null,
      boothNumber: "B08",
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-09-30 13:10",
      reviewTime: "2026-10-01 11:00",
      isRead: true,
    },
    {
      id: 37,
      applicationNo: "APP20260930037",
      marketId: 2,
      vendorNo: "V0037",
      vendorName: "一隅咖啡",
      marketName: "週末生活節",
      categoryName: "咖啡飲品",
      vendorLogoUrl: "/test-images/vendor-demo.jpg",
      productDescription: "手沖咖啡與咖啡豆。",
      needElectricity: true,
      electricityNote: "需要一組 110V 插座。",
      specialRequest: null,
      boothNumber: "B09",
      reviewNote: "通過審核。",
      reviewStatus: 1,
      paymentStatus: "paid",
      appliedAt: "2026-09-30 14:20",
      reviewTime: "2026-10-01 13:20",
      isRead: true,
    },
  ]);

  //是否有未讀通知要顯示小紅點
  const hasUnread = computed(() => {
    return applications.value.some((item) => !item.isRead);
  });

  //顯示最新5筆通知
  const recentNotifications = computed(() => {
    return applications.value.slice(0, 5);
  });

  //標記單個已讀
  function markAsRead(id) {
    const target = applications.value.find((item) => item.id === id);
    if (target) {
      target.isRead = true;
    }
  }

  //標記全部以讀
  function markAllAsRead() {
    applications.value.forEach((item) => {
      item.isRead = true;
    });
  }

  return {
    applications,
    hasUnread,
    recentNotifications,
    markAsRead,
    markAllAsRead,
  };
});
