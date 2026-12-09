
# Büyükanne Örgüleri

Büyükanne Örgüleri, el emeğiyle hazırlanan örgü çiçeklerin, dekoratif bitkilerin ve buketlerin sergilendiği, kullanıcıların ürünleri inceleyebildiği ve sipariş oluşturabildiği bir e-ticaret projesidir.

Proje, babaannemin hazırladığı örgü çiçeklerden ilham alınarak geliştirilmiştir. El emeği ürünlerin dijital ortamda satışa sunulması amaçlanmıştır.

Infotech Academy MCSD | Yazılım Uzmanlığı eğitimi kapsamında bireysel bitirme projesi olarak hazırlanmıştır.

## Proje Bilgileri

- Geliştirici: Damla Aksu
- Eğitim: Infotech Academy - Yazılım Uzmanlığı
- Proje türü: E-ticaret
- Proje yılı: 2026

## Kullanılan Teknolojiler

- C#
- .NET 10
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- ASP.NET Core Identity
- PostgreSQL
- Docker ve Docker Compose
- HTML5
- CSS3
- JavaScript
- Bootstrap
- Git ve GitHub

## Müşteri Özellikleri

- Kullanıcı kaydı ve giriş işlemleri
- Ürün listeleme
- Kategoriye göre ürün filtreleme
- Ürün detaylarını görüntüleme
- Sepete ürün ekleme ve çıkarma
- Sepetteki ürün miktarını güncelleme
- Stok kontrolü
- Teslimat bilgilerini girme
- Demo ödeme formu
- Sipariş oluşturma
- Geçmiş siparişleri görüntüleme
- Sipariş durumunu takip etme

## Yönetici Paneli

- Yöneticiye özel giriş ve yetkilendirme
- Yönetim paneli ve özet istatistikler
- Ürün ekleme ve düzenleme
- Ürünleri aktif veya pasif hale getirme
- Ürün fotoğrafı yükleme
- Fiyat ve stok yönetimi
- Kategori ekleme ve düzenleme
- Kategorileri aktif veya pasif hale getirme
- Müşteri siparişlerini görüntüleme
- Sipariş durumlarını güncelleme

## Proje Mimarisi

Proje katmanlı mimari kullanılarak geliştirilmiştir.

| Katman | Açıklama |
| --- | --- |
| BuyukanneOrguleri.Core | Entity sınıfları ve repository arayüzleri |
| BuyukanneOrguleri.Data | DbContext, migrations ve veritabanı işlemleri |
| BuyukanneOrguleri.Business | İş kuralları ve servis işlemleri |
| BuyukanneOrguleri.Api | Web API ve kimlik doğrulama işlemleri |
| BuyukanneOrguleri.Web | MVC kullanıcı arayüzü ve yönetici paneli |

MVC katmanı, veritabanına doğrudan erişmek yerine Web API üzerinden iletişim kurmaktadır.

## Kullanılan Yazılım Prensipleri

- Katmanlı mimari
- Generic Repository Pattern
- Dependency Injection
- SOLID prensiplerinden yararlanılması
- DTO ve ViewModel kullanımı
- Asenkron programlama
- Rol tabanlı yetkilendirme
- Model doğrulama
- Soft Delete
- Transaction yönetimi

Generic Repository yapısı ürün ve kategori işlemlerinde kullanılmaktadır. Sipariş oluşturma ve stok güncelleme işlemlerine ait iş kuralları Business katmanında yönetilmektedir.

## Ürün Kategorileri

- Meyveli Örgüler
- Örgü Kaktüsler
- Saksıda Örgü Çiçekler
- Örgü Buketler

Projenin başlangıç kataloğunda 4 aktif kategori ve 11 aktif ürün bulunmaktadır.

## Kimlik Doğrulama ve Güvenlik

- ASP.NET Core Identity
- Bearer Token tabanlı API kimlik doğrulaması
- MVC Cookie Authentication
- Admin ve Customer rolleri
- Rol tabanlı yetkilendirme
- Şifre doğrulama kuralları
- Başarısız giriş denemesi sınırlandırması
- Formlarda Anti-Forgery koruması
- Ürün görsellerinde dosya türü ve boyut kontrolü
- User Secrets kullanımı

