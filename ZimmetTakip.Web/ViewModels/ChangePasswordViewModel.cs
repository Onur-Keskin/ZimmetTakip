using System.ComponentModel.DataAnnotations;

namespace ZimmetTakip.Web.ViewModels;

// Parola değiştirme formu: mevcut parola + yeni parola + yeni parola tekrarı.
public class ChangePasswordViewModel
{
    // Mevcut parola (veritabanındaki BCrypt hash'i ile karşılaştırılır)
    [Required(ErrorMessage = "Mevcut parola alanı zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mevcut Parola")]
    public string CurrentPassword { get; set; } = string.Empty;

    // Yeni parola (en az 6 karakter; kayıt formundaki kuralla aynı)
    [Required(ErrorMessage = "Yeni parola alanı zorunludur.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Parola en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Parola")]
    public string NewPassword { get; set; } = string.Empty;

    // Yeni parola tekrarı (NewPassword alanıyla aynı olmalı)
    [Required(ErrorMessage = "Yeni parola tekrarı zorunludur.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Parolalar eşleşmiyor.")]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Parola (Tekrar)")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
