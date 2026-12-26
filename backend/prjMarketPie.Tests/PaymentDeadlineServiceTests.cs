using prjMarketPie.Services;

namespace prjMarketPie.Tests;

public class PaymentDeadlineServiceTests
{
    // 範例：期限的顯示格式
    [Fact]
    public void FormatDeadline_顯示月日星期和時間()
    {
        // Arrange：準備資料
        DateTime deadline = new DateTime(2026, 12, 5, 23, 59, 59);

        // Act：執行要測的方法
        string result = PaymentDeadlineService.FormatDeadline(deadline);

        // Assert：確認結果
        Assert.Equal("12/5（六）23:59", result);
    }

    [Fact]
    public void GetDeadline_市集還很久_給滿五天()
    {
        DateTime reviewTime = new DateTime(2026, 12, 1);
        DateTime marketStart = new DateTime(2026, 12, 20);

        DateTime? result = PaymentDeadlineService.GetDeadline(reviewTime, marketStart);

        Assert.Equal(new DateTime(2026, 12, 5, 23, 59, 59), result);
    }

    [Fact]
    public void GetDeadline_市集快到了_縮短到市集前五天()
    {
        DateTime reviewTime = new DateTime(2026, 12, 1);
        DateTime marketStart = new DateTime(2026, 12, 8);

        DateTime? result = PaymentDeadlineService.GetDeadline(reviewTime, marketStart);

        Assert.Equal(new DateTime(2026, 12, 3, 23, 59, 59), result);
    }

    [Fact]
    public void GetDeadline_市集馬上開始_拉回審核當天()
    {
        DateTime reviewTime = new DateTime(2026, 12, 1);
        DateTime marketStart = new DateTime(2026, 12, 4);

        DateTime? result = PaymentDeadlineService.GetDeadline(reviewTime, marketStart);

        Assert.Equal(new DateTime(2026, 12, 1, 23, 59, 59), result);
    }
}
