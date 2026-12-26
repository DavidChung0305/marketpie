using Microsoft.AspNetCore.Mvc.Rendering;
using prjMarketPie.Models;
using prjMarketPie.ViewModels;

namespace prjMarketPie.Models.Factories
{
    public class CPaymentFactory
    {
        private readonly MarketpiedbContext _context;

        public CPaymentFactory(MarketpiedbContext context)
        {
            _context = context;
        }

        //用交易編號查詢
        public List<CPaymentWrap> SearchPayments(string? transactionNo)
        {
            var query = _context.Payments.AsQueryable();

            if (!string.IsNullOrEmpty(transactionNo))
            {
                query = query.Where(p => p.TransactionNo.Contains(transactionNo));
            }

            var payments = query.ToList();
            List<CPaymentWrap> list = new List<CPaymentWrap>();
            foreach (var item in payments)
            {
                list.Add(new CPaymentWrap { payment = item });
            }

            return list;
        }
    }
}
