using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZimmetTakip.Web.Models;
using ZimmetTakip.Web.ViewModels;

namespace ZimmetTakip.Web.Controllers;

// "Profilim" sayfası: giriş yapan kullanıcı KENDİ bilgilerini görür, ad soyad / departman
// bilgisini düzenler ve parolasını değiştirir. Tüm giriş yapmış kullanıcılar (Admin ve User) erişebilir.
// Güvenlik: kullanıcı id'si hiçbir action'da URL'den alınmaz; cookie'deki NameIdentifier claim'inden okunur.
[Authorize]
public class ProfileController : Controller
{
    private readonly ZimmetDbContext _context;

    // Veritabanı bağlamı (DbContext) dependency injection ile alınır
    public ProfileController(ZimmetDbContext context)
    {
        _context = context;
    }

    // GET /Profile
    // Kullanıcının ad soyad, e-posta, departman, rol ve kayıt tarihi bilgilerini gösterir.
    public async Task<IActionResult> Index()
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return NotFound();
        }

        // Entity'den sadece gösterilecek alanları ViewModel'e aktar
        var model = new ProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email,
            Department = user.Department,
            RoleName = user.Role.RoleName,
            CreatedAt = user.CreatedAt
        };

        return View(model);
    }

    // GET /Profile/Edit
    // Bilgi düzenleme formunu mevcut ad soyad ve departman ile doldurarak gösterir.
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return NotFound();
        }

        var model = new ProfileEditViewModel
        {
            FullName = user.FullName,
            Department = user.Department,
            Email = user.Email,
            RoleName = user.Role.RoleName
        };

        return View(model);
    }

    // POST /Profile/Edit
    // Sadece ad soyad ve departmanı kaydeder (e-posta ve rol formdan alınmaz, değiştirilemez).
    // Ad değiştiği için kullanıcı yeniden giriş yaptırılır; böylece navbar'daki ad hemen güncellenir.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileEditViewModel model)
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return NotFound();
        }

        // Form kurallarına uymayan veri geldiyse gösterim alanlarını doldurup formu hatalarla geri göster
        if (!ModelState.IsValid)
        {
            model.Email = user.Email;
            model.RoleName = user.Role.RoleName;
            return View(model);
        }

        // Yalnızca izin verilen iki alanı güncelle ve kaydet
        user.FullName = model.FullName.Trim();
        user.Department = string.IsNullOrWhiteSpace(model.Department) ? null : model.Department.Trim();
        await _context.SaveChangesAsync();

        // Cookie'deki Name claim'i giriş anında yazıldığı için eski adı taşır.
        // Aynı claim'lerle (yeni adla) tekrar SignIn yapılarak cookie yenilenir.
        await SignInAgainAsync(user);

        // Başarı mesajını bir sonraki sayfaya taşı (_Alerts ile gösterilir) ve profile dön
        TempData["SuccessMessage"] = "Bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Profile/ChangePassword
    // Parola değiştirme formunu gösterir.
    [HttpGet]
    public IActionResult ChangePassword()
    {
        return View();
    }

    // POST /Profile/ChangePassword
    // Mevcut parolayı BCrypt ile doğrular; doğruysa yeni parolayı hash'leyip kaydeder.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        // Form kurallarına uymayan veri geldiyse formu hatalarla birlikte geri göster
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await GetCurrentUserAsync();
        if (user == null)
        {
            return NotFound();
        }

        // Girilen mevcut parola, veritabanındaki hash ile eşleşmiyorsa hata ver
        if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, user.PasswordHash))
        {
            ModelState.AddModelError(nameof(model.CurrentPassword), "Mevcut parola hatalı.");
            return View(model);
        }

        // Yeni parola düz metin değil, BCrypt hash'i olarak saklanır
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Parolanız değiştirildi.";
        return RedirectToAction(nameof(Index));
    }

    // Giriş yapan kullanıcıyı NameIdentifier claim'indeki id ile, rol bilgisiyle birlikte getirir
    private async Task<User?> GetCurrentUserAsync()
    {
        int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        return await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserId == currentUserId);
    }

    // Kullanıcının güncel bilgileriyle cookie'yi yeniden oluşturur (Login'deki claim'lerin aynısı)
    private async Task SignInAgainAsync(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.RoleName)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }
}
