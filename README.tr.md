<p align="right">🇹🇷 Türkçe · <a href="README.md">🇬🇧 English</a></p>

# ArchiArk

Bir mimarlık ofisi için geliştirilmiş, **katmanlı mimariye** sahip tam yığın (full-stack) .NET 9 web uygulaması: halka açık kurumsal site (projeler, hizmetler, haberler, ekip, iletişim) ve rol/izin tabanlı bir **yönetim paneli**.

🌐 **Canlı demo:** <https://archiark.fatihaltuntas.com>

> **Not:** Bu proje bir pratik projesidir. Erhan Gündüz'ün Udemy'deki [.NET 9 API & MVC N-Layered Best Practices Mimari Geliştirme](https://www.udemy.com/course/net-9-api-mvc-n-layered-best-practices-mimari-gelistirme/) kursunu takip ederek geliştirdim. Kursun mimari omurgasını (katmanlar, repository/Unit of Work, Result Pattern, doğrulama, kimlik doğrulama vb.) uyguladım; kursun şablonu yerine **kendi HTML şablonumu** kullandım ve kursun kapsamı dışında **kendi eklediğim** pek çok özellik var. Hangisinin nereden geldiği [aşağıda](#kurs-ve-kapsam) ayrıca belirtilmiştir.

### 🎬 Tanıtım videosu (60 sn)

Canlı sitenin ve yönetim panelinin kullanım turu. Videoyu oynatmak için görsele tıklayın.

[![ArchiArk kullanım turu](assets/demo/tour.jpg)](assets/demo/tour.mp4)

<sub>Müzik: Sascha Ende, [ende.app](https://ende.app/en) (CC BY 4.0)</sub>

<!-- Görsel: Ana sayfa ekran görüntüsü. Örnek: ![Ana sayfa](assets/screenshots/home.png) -->

<!-- Görsel: Admin paneli (dashboard) ekran görüntüsü. Örnek: ![Admin paneli](assets/screenshots/admin-dashboard.png) -->

---

## İçindekiler

- [Kurs ve kapsam](#kurs-ve-kapsam)
- [Öne çıkanlar](#öne-çıkanlar)
- [Mimari](#mimari)
- [Teknoloji yığını](#teknoloji-yığını)
- [Uygulanan best practice'ler](#uygulanan-best-practiceler)
- [Derinlemesine](#derinlemesine)
- [Yerelde çalıştırma](#yerelde-çalıştırma)
- [Yayına alma (CI/CD)](#yayına-alma-cicd)
- [Bilinen eksikler](#bilinen-eksikler)

---

## Kurs ve kapsam

Kurs; EF Core veri katmanını iş mantığından ayırmayı, .NET'te API ve MVC ile "best practices" seviyesinde N-Tier mimari kurmayı, modülerlik ve ölçeklenebilirliği öğretmeyi hedefliyor. Projede kullandığım yapıları kaynağına göre ayırdım:

**📘 Kurstan takip ettiklerim**
- Katmanlı (N-Tier) çözüm yapısı: Entity → DataAccess → Business → API ve ayrı bir MVC arayüz
- Generic repository ve Unit of Work, soft delete ve audit interceptor
- Result Pattern, DTO ayrımı, FluentValidation, Mapster, Scrutor ile otomatik DI kaydı
- ASP.NET Core Identity, JWT ve cookie ile kimlik doğrulama, rol yönetimi, yönetim paneli girişi
- API controller'ları ve MVC yönetim paneli (14 varlık için CRUD), görsel yükleme (S3)
- Genel sayfaların **ViewComponent** ile bileşenlere ayrılması

**⭐ Kursta olmayıp kendi eklediklerim**
- **Genel site:** kendi HTML şablonumla ana sayfa, hakkımızda, hizmetler, projeler, haberler, iletişim; filtreleme, sayfalama, SEO dostu adresler
- **İnce taneli izin sistemi:** panelden düzenlenebilir rol × izin matrisi, controller adı + HTTP metodundan izin türetme, salt-okunur Demo rolü
- **Ziyaretçi hesapları:** ayrı Admin/Site cookie şemaları, yalnızca giriş yapmış ziyaretçilerin yorum yazması, yönetici yanıtı, okunmamış mesaj/yorum sayaçları
- **Dayanıklılık:** API kapalıyken sitenin bölüm bazlı yedek görünümlerle ayakta kalması, zaman aşımı ve hızlı başarısızlık
- **SEO:** meta/Open Graph/canonical etiketleri, sitemap, robots
- **Canlıya alma:** Docker imajları, GitHub Actions ile otomatik dağıtım (kısıtlı SSH anahtarı), reverse proxy (Caddy), otomatik veritabanı yedeği
- Hesap kilitleme, Türkçe Identity hata mesajları, profil/parola değiştirme

Aşağıdaki tablolarda ve bölümlerde bu ayrım **Kurs** / **Ekstra** etiketleriyle de işaretlidir.

---

## Öne çıkanlar

**Halka açık site**
- Ana sayfa, hakkımızda, hizmetler (+ detay), projeler (+ detay, ilgili projeler), haberler (+ detay, yorumlar), iletişim formu
- Kategori, etiket ve arama ile filtreleme; sayfalama
- Ziyaretçi kaydı/girişi; yalnızca giriş yapmış ziyaretçiler yorum yazabilir
- SEO: sayfa başına başlık/açıklama, canonical, Open Graph/Twitter etiketleri, `sitemap.xml`, `robots.txt`
- API yavaş veya kapalıyken bile site çökmez, ilgili bölümler kendini gizler (bkz. [Dayanıklılık](#dayanıklılık-api-kapalıyken-site-ayakta-kalır))

**Yönetim paneli**
- 14 varlık için tam CRUD: hakkımızda, banner, hizmet, proje, haber, kategori, etiket, ekip, referans, iletişim bilgisi, sosyal bağlantı, mesaj, yorum vb.
- **Rol bazlı, panelden düzenlenebilir izin matrisi** (modül × Görüntüle/Oluştur/Düzenle/Sil)
- Okunmamış mesaj/yorum sayaçları, yorumlara yönetici yanıtı, görsel yükleme (S3), zengin metin editörü
- Salt-okunur **Demo** rolü: ziyaretçilerin paneli güvenle gezebilmesi için

### Yönetim panelini deneyin

Panele salt-okunur **Demo** hesabıyla girebilirsiniz. Bu hesap yalnızca görüntüleme yapabilir: kullanıcıları, rolleri, yorumları ve mesajları göremez, hiçbir kaydı değiştiremez ve parolasını değiştiremez.

| | |
|---|---|
| Panel | <https://archiark.fatihaltuntas.com/Admin> |
| E-posta | `<DEMO_EPOSTA>` |
| Parola | `<DEMO_PAROLA>` |

<!-- Görsel: İzin matrisi sayfası. Örnek: ![İzin matrisi](assets/screenshots/permissions.png) -->

---

## Mimari

Bağımlılıklar her zaman **içe doğru** akar. `WebUI` hiçbir katmana doğrudan referans vermez; API'yi yalnızca HTTP üzerinden tüketir.

```mermaid
flowchart LR
    subgraph Solution
        API[ArchiArk.API] --> Business[ArchiArk.Business]
        Business --> DataAccess[ArchiArk.DataAccess]
        DataAccess --> Entity[ArchiArk.Entity]
    end
    WebUI[ArchiArk.WebUI<br/>MVC] -. HTTP / JWT .-> API
```

| Katman | Sorumluluk |
|---|---|
| **Entity** | Saf varlık sınıfları, ortak `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`, `IsDeleted`), enum'lar, Identity kullanıcı/rol |
| **DataAccess** | EF Core `DbContext`, generic repository, Unit of Work, soft-delete/audit interceptor, DI kaydı |
| **Business** | DTO'lar, servisler, FluentValidation doğrulayıcıları, Mapster eşlemeleri, `BaseResult<T>`, JWT ve izin üretimi |
| **API** | İnce controller'lar, JWT doğrulama, yetkilendirme filtreleri, OpenAPI/Scalar |
| **WebUI** | Yönetim paneli (Area) + halka açık site, API'ye tipli `HttpClient`'larla bağlanır, cookie kimlik doğrulama |

### Canlı ortam topolojisi

```mermaid
flowchart LR
    Browser((Tarayıcı)) -->|HTTPS| Caddy[Caddy<br/>reverse proxy + otomatik TLS]
    Caddy --> Web[archiark-web<br/>WebUI]
    Web -->|iç ağ, JWT| Api[archiark-api]
    Api --> Db[(SQL Server)]
    Api --> S3[(AWS S3<br/>görseller)]
```

Tarayıcı API'ye hiç ulaşmaz. API'nin herkese açık bir adresi yoktur; yalnızca WebUI ile aynı iç Docker ağında durur.

---

## Teknoloji yığını

| Alan | Teknoloji |
|---|---|
| Platform | .NET 9, ASP.NET Core (Web API + MVC/Razor) |
| Veri | Entity Framework Core 9, SQL Server |
| Kimlik | ASP.NET Core Identity, JWT Bearer, cookie kimlik doğrulama |
| Doğrulama / Eşleme | FluentValidation, Mapster |
| DI | Scrutor (assembly tarama ile otomatik kayıt) |
| Dosya depolama | AWS S3 |
| API dokümantasyonu | OpenAPI + Scalar |
| Yönetim paneli arayüzü | Tabler (Bootstrap tabanlı), tom-select, HugeRTE, list.js |
| Genel site arayüzü | Kendi HTML/SCSS şablonum (Bootstrap) |
| Konteyner / CI-CD | Docker (çok aşamalı, non-root), GitHub Actions, GHCR |
| Sunucu | Ubuntu VPS, Caddy, SQL Server 2022 (Docker) |

---

## Uygulanan best practice'ler

Her madde için kısa özet; ayrıntılar [Derinlemesine](#derinlemesine) bölümünde.

| Konu | Kaynak | Ne yapıldı? |
|---|---|---|
| **Katmanlı mimari / bağımlılık yönü** | Kurs | `API → Business → DataAccess → Entity`; WebUI ayrı bir istemci |
| **Result Pattern** | Kurs | Servisler beklenen hatalar için exception fırlatmaz, `BaseResult<T>` döner; hata türü (`ErrorType`) HTTP durum koduna çevrilir |
| **Repository + Unit of Work** | Kurs | Generic repository kaydetmez; kaydetme tek noktada (`IUnitOfWork`) |
| **Soft delete + audit** | Kurs | `SaveChangesInterceptor` silmeyi `IsDeleted = true`'ya çevirir, `CreatedAt/UpdatedAt` otomatik; global query filter ile silinenler görünmez |
| **DTO ayrımı / over-posting koruması** | Kurs | Create/Update/Result DTO'ları ayrı; yalnızca Result `BaseDto`'dan türer |
| **Doğrulama** | Kurs | Her varlık için FluentValidation; hata mesajları Türkçe |
| **DRY** | Kurs | Otomatik DI taraması; admin tarafında generic `CrudService` ve `CrudController` iskeleti |
| **Güvenli varsayılan yetkilendirme** | Kurs + Ekstra | Global `AuthorizeFilter`; her endpoint varsayılan olarak kapalı, açık olanlar `[AllowAnonymous]` ile işaretli |
| **İzin tabanlı erişim** | Ekstra | Controller adı + HTTP metodundan izin türetilir, tanımsız her şey reddedilir |
| **Kimlik güvenliği** | Kurs + Ekstra | Hesap kilitleme, kullanıcı numaralandırmayı önleyen aynı hata mesajı, `ClockSkew = 0`, ayrı Admin/Site cookie şemaları |
| **Gizli bilgi yönetimi** | Kurs | Geliştirmede User Secrets, canlıda ortam değişkenleri; repoda gizli bilgi yok |
| **Dayanıklılık** | Ekstra | Zaman aşımı, hızlı başarısızlık, bölüm bazlı yedek (fallback) görünümler |
| **Performans** | Ekstra | Sunucu tarafı sayfalama ve sayım, layout verisi için önbellek |
| **SEO** | Ekstra | Meta/OG etiketleri, canonical, sitemap, robots, panel için `noindex` |
| **Container ve CI/CD** | Ekstra | Çok aşamalı, non-root imajlar; kısıtlı SSH anahtarıyla otomatik dağıtım |
| **Yedekleme** | Ekstra | Geceleyin otomatik veritabanı yedeği, 7 gün saklama |

---

## Derinlemesine

<details>
<summary><b>Result Pattern ve hata yönetimi</b></summary>

Servisler beklenen hatalarda (kayıt yok, doğrulama hatası, çakışma) exception fırlatmaz:

```csharp
BaseResult<T>.Success(data)
BaseResult.Success()
BaseResult<T>.Fail("Mesaj", ErrorType.NotFound)
BaseResult<T>.Fail(validationResult.Errors)   // FluentValidation hataları
```

Her hata bir `ErrorType` taşır (`NotFound`, `Validation`, `Conflict`, `Unauthorized`). API'deki tek bir yardımcı (`ToActionResult`) bunu `404 / 400 / 409 / 401`'e çevirir. Böylece controller'lar tek satırlık ve ince kalır:

```csharp
[HttpGet("{id:guid}")]
public async Task<ActionResult<BaseResult<ResultNewsDto>>> GetById(Guid id)
    => ToActionResult(await newsService.GetByIdAsync(id));
```

**Neden?** Exception'lar beklenen iş akışı için pahalı ve okunması zordur; sonuç nesnesi hatayı tipli bir veri haline getirir.
**Takas:** Her servis metodunun dönüş tipini sarmak gerekir.
</details>

<details>
<summary><b>Veri erişimi: Repository, Unit of Work, soft delete</b></summary>

- `IGenericRepository<T>` yalnızca değişiklikleri **izler**, kaydetmez. Kaydetme `IUnitOfWork.SaveChangesAsync()` ile tek noktadan yapılır; birden fazla repository'deki değişiklik tek işlemde kaydolur.
- `AuditDbContextInterceptor`, `Added/Modified` durumdaki kayıtlara tarih damgası basar ve `Deleted` durumunu **soft delete'e** çevirir. Yani `Delete()` hiçbir zaman satırı fiziksel olarak silmez.
- `AppDbContext`, tüm `BaseEntity` türlerine yansıma (reflection) ve expression tree ile **global bir `!IsDeleted` filtresi** uygular. Yeni bir varlık eklendiğinde ayrıca bir şey yapmak gerekmez.
- İlişkili kayıtlar (örn. bir haberin yorumları, bir ekip üyesinin sosyal bağlantıları) üst kayıttan önce soft delete edilir.

**Takas:** Soft delete'te tablo büyür ve benzersizlik kısıtları dikkatli ele alınmalıdır.
</details>

<details>
<summary><b>Otomatik DI kaydı (Scrutor)</b></summary>

Her katman kendi `Add<...>Ext` genişletme metodunu sunar. Scrutor, boş bir `...Assembly` işaretçi sınıfı üzerinden assembly'yi tarar:

- DataAccess: adı `Repository` ile biten sınıflar, `IUnitOfWork`, açık generic `IGenericRepository<>`
- Business: adı `Service` ile biten sınıflar ve tüm FluentValidation doğrulayıcıları

Yeni bir servis/validator için **elle kayıt gerekmez**; adlandırma kuralına uymak yeterlidir. Hepsi `Scoped` yaşam süresindedir (DbContext'e bağlı olduklarından Singleton olmamalıdır).
</details>

<details>
<summary><b>DTO tasarımı ve doğrulama</b></summary>

- Her varlık için `Create…Dto`, `Update…Dto`, `Result…Dto` ayrıdır. Yalnızca Result DTO'su `Id/CreatedAt/UpdatedAt` taşır; Create/Update'in `Id`/`IsDeleted` gibi alanlara sahip olmaması **over-posting** saldırılarını engeller.
- FluentValidation doğrulayıcıları entity üzerinde çalışır; ortak kurallar (URL doğrulama gibi) `RuleBuilderExtensions` içinde toplanmıştır.
- Mapster ile eşleme yapılır; ilişkili alanlar (kategori adı, etiket listesi gibi) `IRegister` sınıflarıyla yapılandırılır.
- Çok-a-çok ilişkilerde (haber–etiket, proje–hizmet) servis, tüm kimliklerin var olduğunu doğrular, koleksiyonu temizleyip yeniden ekler.
- Kategori/etiket gibi kayıtların **kullanımdaysa silinmesi engellenir** (`Conflict`).
</details>

<details>
<summary><b>Kimlik doğrulama ve yetkilendirme</b> (Kurs + Ekstra: izin matrisi, ayrı cookie şemaları)</summary>

*Kurs kapsamında: Identity, JWT, rol yönetimi, panel girişi. Ekstra: izin sistemi, ayrı cookie şemaları, hesap kilitleme, ziyaretçi hesapları.*

**API tarafı**
- ASP.NET Core Identity ile kullanıcı/rol yönetimi; giriş başarılı olunca HMAC-SHA256 imzalı **JWT** üretilir (rol ve izin claim'leri içerir).
- **Güvenli varsayılan:** global `AuthorizeFilter` her endpoint'i kapatır; herkese açık olanlar açıkça `[AllowAnonymous]` ile işaretlenir. `BaseApiController` ek olarak yetki özniteliğini taşır, bu yüzden unutulan bir endpoint açık kalmaz.
- Hesap kilitleme: 5 yanlış parola → 15 dakika kilit. Bilinmeyen e-posta ve yanlış parola **aynı mesajı** döner (kullanıcı numaralandırmayı önlemek için).
- Parola/Identity hata metinleri `TurkishIdentityErrorDescriber` ile Türkçe.

**İzin sistemi (rol bazlı, panelden düzenlenebilir)**
- İzin adları `Modül.Eylem` biçimindedir (`News.Edit`, `Users.View` …). Tek kaynak `PermissionCatalog`'dur.
- İzinler Identity **rol claim'i** olarak saklanır (ek tablo yok). Kullanıcının rollerindeki izinler JWT içinde tek bir `permissions` claim'inde birleştirilir.
- Global `PermissionAuthorizationFilter`, gereken izni **controller adı + HTTP metodundan** türetir (GET/POST/PUT/DELETE → View/Create/Edit/Delete). Eşleşmeyen her istek **reddedilir**; yani yeni bir controller eklenince katalogda tanımlanmadığı sürece kapalı kalır.
- `Admin` rolü tüm kontrolleri geçer; yönetim panelindeki **izin matrisi** ile diğer roller için izinler düzenlenir.
- `[AuthenticatedOnly]` özniteliği, panel izni gerektirmeyen ama giriş isteyen işlemler için (örn. ziyaretçinin yorum yazması).

**WebUI tarafı**
- Admin ve genel site için **iki ayrı cookie şeması** (`AdminCookie`, `SiteCookie`) ve bunları yola göre seçen bir *policy scheme*. Bir ziyaretçinin cookie'si `/Admin` altında hiç tanınmaz.
- Panel girişi, paneli kullanma yetkisi olmayan hesapları reddeder.
- JWT, cookie içinde saklanır ve bir `DelegatingHandler` ile her API isteğine otomatik eklenir; 401'de oturum kapatılıp ilgili girişe yönlendirilir.
- Görünümlerde `User.Can("News.Edit")` ile menü ve butonlar izne göre gizlenir.

**Takas:** İzin değişiklikleri JWT içinde taşındığı için kullanıcı yeniden giriş yapana kadar etkili olmaz.
</details>

<details>
<summary><b>Admin CRUD iskeleti (DRY)</b></summary>

Yönetim panelindeki 14 varlığın tekrar eden kodu iki genel sınıfta toplanmıştır:

- `CrudService<TResult, TCreate, TUpdate>`: GetAll / GetById / Create / Update / Delete ve **koşullu görsel yükleme** (dosya seçilmediyse mevcut görsel korunur). Varlığa özel servis yalnızca endpoint adını verir.
- `CrudController<TResult, TCreate, TUpdate>`: Index / Create / Edit / Delete aksiyonları ve özelleştirme için `virtual` kancalar (`AllowCreate`, `AllowEdit`, `LoadLookupsAsync` …).

Silme işlemi POST'tur ve bir onay penceresiyle yapılır; başarı/hata mesajları `TempData` ile gösterilir. API'den gelen doğrulama hataları bir `ExceptionFilter` ile formun üzerine geri basılır.
</details>

<details>
<summary><b>Genel site ve ViewComponent yaklaşımı</b> (Kurs: ViewComponent yaklaşımı · Ekstra: site, önbellek, filtreleme)</summary>

- Sayfalar **ViewComponent**'lerle bileşenlere ayrılmıştır (banner, hakkımızda, hizmetler, projeler, referanslar, haberler, navbar, footer ...). Her bileşen kendi verisini yükler; veri yoksa bölüm kendini gizler.
- Navbar ve footer verisi (iletişim bilgisi, proje kategorileri) tek bir `SiteInfoProvider` üzerinden yüklenir ve **5 dakika önbelleğe** alınır.
- Sayfa adresleri SEO dostu Türkçe slug'lardır (`/hakkimizda`, `/projeler`, `/haber/{id}` …).
- Form gönderimleri **PRG (Post/Redirect/Get)** desenini izler.
- Yönetici HTML'i (haber/proje açıklamaları) `Html.Raw` ile basılır, yalnızca güvenilir kaynaktan geldiği için.
</details>

<details>
<summary id="dayanıklılık-api-kapalıyken-site-ayakta-kalır"><b>Dayanıklılık: API kapalıyken site ayakta kalır</b> (Ekstra)</summary>

- Tipli `HttpClient`'lara zaman aşımı konur (yükleme için daha uzun).
- Okunamayan gövde ve HTTP 5xx için `ApiUnavailableException` fırlatılır.
- `SafeViewComponent`, tüm ana sayfa/sayfa bileşenlerinin tabanıdır: bağlantı/zaman aşımı/JSON hatalarını yakalar, loglar ve boş bir model ile görünümü çizer; bölüm kendini gizler.
- İstek başına `ApiHealth`, ilk başarısız çağrıdan sonra diğer bileşenlerin **hızlıca başarısız olmasını** sağlar (her biri için tekrar tekrar zaman aşımı beklenmez).
- Tüm sayfa için yedek: `PublicApiFailureFilter`, `503` ile sade bir hata sayfası gösterir.
</details>

<details>
<summary><b>Container, CI/CD ve işletim</b> (Ekstra)</summary>

- **İmajlar:** API ve WebUI için çok aşamalı Dockerfile'lar, non-root kullanıcı, `TZ=Europe/Istanbul`. GHCR'ye `latest` (yalnızca `main`) ve `sha-<7>` etiketleriyle gönderilir.
- **GitHub Actions:** `main`'e push → imajlar build edilip yayınlanır → sunucuya SSH ile bağlanılıp yalnızca `deploy.sh` çalıştırılır. SSH anahtarı sunucuda **forced-command** ile kısıtlıdır; yani GitHub başka hiçbir komut çalıştıramaz. Sunucu host anahtarı sabitlenmiştir (pinned).
- **Ağ:** Yalnızca reverse proxy dışarıya port açar. API'nin herkese açık adresi yoktur.
- **Reverse proxy uyumu:** `UseForwardedHeaders` ilk sırada; `X-Forwarded-Host` bilerek **güvenilmez** bırakılmıştır, `AllowedHosts` ile birlikte host başlığı sahteciliğine karşı korur. WebUI Data Protection anahtarları kalıcı bir volume'da tutulur (aksi halde her yeniden başlatmada oturumlar düşer).
- **Veritabanı:** Uygulama, yalnızca `datareader/datawriter` yetkisi olan ayrı bir SQL kullanıcısıyla bağlanır (`sa` kullanılmaz). Migration'lar bilinçli olarak **elle** çalıştırılır, uygulama başlarken otomatik değil.
- **Yedekleme:** Her gece otomatik `.bak`, 7 gün saklanır.
- **Geri alma:** Sunucudaki `.env` içinde `IMAGE_TAG=sha-<7>` verilerek önceki sürüme dönülür.
- **Gizli bilgiler:** Geliştirmede User Secrets, canlıda yalnızca sunucudaki `.env` (repoya girmez). Gizli bilgiler sadece API konteynerine ulaşır.
</details>

<details>
<summary><b>SEO</b> (Ekstra)</summary>

`<head>` bölümü, her sayfanın içeriğinden `ViewData` üzerinden beslenir: başlık, açıklama (HTML temizlenip kelime sınırında ~160 karaktere kesilir), canonical (sorgu dizesi olmadan), Open Graph ve Twitter etiketleri. `/sitemap.xml` statik sayfaları, aktif hizmetleri, projeleri ve yayınlanmış haberleri listeler. Yönetim ve hesap yolları `robots.txt` ve `X-Robots-Tag: noindex` ile indekslemeden çıkarılır.
</details>

---

## Yerelde çalıştırma

### Gereksinimler

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (LocalDB, Express veya Docker üzerinde)
- (İsteğe bağlı) Görsel yükleme için bir AWS S3 bucket'ı

### 1. Depoyu klonla

```bash
git clone https://github.com/fatihaltuntas0/ArchiArk-Architecture.git
cd ArchiArk-Architecture
```

### 2. Gizli bilgileri tanımla (User Secrets)

Gizli bilgiler repoda tutulmaz. API projesi için:

```bash
cd ArchiArk.API
dotnet user-secrets set "ConnectionStrings:SqlConnection" "Server=localhost;Database=ArchiArk;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "JwtTokenOptions:Issuer" "ArchiArk"
dotnet user-secrets set "JwtTokenOptions:Audience" "ArchiArk"
dotnet user-secrets set "JwtTokenOptions:Key" "<en az 32 karakterlik rastgele bir anahtar>"
dotnet user-secrets set "JwtTokenOptions:ExpireInMinutes" "60"

# İlk yönetici hesabı (uygulama açılışında bir kez oluşturulur)
dotnet user-secrets set "SeedAdmin:FirstName" "Admin"
dotnet user-secrets set "SeedAdmin:LastName" "User"
dotnet user-secrets set "SeedAdmin:UserName" "admin"
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "<güçlü bir parola, en az 8 karakter>"

# Yalnızca görsel yüklemeyi denemek istersen
dotnet user-secrets set "AWS:AccessKey" "..."
dotnet user-secrets set "AWS:SecretKey" "..."
dotnet user-secrets set "AWS:BucketName" "..."
```

WebUI'nin API adresi `ArchiArk.WebUI/appsettings.json` içindeki `ApiOptions:BaseUrl` ile verilir ve **`/api/` ile bitmelidir** (ör. `http://localhost:5063/api/`). Yerel API portu `launchSettings.json`'da tanımlıdır.

### 3. Veritabanını oluştur

```bash
dotnet ef database update --project ArchiArk.DataAccess --startup-project ArchiArk.API
```

### 4. Çalıştır

Önce API, sonra WebUI (iki ayrı terminalde):

```bash
dotnet run --project ArchiArk.API
dotnet run --project ArchiArk.WebUI
```

| Adres | Ne |
|---|---|
| `http://localhost:5212` | Genel site |
| `http://localhost:5212/Admin` | Yönetim paneli (seed ettiğin yönetici ile giriş yap) |
| `http://localhost:5063/scalar/v1` | API dokümantasyonu (Scalar, yalnızca Development) |

> Yeni migration eklemek için:
> `dotnet ef migrations add <Ad> --project ArchiArk.DataAccess --startup-project ArchiArk.API`

---

## Yayına alma (CI/CD)

`main` dalına yapılan her push şu akışı tetikler:

```mermaid
flowchart LR
    Push[git push main] --> Build[GitHub Actions<br/>API + WebUI imajlarını build et]
    Build --> GHCR[(GHCR)]
    Build --> Deploy[SSH: kısıtlı anahtar<br/>sadece deploy.sh]
    Deploy --> Pull[docker compose pull + up -d]
```

Sunucu yapılandırma dosyaları (compose, yedekleme betikleri, runbook) bilerek bu repoda tutulmaz.

---

## Bilinen eksikler

- Test projesi yok (birim/entegrasyon testleri planlanıyor).
- Yorumlar için spam koruması (hız sınırı, e-posta doğrulama, moderasyon) henüz yok.
- Yüklenen görseller için dosya türü/boyut doğrulaması eklenecek.
- `News.AuthorName` geçici bir alan; yazar için `AppUser` ilişkisi eklenecek.
- Verilen izin değişiklikleri kullanıcı yeniden giriş yapana kadar etkili olmaz (JWT içinde taşınır).

---

## Teşekkür

Mimari yaklaşımın temelini veren [Erhan Gündüz](https://www.udemy.com/course/net-9-api-mvc-n-layered-best-practices-mimari-gelistirme/) hocama teşekkürler.

---

## Yazar

**Fatih Altuntaş** · [GitHub](https://github.com/fatihaltuntas0)
