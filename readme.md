
# IoT Platform 

## 📋 Proje Genel Bakışı

IoT Platform, gerçek zamanlı sensör verilerinin toplanması, işlenmesi, saklanması ve görselleştirilmesi için geliştirilmiş kapsamlı bir IoT çözümüdür. Proje, modern mikroservis mimarisi ile tasarlanmış olup MQTT protokolü ile sensör verilerini toplar, InfluxDB'de zaman serisi verilerini saklar ve kullanıcı dostu bir web arayüzü ile sunlar.

## 🏗️ Sistem Mimarisi

```
┌─────────────────┐    MQTT     ┌─────────────────┐    HTTP/REST    ┌─────────────────┐
│   IoT Sensörler │────────────▶│  Worker Service │                 │   Web Frontend  │
│                 │              │   (.NET Core)   │                 │    (Vue.js)     │
│ • Sıcaklık/Nem  │              │                 │                 │                 │
│ • CO2 Seviyesi  │              │ • MQTT Client   │◀────────────────│ • Dashboard     │
│ • Batarya       │              │ • Data Validator│                 │ • Historical    │
└─────────────────┘              │ • InfluxDB      │                 │ • User Auth     │
                                 │   Writer        │                 │ • Data Export   │
                                 └─────────────────┘                 └─────────────────┘
                                           │                                   │
                                           ▼                                   ▼
                                 ┌─────────────────┐         ┌─────────────────┐
                                 │    InfluxDB     │         │  REST API       │
                                 │  (Time Series)  │         │ (.NET Core)     │
                                 │                 │         │                 │
                                 │ • Sensor Data   │◀────────│ • JWT Auth      │
                                 │ • Aggregation   │         │ • Data Query    │
                                 │ • Time Buckets  │         │ • User Mgmt     │
                                 └─────────────────┘         │ • SQLite DB     │
                                                             └─────────────────┘
```

### 🔄 Veri Akışı

1.  **Veri Toplama**: IoT sensörler MQTT broker'a veri gönderir
2.  **Veri İşleme**: Worker Service MQTT mesajlarını dinler ve doğrular
3.  **Veri Saklama**: Geçerli veriler InfluxDB'ye zaman serisi olarak kaydedilir
4.  **Veri Sorgulama**: Web frontend, REST API üzerinden verileri sorgular
5.  **Veri Görselleştirme**: Kullanıcılar web arayüzünde grafikler ve tablolar görebilir

## 🛠️ Teknoloji Stack'i

### Backend Teknolojileri

-   **.NET 8.0** - Ana runtime framework
-   **InfluxDB 2.x** - Zaman serisi veritabanı
-   **SQLite** - Kullanıcı veritabanı
-   **MQTT (MQTTnet)** - IoT cihaz iletişimi
-   **JWT Bearer** - Token tabanlı kimlik doğrulama
-   **Entity Framework Core** - ORM
-   **BCrypt.Net** - Şifre hashleme

### Frontend Teknolojileri

-   **Vue 3** - Progressive JavaScript framework
-   **PrimeVue** - UI komponent kütüphanesi
-   **Chart.js** - Veri görselleştirme
-   **Axios** - HTTP client
-   **Vue Router** - Client-side routing
-   **Vue I18n** - Çoklu dil desteği

### Infrastructure

-   **HTTPS/TLS** - Güvenli iletişim
-   **CORS** - Cross-origin istekler
-   **Vite** - Modern build tool

## 📦 Proje Katmanları

### 1. 🔧 Worker Service Katmanı

**Dizin**: `IoTPlatform.WorkerService/`

MQTT broker'dan gelen sensör verilerini işleyen arka plan servisi.

**Ana Özellikler:**

-   MQTT mesaj tüketimi
-   JSON veri doğrulama
-   InfluxDB veri yazma
-   Otomatik yeniden bağlanma

**Desteklenen Sensör Tipleri:**

-   `temperature-humidity`: Sıcaklık ve nem verileri
-   `co2`: Karbondioksit seviye verileri

### 2. 🔌 REST API Katmanı

**Dizin**: `IoTPlatform.Api/`

Sensör verilerinin sorgulanması ve kullanıcı yönetimi için RESTful API servisi.

**Ana Özellikler:**

