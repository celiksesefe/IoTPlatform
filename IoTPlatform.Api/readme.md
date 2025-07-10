
# IoT Platform API

## Genel Bakış

Bu proje, IoT Platform'un REST API katmanıdır. ASP.NET Core Web API kullanılarak geliştirilmiş olup, sensör verilerinin sorgulanması ve kullanıcı kimlik doğrulaması için endpoint'ler sağlar. JWT tabanlı güvenlik, InfluxDB entegrasyonu ve SQLite veritabanı desteği sunar.

## Mimari

API katmanı şu bileşenlerden oluşur:

-   **Kimlik Doğrulama**: JWT token tabanlı kullanıcı kayıt ve giriş sistemi
-   **Sensör Veri API**: InfluxDB'den zaman serisi verilerini sorgulama
-   **Veritabanı**: SQLite ile kullanıcı yönetimi
-   **CORS**: Vue.js frontend ile iletişim desteği

## Kullanılan Teknolojiler

-   **ASP.NET Core 8.0** - Web API framework
-   **Entity Framework Core** - ORM ve veritabanı erişimi
-   **SQLite** - Kullanıcı veritabanı
-   **InfluxDB.Client** - Zaman serisi veri sorgulama
-   **JWT Bearer Authentication** - Token tabanlı kimlik doğrulama
-   **BCrypt.Net** - Şifre hashleme
-   **Swagger/OpenAPI** - API dokümantasyonu

## Proje Yapısı

```
IoTPlatform.Api/
├── Program.cs                          # Uygulama giriş noktası ve yapılandırma
├── Controllers/
│   ├── AuthController.cs               # Kimlik doğrulama endpoint'leri
│   └── SensorsController.cs            # Sensör veri endpoint'leri
├── Models/
│   ├── InfluxDbOptions.cs              # InfluxDB yapılandırma modeli
│   ├── JwtSettings.cs                  # JWT ayarları modeli
│   ├── SensorData.cs                   # Sensör veri modeli
│   └── User.cs                         # Kullanıcı modelleri ve DTO'lar
├── Services/
│   ├── AuthService.cs                  # Kimlik doğrulama servisi
│   └── InfluxDbService.cs              # InfluxDB veri servisi
├── Data/
│   └── AppDbContext.cs                 # Entity Framework context
├── Migrations/                         # EF Core migration dosyaları
└── appsettings.json                    # Yapılandırma dosyası
```

## API Endpoint'leri

### Kimlik Doğrulama Endpoint'leri

#### POST /api/auth/register

Yeni kullanıcı kaydı oluşturur.

**Request Body:**

json

```json
{
  "username": "kullanici_adi",
  "password": "sifre123",
  "email": "kullanici@email.com"
}
```

**Response:**

json

```json
{
  "message": "User registered successfully"
}
```

#### POST /api/auth/login

Kullanıcı girişi yapar ve JWT token döner.

**Request Body:**

json

```json
{
  "username": "kullanici_adi",
  "password": "sifre123"
}
```

**Response:**

json

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "kullanici_adi",
  "expiration": "2024-01-01T12:00:00.000Z"
}
```

### Sensör Veri Endpoint'leri

_(Bu endpoint'ler JWT authentication gerektirir)_

#### GET /api/sensors/latest

En son sensör verilerini getirir.

**Query Parameters:**

-   Varsayılan olarak son 10 veri kaydını döner

**Response:**

json

```json
[
  {
    "type": "temperature-humidity",
    "source": "mqtt",
    "temperature": 23.5,
    "humidity": 65.2,
    "co2": null,
    "battery": 85.0,
    "timestamp": "2024-01-01T12:00:00.000Z"
  }
]
```

#### GET /api/sensors/range

Belirtilen zaman aralığındaki sensör verilerini getirir.

**Query Parameters:**

-   `start` (required): Başlangıç tarihi (ISO 8601 format)
-   `end` (required): Bitiş tarihi (ISO 8601 format)
-   `type` (optional): Sensör tipi ("temperature-humidity" veya "co2")
-   `aggregated` (optional): Ortalama değerler için true
-   `bucket` (optional): Aggregation bucket size ("1h", "15m", vb.)

**Example Request:**

```
GET /api/sensors/range?start=2024-01-01T00:00:00.000Z&end=2024-01-01T23:59:59.999Z&type=temperature-humidity&aggregated=true&bucket=1h
```

**Response:**

json

```json
[
  {
    "type": "temperature-humidity",
    "source": "mqtt",
    "temperature": 22.8,
    "humidity": 63.5,
    "co2": null,
    "battery": 87.2,
    "timestamp": "2024-01-01T12:00:00.000Z"
  }
]
```

## Yapılandırma

### appsettings.json

json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=IoTPlatform.db"
  },
  "Jwt": {
    "Key": "your-super-secret-jwt-key-minimum-256-bits",
    "Issuer": "IoTPlatform",
    "Audience": "IoTPlatformClient",
    "ExpirationMinutes": 120
  },
  "InfluxDb": {
    "Url": "http://localhost:8086",
    "Token": "your-influxdb-token",
    "Org": "your-org",
    "Bucket": "iot-data"
  }
}
```