Veritabanı şifresi ve yönetici hesabına ait hassas bilgiler kaynak kodunda tutulmamaktadır.

## Kurulum ve Çalıştırma

### 1. Gereksinimler

- .NET 10 SDK
- Docker Desktop
- Git
- Visual Studio veya Visual Studio Code
- Entity Framework Core CLI

### 2. Projeyi İndirme

```bash
git clone https://github.com/ddamlaaksu/Buyukanne-Orguleri.git
cd Buyukanne-Orguleri
```

### 3. PostgreSQL Yapılandırması

Ana proje dizininde `.env` isimli bir dosya oluşturunuz.

```env
POSTGRES_USER=buyukanne
POSTGRES_PASSWORD=KENDI_VERITABANI_SIFRENIZ
POSTGRES_DB=BuyukanneOrguleriDb
```

POSTGRES_PASSWORD alanına kendi veritabanı şifrenizi yazınız.

Docker Desktop uygulamasını başlattıktan sonra aşağıdaki komutu çalıştırınız:

```bash
docker compose up -d
```

PostgreSQL bağlantı noktası: 14200

### 4. User Secrets Yapılandırması

API projesi için User Secrets yapılandırmasını oluşturunuz.

```bash
dotnet user-secrets init --project BuyukanneOrguleri.Api
```

