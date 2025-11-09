using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Restaurant_POS.Models;

namespace Restaurant_POS.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Product/Index
        public async Task<IActionResult> Index(int? categoryId)
        {
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", categoryId);


            var products = _context.Products
                .Include(p => p.Category)
         
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                products = products.Where(p => p.CategoryId == categoryId);
            }
            products = products
    .OrderByDescending(p => p.IsActive);

            return View(await products.OrderBy(p => p.Name).ToListAsync());
        }

        // GET: Product/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["Error"] = string.Join(" | ", errors);
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(product);
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(imageFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("", "يُسمح فقط بملفات الصور (jpg, jpeg, png, gif)");
                        ViewBag.Categories = await _context.Categories.ToListAsync();
                        return View(product);
                    }

                    if (imageFile.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "حجم الملف يجب أن يكون أقل من 5 ميجابايت");
                        ViewBag.Categories = await _context.Categories.ToListAsync();
                        return View(product);
                    }

                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid().ToString() + extension;
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    product.ImagePath = "/images/products/" + fileName;
                }

                product.CreatedAt = DateTime.Now;
                _context.Add(product);
                await _context.SaveChangesAsync();

                TempData["Success"] = "تم إضافة المنتج بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "حدث خطأ أثناء رفع الصورة: " + ex.Message);
                ViewBag.Categories = await _context.Categories.ToListAsync();
                return View(product);
            }
        }


        // GET: Product/Edit
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id)
                return NotFound();

            // تحميل الفئات قبل أي تحقق (عشان لو حصل خطأ validation)
            ViewBag.Categories = await _context.Categories.ToListAsync();

            if (!ModelState.IsValid)
                return View(product);

            try
            {
                // الحصول على المنتج الأصلي بدون تتبع
                var existingProduct = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                if (existingProduct == null)
                    return NotFound();

                // 🔹 لو فيه صورة جديدة
                if (imageFile != null && imageFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(imageFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("", "يُسمح فقط بملفات الصور (jpg, jpeg, png, gif)");
                        return View(product);
                    }

                    if (imageFile.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("", "حجم الملف يجب أن يكون أقل من 5 ميجابايت");
                        return View(product);
                    }

                    // 🔹 تحديد مسار الصور داخل wwwroot
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    // 🔹 حذف الصورة القديمة (لو موجودة)
                    if (!string.IsNullOrEmpty(existingProduct.ImagePath))
                    {
                        var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingProduct.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            try
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                            catch
                            {
                                // تجاهل الخطأ لو الصورة القديمة مستخدمة أو محمية
                            }
                        }
                    }

                    // 🔹 حفظ الصورة الجديدة
                    var fileName = Guid.NewGuid().ToString() + extension;
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    product.ImagePath = "/images/products/" + fileName;
                }
                else
                {
                    // 🔹 الإبقاء على الصورة القديمة
                    product.ImagePath = existingProduct.ImagePath;
                }

                // 🔹 الحفاظ على تاريخ الإنشاء القديم
                product.CreatedAt = existingProduct.CreatedAt;

                _context.Update(product);
                await _context.SaveChangesAsync();

                TempData["Success"] = "تم تحديث المنتج بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(p => p.Id == product.Id))
                    return NotFound();
                else
                    throw;
            }
        }

        // GET: Product/Delete
 
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // بدل الحذف هنوقفه
            product.IsActive = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تعطيل المنتج بنجاح";
            return RedirectToAction(nameof(Index));
        }


        // GET: Product/Details
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}

