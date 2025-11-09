using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_POS.Models;
using System.Text;

namespace Restaurant_POS.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Report/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: Report/Generate
        [HttpPost]
        public async Task<IActionResult> Generate(DateTime from, DateTime to, string period = "custom")
        {
            // تعديل التواريخ بناءً على الفترة المختارة
            if (period == "today")
            {
                from = DateTime.Today;
                to = DateTime.Today;
            }
            else if (period == "week")
            {
                from = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                to = DateTime.Today;
            }
            else if (period == "month")
            {
                from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                to = DateTime.Today;
            }

            var toEndOfDay = to.Date.AddDays(1).AddTicks(-1);

            // جلب الطلبات في الفترة المحددة
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.CreatedAt >= from && o.CreatedAt <= toEndOfDay)
                .ToListAsync();

            // حساب الإحصائيات
            var totalSales = orders.Sum(o => o.TotalAmount);
            var totalOrders = orders.Count;
            var totalItems = orders.SelectMany(o => o.OrderItems).Sum(oi => oi.Quantity);
            var averageOrderValue = totalOrders > 0 ? totalSales / totalOrders : 0;

            // أكثر المنتجات مبيعاً
            var topProducts = orders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => new { oi.ProductId, oi.Product.Name })
                .Select(g => new
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalQuantity = g.Sum(oi => oi.Quantity),
                    TotalSales = g.Sum(oi => oi.SubTotal)
                })
                .OrderByDescending(p => p.TotalSales)
                .Take(10)
                .ToList();

            // المبيعات اليومية
            var dailySales = orders
                .GroupBy(o => o.CreatedAt.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalSales = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(d => d.Date)
                .ToList();

            // أكثر الفئات مبيعاً
            // أكثر الفئات مبيعاً (مع حماية من null)
            var topCategories = orders
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.Product != null && oi.Product.Category != null) // ✅ تأكد إن المنتج والفئة موجودين
                .GroupBy(oi => oi.Product.Category.Name)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalSales = g.Sum(oi => oi.SubTotal),
                    TotalQuantity = g.Sum(oi => oi.Quantity)
                })
                .OrderByDescending(c => c.TotalSales)
                .ToList();


            ViewBag.FromDate = from.ToString("yyyy-MM-dd");
            ViewBag.ToDate = to.ToString("yyyy-MM-dd");
            ViewBag.TotalSales = totalSales;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalItems = totalItems;
            ViewBag.AverageOrderValue = averageOrderValue;
            ViewBag.TopProducts = topProducts;
            ViewBag.DailySales = dailySales;
            ViewBag.TopCategories = topCategories;

            return View("Index");
        }

        // GET: Report/ExportCsv
        public async Task<IActionResult> ExportCsv(DateTime from, DateTime to)
        {
            var toEndOfDay = to.Date.AddDays(1).AddTicks(-1);

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.CreatedAt >= from && o.CreatedAt <= toEndOfDay)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("رقم الطلب,التاريخ,الوقت,المنتجات,الكمية الإجمالية,الإجمالي الفرعي,الضريبة,الخصم,الإجمالي النهائي");

            foreach (var order in orders)
            {
                var products = string.Join(" | ", order.OrderItems.Select(oi => $"{oi.Product.Name} ({oi.Quantity})"));
                var totalQty = order.OrderItems.Sum(oi => oi.Quantity);

                csv.AppendLine($"{order.OrderNumber}," +
                             $"{order.CreatedAt:yyyy-MM-dd}," +
                             $"{order.CreatedAt:HH:mm:ss}," +
                             $"\"{products}\"," +
                             $"{totalQty}," +
                             $"{order.SubTotal:F2}," +
                             $"{order.Tax:F2}," +
                             $"{order.Discount:F2}," +
                             $"{order.TotalAmount:F2}");
            }

            var fileName = $"تقرير_المبيعات_{from:yyyy-MM-dd}_to_{to:yyyy-MM-dd}.csv";
            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            var bom = Encoding.UTF8.GetPreamble();
            var finalBytes = bom.Concat(bytes).ToArray();

            return File(finalBytes, "text/csv", fileName);
        }

        // GET: Report/ProductsReport
        public async Task<IActionResult> ProductsReport()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.OrderItems)
                .ToListAsync();

            var report = products.Select(p => new
            {
                Product = p,
                TotalSold = p.OrderItems.Sum(oi => oi.Quantity),
                TotalRevenue = p.OrderItems.Sum(oi => oi.SubTotal),
                CurrentStock = p.Quantity
            }).OrderByDescending(r => r.TotalRevenue).ToList();

            return View(report);
        }
    }
}
