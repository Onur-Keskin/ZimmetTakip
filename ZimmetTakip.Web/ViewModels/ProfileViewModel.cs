namespace ZimmetTakip.Web.ViewModels;

// "Profilim" sayfasında gösterilen bilgiler (sadece gösterim, form değildir).
public class ProfileViewModel
{
    // Ad soyad (users.full_name)
    public string FullName { get; set; } = string.Empty;

    // E-posta (users.email)
    public string Email { get; set; } = string.Empty;

    // Departman (users.department - boş olabilir)
    public string? Department { get; set; }

    // Rol adı (roles.role_name); ekranda RoleHelper ile Türkçe gösterilir
    public string RoleName { get; set; } = string.Empty;

    // Kayıt tarihi (users.created_at)
    public DateTime CreatedAt { get; set; }
}