### Yapılandırma Parametreleri

#### Veritabanı Bağlantısı

-   **DefaultConnection**: SQLite veritabanı dosya yolu

#### JWT Ayarları

-   **Key**: JWT token imzalama anahtarı (minimum 256 bit)
-   **Issuer**: Token yayıncısı
-   **Audience**: Token hedef kitlesi
-   **ExpirationMinutes**: Token geçerlilik süresi (dakika)

#### InfluxDB Ayarları

-   **Url**: InfluxDB server adresi
-   **Token**: InfluxDB erişim token'ı
-   **Org**: InfluxDB organizasyon adı
-   **Bucket**: Sensör verilerinin bulunduğu bucket

## Kurulum ve Çalıştırma

### Gereksinimler

-   .NET 8.0 SDK
-   InfluxDB 2.x
-   SQLite



### Development Ortamı

Development ortamında Swagger UI kullanılabilir:

-   **Swagger UI**: `https://localhost:7000/swagger`

## Güvenlik Özellikleri

### JWT Authentication

-   **Token Tabanlı**: Stateless kimlik doğrulama
-   **Güvenli İmzalama**: HMAC SHA256 algoritması
-   **Süre Sınırı**: Yapılandırılabilir token geçerlilik süresi
-   **Claims**: Kullanıcı ID, username ve rol bilgileri

### Şifre Güvenliği

-   **BCrypt Hashleme**: Güvenli şifre saklama
-   **Salt**: Otomatik salt oluşturma
-   **Minimum Uzunluk**: 6 karakter minimum şifre

### CORS Yapılandırması

-   **Vue.js Desteği**: Frontend için özelleştirilmiş CORS politikası
-   **İzin Verilen Originler**: `localhost:5173`, `localhost:5174`

## Veri Modelleri

### SensorData

c#

```csharp
public class SensorData
{
    public string Type { get; set; }           // "temperature-humidity" veya "co2"
    public string Source { get; set; }         // Veri kaynağı
    public double? Temperature { get; set; }   // Sıcaklık (°C)
    public double? Humidity { get; set; }      // Nem (%)
    public double? Co2 { get; set; }          // CO2 seviyesi (ppm)
    public double? Battery { get; set; }       // Batarya seviyesi (%)
    public DateTime Timestamp { get; set; }    // Zaman damgası
}
```

### User

c#

```csharp
public class User
{
    public int Id { get; set; }
    public string Username { get; set; }       // Benzersiz kullanıcı adı
    public string PasswordHash { get; set; }   // BCrypt hash
    public string Email { get; set; }          // Benzersiz email
    public string Role { get; set; }           // Kullanıcı rolü
    public DateTime CreatedAt { get; set; }    // Oluşturulma tarihi
}
```

## Hata Yönetimi

### HTTP Status Kodları

-   **200 OK**: Başarılı işlem
-   **400 Bad Request**: Geçersiz istek veya validasyon hatası
-   **401 Unauthorized**: Kimlik doğrulama gerekli veya başarısız
-   **404 Not Found**: Kaynak bulunamadı
-   **500 Internal Server Error**: Sunucu hatası

### Hata Yanıt Formatı

json

```json
{
  "message": "Hata açıklaması"
}
```
