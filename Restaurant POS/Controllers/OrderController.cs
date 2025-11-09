using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_POS.Helpers;
using Restaurant_POS.Models;
using Restaurant_POS.ViewModel;

namespace Restaurant_POS.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartSessionKey = "CartItems";

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Order/Create - واجهة الكاشير الرئيسية
        public async Task<IActionResult> Create(int? categoryId, string? searchTerm, string? sizeFilter)
        {
            // جلب الـ Categories للفلترة
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SizeFilter = sizeFilter;

            // جلب المنتجات مع الفلترة
            var productsQuery = _context.Products.Where(p => p.IsActive == true).Include(p => p.Category).AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchTerm) ||
                                                         p.Description.Contains(searchTerm));
            }

            // فلترة حسب الحجم
            if (!string.IsNullOrWhiteSpace(sizeFilter) && categoryId.HasValue)
            {
                var category = await _context.Categories.FindAsync(categoryId.Value);

                if (category != null)
                {
                    if (category.Name.Contains("بيتزا") || category.Name.Contains("بيتزة"))
                    {
                        // فلترة البيتزا
                        if (sizeFilter == "وسط")
                        {
                            productsQuery = productsQuery.Where(p => p.Name.Contains("وسط"));
                        }
                        else if (sizeFilter == "كبير")
                        {
                            productsQuery = productsQuery.Where(p => p.Name.Contains("كبير"));
                        }
                    }
                    else if (category.Name.Contains("سندوتش") || category.Name.Contains("ساندوتش"))
                    {
                        // فلترة السندوتشات
                        if (sizeFilter == "فرنساوي")
                        {
                            productsQuery = productsQuery.Where(p => p.Name.Contains("فرنساوي") || p.Name.Contains("فرنسوي"));
                        }
                        else if (sizeFilter == "سوري")
                        {
                            productsQuery = productsQuery.Where(p => p.Name.Contains("سوري"));
                        }
                    }
                }
            }

            var products = await productsQuery.ToListAsync();

            // جلب السلة من الـ Session
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItemVm>>(CartSessionKey)
                       ?? new List<CartItemVm>();
            ViewBag.Cart = cart;
            ViewBag.CartTotal = cart.Sum(c => c.SubTotal);

            return View(products);
        }
        // POST: Order/AddToCart - إضافة منتج للسلة
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return Json(new { success = false, message = "المنتج غير موجود" });
            }

            // التحقق من الكمية المتوفرة
           

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItemVm>>(CartSessionKey)
                       ?? new List<CartItemVm>();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existingItem != null)
            {
                // التحقق من الكمية الإجمالية
               
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemVm
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = quantity,
                    ImagePath = product.ImagePath
                });
            }

            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);

            return Json(new
            {
                success = true,
                message = "تمت الإضافة بنجاح",
                cartCount = cart.Count,
                cartTotal = cart.Sum(c => c.SubTotal)
            });
        }

        // POST: Order/UpdateCartItem - تحديث كمية عنصر
        [HttpPost]
        public IActionResult UpdateCartItem(int productId, int quantity)
        {
            if (quantity < 1)
            {
                return Json(new { success = false, message = "الكمية يجب أن تكون أكبر من صفر" });
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItemVm>>(CartSessionKey);
            if (cart == null)
            {
                return Json(new { success = false, message = "السلة فارغة" });
            }

            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item == null)
            {
                return Json(new { success = false, message = "المنتج غير موجود في السلة" });
            }

            // تحقق من وجود المنتج في قاعدة البيانات (اختياري لكن مستحسن)
            var product = _context.Products.Find(productId);
            if (product == null)
            {
                return Json(new { success = false, message = "المنتج غير موجود بقاعدة البيانات" });
            }

            // حدث الكمية فقط — لا تعيّن SubTotal لأن الخاصية قراءة فقط
            item.Quantity = quantity;

            // احفظ السلة في السيشن بعد التعديل
            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);

            // احسب الـ subtotal محليًا لإرجاعه في الـ JSON
            var itemSubTotal = item.UnitPrice * item.Quantity;

            return Json(new
            {
                success = true,
                itemSubTotal = itemSubTotal,
                cartTotal = cart.Sum(c => c.SubTotal),
                cartCount = cart.Sum(c => c.Quantity)
            });
        }


        // POST: Order/RemoveFromCart - حذف عنصر من السلة
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItemVm>>(CartSessionKey);
            if (cart == null)
            {
                return Json(new { success = false, message = "السلة فارغة" });
            }

            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            }

            return Json(new
            {
                success = true,
                cartCount = cart.Count,
                cartTotal = cart.Sum(c => c.SubTotal)
            });
        }

        // POST: Order/PlaceOrder - إتمام الطلب
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(decimal? discount, decimal? tax)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItemVm>>(CartSessionKey);

            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "السلة فارغة";
                return RedirectToAction(nameof(Create));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // إنشاء رقم طلب فريد
                var orderNumber = $"ORD-{DateTime.Now:yyyyMMddHHmmss}";

                // حساب الإجماليات
                var subtotal = cart.Sum(c => c.SubTotal);
                var taxAmount = tax ?? 0;
                var discountAmount = discount ?? 0;
                var total = subtotal + taxAmount - discountAmount;

                // إنشاء الطلب
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    CreatedAt = DateTime.Now,
                    SubTotal = subtotal,
                    Tax = taxAmount,
                    Discount = discountAmount,
                    TotalAmount = total,
                    Printed = false,
                    OrderItems = new List<OrderItem>()
                };

                // إضافة عناصر الطلب وتحديث المخزون
                foreach (var cartItem in cart)
                {
                    var product = await _context.Products.FindAsync(cartItem.ProductId);
                    if (product == null)
                    {
                        throw new Exception($"المنتج {cartItem.ProductName} غير موجود");
                    }

                    

                    // إضافة عنصر الطلب
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice,
                        SubTotal = cartItem.SubTotal
                    });
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // مسح السلة
                HttpContext.Session.Remove(CartSessionKey);

                TempData["Success"] = "تم إنشاء الطلب بنجاح";
                return RedirectToAction(nameof(Receipt), new { id = order.Id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = $"حدث خطأ: {ex.Message}";
                return RedirectToAction(nameof(Create));
            }
        }

        // GET: Order/Receipt - عرض الفاتورة
        public async Task<IActionResult> Receipt(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Order/Index - قائمة الطلبات
        public async Task<IActionResult> Index(string? orderNumber, DateTime? from, DateTime? to)
        {
            var ordersQuery = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product) // ✅ أضف دي عشان تحمل المنتج
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(orderNumber))
            {
                ordersQuery = ordersQuery.Where(o => o.OrderNumber.Contains(orderNumber));
            }

            if (from.HasValue)
            {
                ordersQuery = ordersQuery.Where(o => o.CreatedAt >= from.Value);
            }

            if (to.HasValue)
            {
                var toEndOfDay = to.Value.Date.AddDays(1).AddTicks(-1);
                ordersQuery = ordersQuery.Where(o => o.CreatedAt <= toEndOfDay);
            }

            var orders = await ordersQuery
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            ViewBag.OrderNumber = orderNumber;
            ViewBag.FromDate = from?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = to?.ToString("yyyy-MM-dd");

            return View(orders);
        }


        // POST: Order/MarkPrinted - تحديث حالة الطباعة
        [HttpPost]
        public async Task<IActionResult> MarkPrinted(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return Json(new { success = false, message = "الطلب غير موجود" });
            }

            order.Printed = true;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "تم تحديث حالة الطباعة" });
        }

        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
            return RedirectToAction(nameof(Create));
        }
    }
}
