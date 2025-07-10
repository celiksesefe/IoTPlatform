# IoT Platform Worker Service

## Genel Bakış

Bu proje, IoT Platform'un veri işleme katmanı olarak görev yapan bir .NET Worker Service'idir. Gerçek zamanlı MQTT mesaj tüketimi yapar ve işlenmiş verileri zaman serisi analizi için InfluxDB'ye kaydeder.

## Mimari

Worker Service, arka plan hizmeti olarak çalışır ve şu görevleri yerine getirir:

-   MQTT broker'a bağlanarak IoT cihaz mesajlarını alır
-   Gelen sensör verilerini işler ve doğrular
-   Zaman serisi verilerini InfluxDB'ye kaydeder
-   Sürekli izleme ve loglama sağlar

## Kullanılan Teknolojiler

-   **.NET 8.0** - Runtime framework
-   **Microsoft.Extensions.Hosting** - Arka plan servis hosting
-   **Microsoft.Extensions.DependencyInjection** - Dependency injection container
-   **InfluxDB.Client** - Zaman serisi veritabanı istemcisi
-   **MQTTnet** - MQTT mesaj broker iletişimi

## Yapılandırma

Servis, `appsettings.json` dosyasını kullanarak yapılandırılır:

json

```json
{
  "Mqtt": {
    "Broker": "mqtt://localhost",
    "Port": 2381,
    "Topics": [
      "iot/sensor/temperature-humidity",
      "iot/sensor/co2"
    ]
  },
  "InfluxDB": {
    "Url": "http://localhost:8086",
    "Bucket": "iot-data",
    "Org": "myorg",
    "Token": "your-influxdb-token"
  }
}
```

### Yapılandırma Parametreleri

#### MQTT Ayarları

-   **Broker**: MQTT broker adresi
-   **Port**: MQTT broker port numarası (varsayılan: 2381)
-   **Topics**: Abone olunacak topic listesi

#### InfluxDB Ayarları

-   **Url**: InfluxDB server adresi
-   **Bucket**: Verilerin kaydedileceği bucket adı
-   **Org**: InfluxDB organizasyon adı
-   **Token**: InfluxDB erişim token'ı

## Proje Yapısı

```
IoTPlatform.WorkerService/
├── Program.cs                 # Uygulama giriş noktası ve DI yapılandırması
├── Worker.cs                  # Ana background service
├── Models/
│   ├── InfluxDbOptions.cs     # InfluxDB yapılandırma modeli
│   ├── MqttOptions.cs         # MQTT yapılandırma modeli
│   └── SensorData.cs          # Sensör veri modeli
├── Services/
│   └── MqttClientService.cs   # MQTT istemci servisi
└── appsettings.json           # Yapılandırma dosyası
```

## Veri Modelleri

### SensorData

Sensör verilerini temsil eden model:

csharp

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

### Desteklenen Veri Tipleri

1.  **temperature-humidity**: Sıcaklık ve nem verisi
    -   `Temperature` ve `Humidity` alanları zorunlu
    -   `Co2` alanı bulunmamalı
2.  **co2**: CO2 seviye verisi
    -   `Co2` alanı zorunlu
    -   `Temperature` ve `Humidity` alanları bulunmamalı

## Veri Doğrulama Kuralları

-   **Sıcaklık**: 0°C'den küçük olamaz
-   **Batarya**: 0%'den küçük olamaz
-   **Tip bazlı doğrulama**: Her veri tipi için uygun alanlar bulunmalı

## Kurulum ve Çalıştırma

### Gereksinimler

-   .NET 8.0 SDK
-   InfluxDB 2.x
-   MQTT Broker (Mosquitto, RabbitMQ, vb.)