Veritabanı bağlantısını tanımlayınız:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=14200;Database=BuyukanneOrguleriDb;Username=buyukanne;Password=KENDI_VERITABANI_SIFRENIZ" --project BuyukanneOrguleri.Api
```

Bağlantı metnindeki şifre ile `.env` dosyasındaki PostgreSQL şifresi aynı olmalıdır.

Yönetici hesabını tanımlayınız:

```bash
dotnet user-secrets set "Admin:Email" "admin@example.com" --project BuyukanneOrguleri.Api
```

```bash
dotnet user-secrets set "Admin:Password" "KENDI_ADMIN_SIFRENIZ" --project BuyukanneOrguleri.Api
```

Yönetici şifresi en az 8 karakter, büyük harf, küçük harf ve rakam içermelidir.

Yeni bir veritabanı kullanıldığında yönetici hesabı API ilk kez çalıştırılırken oluşturulmaktadır.

### 5. Migration İşlemleri

Entity Framework Core CLI yüklü değilse aşağıdaki komutu çalıştırınız:

```bash
dotnet tool install --global dotnet-ef --version 10.0.10
```

Proje bağımlılıklarını yükleyiniz:

```bash
dotnet restore
```

Veritabanı tablolarını oluşturunuz:

```bash
dotnet ef database update --project BuyukanneOrguleri.Data --startup-project BuyukanneOrguleri.Api
```

### 6. Ürün ve Kategori Verilerini Aktarma

Ürün ve kategori verileri `database` klasöründe bulunmaktadır.

- categories.csv
- products.csv
- import.sql

Bu dosyalarda kullanıcı hesapları veya müşteri siparişleri bulunmamaktadır.

Migration işlemleri tamamlandıktan sonra aşağıdaki komutları sırasıyla çalıştırınız:

```bash
docker cp database/categories.csv buyukanne-postgres:/tmp/categories.csv
```

```bash
docker cp database/products.csv buyukanne-postgres:/tmp/products.csv
```

```bash
docker cp database/import.sql buyukanne-postgres:/tmp/import.sql
```

```bash
docker exec buyukanne-postgres psql -U buyukanne -d BuyukanneOrguleriDb -f /tmp/import.sql
```

Aktarım sonucunda 4 aktif kategori ve 11 aktif ürün sisteme yüklenmektedir. Örnek başlangıç ürünleri ve kategorileri pasif hale getirilmektedir.

Not: Bu işlem yalnızca yeni oluşturulmuş veritabanında bir kez uygulanmalıdır. Mevcut katalog verilerinin üzerine tekrar çalıştırılmamalıdır.

### 7. API Projesini Çalıştırma

```bash
dotnet run --project BuyukanneOrguleri.Api
```

API adresi:

http://localhost:5145

Veritabanı bağlantı kontrolü:

http://localhost:5145/api/health/database

Ürün listeleme:

http://localhost:5145/api/Products

### 8. Web Projesini Çalıştırma

API çalışırken yeni bir terminal açarak aşağıdaki komutu çalıştırınız:

```bash
dotnet run --project BuyukanneOrguleri.Web
```

Web sitesi:

http://localhost:5194

Yönetici paneli:

http://localhost:5194/Admin

Yönetici paneline giriş yapmak için User Secrets üzerinden tanımladığınız yönetici hesabını kullanabilirsiniz.

Müşteri hesabı oluşturmak için web sitesindeki kayıt olma ekranını kullanabilirsiniz.

## Web API Endpointleri

### Ürün İşlemleri

| Metot | Endpoint | Yetki |
| --- | --- | --- |
| GET | /api/Products | Herkes |
| GET | /api/Products/{id} | Herkes |
| GET | /api/Products/admin | Admin |
| GET | /api/Products/admin/{id} | Admin |
| POST | /api/Products/admin | Admin |
| PUT | /api/Products/admin/{id} | Admin |
| DELETE | /api/Products/admin/{id} | Admin |

### Kategori İşlemleri

| Metot | Endpoint | Yetki |
| --- | --- | --- |
| GET | /api/Categories | Herkes |
| GET | /api/Categories/admin | Admin |
| GET | /api/Categories/admin/{id} | Admin |
| POST | /api/Categories/admin | Admin |
| PUT | /api/Categories/admin/{id} | Admin |
| DELETE | /api/Categories/admin/{id} | Admin |

### Üyelik İşlemleri

| Metot | Endpoint | Yetki |
| --- | --- | --- |
| POST | /api/Auth/register | Herkes |
| POST | /api/Auth/login | Herkes |
| GET | /api/Auth/me | Üye |

### Sipariş İşlemleri

| Metot | Endpoint | Yetki |
| --- | --- | --- |
| POST | /api/Orders | Customer |
| GET | /api/Orders/my | Customer |
| GET | /api/Orders/{id} | Customer |
| GET | /api/Orders/admin | Admin |
| PUT | /api/Orders/admin/{id}/status | Admin |

## Sipariş Süreci

1. Kullanıcı ürünleri inceler.
2. Satın almak istediği ürünleri sepete ekler.
3. Üyelik hesabıyla giriş yapar.
4. Teslimat bilgilerini doldurur.
5. Demo ödeme işlemini onaylar.
6. Sipariş oluşturulur.
7. Ürün stokları güncellenir.
8. Yönetici sipariş durumunu günceller.
9. Müşteri sipariş durumunu takip eder.

### Sipariş Durumları

- Pending - Beklemede
- Preparing - Hazırlanıyor
- Shipped - Kargoya Verildi
- Delivered - Teslim Edildi

## Ödeme Sistemi

Projedeki ödeme formu eğitim ve test amaçlı hazırlanmıştır. Gerçek banka veya ödeme kuruluşu entegrasyonu bulunmamaktadır.

Gerçek kredi kartı bilgileri alınmaz ve herhangi bir ücret tahsil edilmez.

## Arayüz Tasarımı

Web sitesi masaüstü, tablet ve mobil ekranlara uyumlu olacak şekilde tasarlanmıştır.

Ürünlerin el emeği ve doğal görünümünü desteklemek amacıyla pembe, krem ve yeşil renk tonları kullanılmıştır.

## Test Edilen İşlemler

- Kullanıcı kayıt ve giriş işlemleri
- Yönetici giriş ve yetkilendirme işlemleri
- Ürün ve kategori CRUD işlemleri
- Ürün fotoğrafı yükleme
- Kategori filtreleme
- Sepet işlemleri
- Stok kontrolü
- Demo ödeme formu
- Sipariş oluşturma
- Sipariş durumu güncelleme
- Mobil ve tablet ekran uyumluluğu
- Yeni veritabanına katalog aktarımı

## Projenin Geliştirilmesi

Proje şu anda yerel geliştirme ortamında çalışmaktadır.

İlerleyen süreçte gerçek ödeme sistemi entegrasyonu ve canlı sunucuya dağıtım işlemlerinin yapılması hedeflenmektedir.

---

Büyükanne Örgüleri

Her ilmeğin bir hikâyesi var.

Damla Aksu - 2026