-   JWT tabanlı kimlik doğrulama
-   Kullanıcı kayıt/giriş sistemi
-   Sensör veri sorgulama endpoint'leri
-   Zaman aralığı filtreleme
-   Veri aggregation desteği

**API Endpoint'leri:**

```
POST /api/auth/register    # Kullanıcı kaydı
POST /api/auth/login       # Kullanıcı girişi
GET  /api/sensors/latest   # En son veriler
GET  /api/sensors/range    # Zaman aralığı verileri
```

### 3. 🖥️ Web Frontend Katmanı

**Dizin**: `iot-platform-frontend/`

Modern, responsive web arayüzü ile sensör veri görselleştirme.

**Ana Özellikler:**

-   İnteraktif dashboard
-   Gerçek zamanlı veri güncelleme
-   Geçmiş veri analizi
-   CSV/Excel veri dışa aktarma
-   Çoklu dil desteği (TR/EN)
-   Responsive tasarım

**Sayfalar:**

-   **Login/Register**: Kullanıcı kimlik doğrulama
-   **Dashboard**: Gerçek zamanlı sensör göstergeleri
-   **Historical**: Geçmiş veri tablosu ve filtreleme

### 4. ⚙️ Setup Katmanı

**Dizin**: `IoTPlatform.Setup/`

Proje bağımlılıklarının otomatik kurulumu için C# konsol uygulaması.

**Ana Özellikler:**

-   Mosquitto MQTT broker otomatik kurulum
-   InfluxDB otomatik kurulum ve yapılandırma
-   Konfigürasyon dosyalarının otomatik düzenlenmesi
-   Interactive kurulum süreci

## 🚀 Hızlı Başlangıç

### Gereksinimler

-   **.NET 8.0 SDK**
-   **Node.js 18.x+**
-   **Git**
-   **Visual Studio/VS Code** (önerilir)

### 1. Projeyi Klonlayın

bash

```bash
git clone <repository-url>
cd IoTPlatform
```

### 2. Otomatik Kurulum (Önerilen)

Proje, gerekli bağımlılıkları otomatik olarak kuracak bir setup uygulaması içerir.

bash

```bash
cd IoTPlatform.Setup
dotnet run
```

**Setup Uygulaması Özellikleri:**

-   ✅ Mosquitto MQTT Broker otomatik kurulum
-   ✅ InfluxDB otomatik kurulum ve yapılandırma
-   ✅ Konfigürasyon dosyalarının otomatik düzenlenmesi
-   ✅ İnteraktif kurulum süreci

#### Setup Sonrası Yapılandırma

**Mosquitto MQTT Broker:**

-   Varsayılan port: `2381`
-   MQTT Explorer kullanımı için Windows Güvenlik Duvarından port erişimine izin verin
-   `ipconfig` komutu ile IP adresinizi öğrenin ve MQTT Explorer'da host olarak kullanın
-   Port değiştirmek için:
    1.  `C:\Program Files\mosquitto\mosquitto.conf` dosyasında `listener 2381` satırını düzenleyin
    2.  `IoTPlatform.WorkerService/appsettings.json` dosyasındaki port değerini güncelleyin

**InfluxDB:**

-   Kurulum sonrası `http://localhost:8086` adresine gidin
-   İlk kurulum sihirbazını tamamlayın (username, password, org, bucket)
-   Token oluşturun ve kaydedin
-   Org, bucket ve token bilgilerini aşağıdaki dosyalarda güncelleyin:
    -   `IoTPlatform.Api/appsettings.json`
    -   `IoTPlatform.WorkerService/appsettings.json`

> **InfluxDB Önemli Not**: InfluxDB kullanılmadığında kendini kapatır. Eğer `localhost:8086` erişilemiyorsa, InfluxDB kurulum dizininde konsol açıp `influxd` komutu ile yeniden başlatın. Sürekli çalışması için NSSM gibi araçlarla Windows servisi haline getirebilirsiniz.





```
```

### 4. Backend Yapılandırması

#### Worker Service Yapılandırması

bash

