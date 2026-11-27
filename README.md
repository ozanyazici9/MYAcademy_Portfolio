# MYAcademy Portfolio

ASP.NET Core MVC ile geliştirilmiş, yönetilebilir kişisel portfolyo sitesi. Ziyaretçiler projeleri, becerileri, sertifikaları ve iletişim bilgilerini görür. Tüm içerik, **ASP.NET Core Identity** ile korunan Admin panelinden yönetilir.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-SQL%20Server-blue)
![Identity](https://img.shields.io/badge/Auth-ASP.NET%20Core%20Identity-green)

🌐 **Canlı Demo:** [ozanyazici.com.tr](https://ozanyazici.com.tr/)

## Özellikler

### Ziyaretçi tarafı
- Hero, hakkımda, projeler, beceriler ve sertifikalar bölümleri
- İletişim formu
- **CV indir** butonu (aktif olan CV sunulur)

### Admin paneli (`/Admin`)
- Identity ile cookie tabanlı giriş, yetkisiz kullanıcılar login sayfasına yönlendirilir
- Hatalı denemelerde hesap kilitleme (brute force koruması)
- Proje, kategori, teknoloji, beceri, sertifika ve iletişim bilgisi CRUD işlemleri
- Kayıtları tek tıkla **Aktif / Pasif** yapma
- Proje görseli yükleme
- PDF formatında CV yükleme, birden fazla CV arasından aktif olanı seçme
- Gelen mesajları listeleme

## Teknolojiler

| Katman | Teknoloji |
|---|---|
| Framework | .NET 10, ASP.NET Core MVC (Areas) |
| Veri erişimi | Entity Framework Core, SQL Server |
| Kimlik doğrulama | ASP.NET Core Identity (`IdentityDbContext<AppUser>`) |
| Arayüz | Razor, Bootstrap, Bootstrap Icons |

## Ekran Görüntüleri

<!-- Her görselin altındaki başlığı, görselin gerçekte neyi gösterdiğine göre düzenle -->

| | |
|---|---|
| ![Ekran 1](https://github.com/user-attachments/assets/2f060e18-a7a9-4908-97d6-158297e3a73d) | ![Ekran 2](https://github.com/user-attachments/assets/f48d93ff-a0c8-45d3-9b34-3e4f9c7b7bff) |
| **Ekran 1 başlığı** | **Ekran 2 başlığı** |
| ![Ekran 3](https://github.com/user-attachments/assets/b737a205-7ae0-4d8a-b9cf-1fd9e2c012f1) | ![Ekran 4](https://github.com/user-attachments/assets/db9963f6-dbf1-4be4-ae34-c1892e43a46a) |
| **Ekran 3 başlığı** | **Ekran 4 başlığı** |
| ![Ekran 5](https://github.com/user-attachments/assets/00672567-9ed9-410c-9c8a-48a7ef57d983) | ![Ekran 6](https://github.com/user-attachments/assets/b095cfa2-ea8a-48d9-82e3-5c1bd5ea3fd2) |
| **Ekran 5 başlığı** | **Ekran 6 başlığı** |
| ![Ekran 7](https://github.com/user-attachments/assets/532e003f-85a3-444d-94a9-90bc54933494) | |
| **Ekran 7 başlığı** | |

## Proje Yapısı

```
MYAcademy_Portfolio/
├── Areas/
│   └── Admin/
│       ├── Controllers/     # Account, Project, Common ...
│       ├── Models/          # LoginViewModel vb.
│       └── Views/
├── Controllers/             # Ziyaretçi tarafı
├── Models/ (Entities)       # Project, Skill, Technology, Certificate, AppUser ...
├── Context/                 # PortfolioContext (IdentityDbContext<AppUser>)
├── Views/
└── wwwroot/                 # img, CV dosyaları, css, js
```

## Kurulum

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server veya SQL Server Express
- Visual Studio 2022+ veya VS Code

### Adımlar

1. Projeyi klonla:
   ```bash
   git clone https://github.com/ozanyazici9/MYAcademy_Portfolio.git
   cd MYAcademy_Portfolio
   ```

2. Bağlantı cümlesini kendi ortamına göre düzenle (`PortfolioContext` ya da `appsettings.json`):
   ```
   Server=.\SQLEXPRESS;Database=PortfolioDbNight;Trusted_Connection=True;TrustServerCertificate=True
   ```

3. Veritabanını oluştur:
   ```bash
   dotnet ef database update
   ```
   Package Manager Console kullanıyorsan: `Update-Database`

4. Admin kullanıcısı için bilgileri User Secrets ile tanımla (şifreyi repoya koyma):
   ```bash
   dotnet user-secrets set "AdminUser:Email" "admin@example.com"
   dotnet user-secrets set "AdminUser:Password" "GucluBirSifre123"
   ```

5. Çalıştır:
   ```bash
   dotnet run
   ```
   Admin paneli: `https://localhost:<port>/Admin/Account/Login`

## Güvenlik Notları

- Herkese açık kayıt (Register) sayfası yoktur, admin kullanıcısı seed ile oluşturulur.
- Admin controller'ları `[Authorize]` ile korunur, login action'ları `[AllowAnonymous]`'dır.
- Cookie `HttpOnly` ve `Secure` olarak ayarlıdır, 5 hatalı girişte hesap geçici kilitlenir.

## Yol Haritası

- [ ] Silme ve durum değiştirme işlemlerini POST + AntiForgery'ye taşımak
- [ ] Çoklu dil desteği
- [ ] Liste sayfalarında arama ve sayfalama

## İletişim

**Ozan Yazıcı**
Web: [ozanyazici.com.tr](https://ozanyazici.com.tr/)
GitHub: [@ozanyazici9](https://github.com/ozanyazici9)

---

⭐ Projeyi beğendiysen yıldız vermeyi unutma.