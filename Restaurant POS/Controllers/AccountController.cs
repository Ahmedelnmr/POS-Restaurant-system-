using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant_POS.Models;
using System.Security.Cryptography;
using System.Text;

namespace Restaurant_POS.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

    
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") == "true")
            {
                return RedirectToAction("Create", "Order");
            }

            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "الرجاء إدخال اسم المستخدم وكلمة المرور";
                return View();
            }

           
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                ViewBag.Error = "اسم المستخدم أو كلمة المرور غير صحيحة";
                return View();
            }

            // التحقق من كلمة المرور
            var hashedPassword = password;
            if (user.PasswordHash != hashedPassword)
            {
                ViewBag.Error = "اسم المستخدم أو كلمة المرور غير صحيحة";
                return View();
            }

            HttpContext.Session.SetString("IsLoggedIn", "true");
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetInt32("UserId", user.Id);

         
            return RedirectToAction("Create", "Order");
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "تم تسجيل الخروج بنجاح";
            return RedirectToAction(nameof(Login));
        }

        // Helper method لتشفير كلمة المرور
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        // GET: Account/ChangePassword (اختياري)
        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction(nameof(Login));
            }

            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            if (HttpContext.Session.GetString("IsLoggedIn") != "true")
            {
                return RedirectToAction(nameof(Login));
            }

            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "الرجاء ملء جميع الحقول";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "كلمة المرور الجديدة غير متطابقة";
                return View();
            }

            if (newPassword.Length < 5)
            {
                ViewBag.Error = "كلمة المرور يجب أن تكون 5 أحرف على الأقل";
                return View();
            }

            var userId = HttpContext.Session.GetInt32("UserId");
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            // التحقق من كلمة المرور الحالية
            var hashedCurrentPassword = HashPassword(currentPassword);
            if (user.PasswordHash != hashedCurrentPassword)
            {
                ViewBag.Error = "كلمة المرور الحالية غير صحيحة";
                return View();
            }

            // تحديث كلمة المرور
            user.PasswordHash = HashPassword(newPassword);
            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تغيير كلمة المرور بنجاح";
            return RedirectToAction("Create", "Order");
        }
    }
}