```bash
cd IoTPlatform.WorkerService

# appsettings.json dosyasını düzenleyin
{
  "Mqtt": {
    "Broker": "localhost",
    "Port": 2381,
    "Topics": ["iot/sensor/temperature-humidity", "iot/sensor/co2"]
  },
  "InfluxDB": {
    "Url": "http://localhost:8086",
    "Token": "your-influxdb-token",
    "Org": "your-org",
    "Bucket": "iot-data"
  }
}

# Bağımlılıkları yükle ve çalıştır
dotnet restore
dotnet run
```

#### API Yapılandırması

bash

```bash
cd IoTPlatform.Api

# appsettings.json dosyasını düzenleyin
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=IoTPlatform.db"
  },
  "Jwt": {
    "Key": "your-super-secret-jwt-key-minimum-256-bits",
    "Issuer": "IoTPlatform",
    "Audience": "IoTPlatform-Users",
    "ExpirationMinutes": 60
  },
  "InfluxDb": {
    "Url": "http://localhost:8086",
    "Token": "your-influxdb-token",
    "Org": "your-org",
    "Bucket": "iot-data"
  }
}

# Database migration ve çalıştırma
dotnet restore
dotnet ef database update
dotnet run --urls="https://localhost:7183;http://localhost:5183"
```

### 5. Frontend Kurulumu

bash

```bash
cd iot-platform-frontend

# .env dosyasını düzenleyin
VITE_API_URL=https://localhost:7183/api
VITE_FRONTEND_URL=http://localhost:5174

# Bağımlılıkları yükle ve çalıştır
npm install
npm run dev
```

### 6. Test Verisi Gönderme

bash

```bash
# Mosquitto client ile test verisi gönderme
mosquitto_pub -h localhost -p 2381 -t "iot/sensor/temperature-humidity" -m '{
  "type": "temperature-humidity",
  "source": "test-sensor",
  "temperature": 23.5,
  "humidity": 65.2,
  "battery": 85.0,
  "timestamp": "2024-01-01T12:00:00.000Z"
}'

mosquitto_pub -h localhost -p 2381 -t "iot/sensor/co2" -m '{
  "type": "co2",
  "source": "test-co2-sensor",
  "co2": 850,
  "battery": 90.0,
  "timestamp": "2024-01-01T12:00:00.000Z"
}'
```

### 7. Erişim URL'leri

Kurulum tamamlandıktan sonra aşağıdaki URL'lere erişebilirsiniz:

-   **Frontend**: [http://localhost:5174](http://localhost:5174)
-   **API Swagger**: [https://localhost:7183/swagger](https://localhost:7183/swagger)
-   **InfluxDB UI**: [http://localhost:8086](http://localhost:8086)
-   **MQTT Port**: localhost:2381

## 📊 Veri Modeli

### Sensör Veri Formatı

json

```json
{
  "type": "temperature-humidity",      // "temperature-humidity" | "co2"
  "source": "mqtt",                    // Veri kaynağı
  "temperature": 23.5,                 // Sıcaklık (°C) - sadece temp-humidity için
  "humidity": 65.2,                    // Nem (%) - sadece temp-humidity için
  "co2": null,                         // CO2 (ppm) - sadece co2 sensörü için
  "battery": 85.0,                     // Batarya seviyesi (%)
  "timestamp": "2024-01-01T12:00:00Z"  // ISO 8601 zaman damgası
}
```

### Veri Doğrulama Kuralları

-   **Sıcaklık**: ≥ 0°C
-   **Batarya**: ≥ 0%
-   **Type-based validation**:
    -   `temperature-humidity`: `co2` alanı olamaz
    -   `co2`: `temperature` ve `humidity` alanları olamaz

## 🔐 Güvenlik

### Backend Güvenliği

-   **JWT Authentication**: Stateless token tabanlı kimlik doğrulama
-   **BCrypt Password Hashing**: Güvenli şifre saklama
-   **HTTPS Enforcement**: TLS/SSL zorunlu kullanım
-   **Input Validation**: Comprehensive veri doğrulama
-   **CORS Policy**: Kontrollü cross-origin erişim

### Frontend Güvenliği

-   **Token Management**: Otomatik token yenileme ve temizleme
-   **Route Guards**: Kimlik doğrulama gerektiren sayfa koruması
-   **XSS Protection**: Vue.js built-in XSS koruması
-   **CSRF Protection**: SameSite cookie ayarları
