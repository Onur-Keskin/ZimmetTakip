using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ZimmetTakip.Web.ViewModels;

// Kullanıcının kendi bilgilerini düzenleme formu.
// Sadece ad soyad ve departman değiştirilebilir; e-posta ve rol bilgi amaçlı gösterilir.
public class ProfileEditViewModel
{
    // Ad soyad (users.full_name - en fazla 100 karakter, kayıttaki kuralla aynı)
    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    // Departman (users.department - isteğe bağlı)
    [StringLength(100, ErrorMessage = "Departman en fazla 100 karakter olabilir.")]
    [Display(Name = "Departman")]
    public string? Department { get; set; }

    // Sadece gösterim alanları: formdan gelmez, her seferinde veritabanından doldurulur
    [ValidateNever]
    public string Email { get; set; } = string.Empty;

    [ValidateNever]
    public string RoleName { get; set; } = string.Empty;
}
