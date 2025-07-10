 
# IoT Platform Frontend

## Genel Bakış

Bu proje, IoT Platform'un frontend katmanıdır. Vue 3 framework'ü kullanılarak geliştirilmiş modern bir web uygulamasıdır. PrimeVue UI kütüphanesi, Chart.js ile veri görselleştirme, JWT tabanlı kimlik doğrulama ve çoklu dil desteği sunar. Kullanıcılar sensör verilerini gerçek zamanlı olarak görüntüleyebilir, geçmiş verileri analiz edebilir ve verileri dışa aktarabilir.

## Mimari

Frontend uygulaması şu ana bileşenlerden oluşur:

-   **Kimlik Doğrulama**: JWT token tabanlı giriş/kayıt sistemi
-   **Dashboard**: Gerçek zamanlı sensör verileri ve interaktif grafikler
-   **Geçmiş Veriler**: Filtrelenebilir veri tablosu ve dışa aktarma
-   **Çoklu Dil**: Türkçe/İngilizce dil desteği
-   **Responsive Tasarım**: Mobil ve masaüstü uyumlu arayüz

## Kullanılan Teknolojiler

-   **Vue 3** - Modern JavaScript framework (Composition API)
-   **Vue Router 4** - Client-side routing
-   **Vue I18n** - Çoklu dil desteği
-   **PrimeVue 3** - UI komponent kütüphanesi
-   **Chart.js 4** - Veri görselleştirme ve grafik oluşturma
-   **Chart.js Zoom Plugin** - Grafik zoom/pan özellikleri
-   **Axios** - HTTP istemci kütüphanesi
-   **XLSX** - Excel dosya işleme
-   **File-Saver** - Dosya indirme işlemleri
-   **Vite** - Build tool ve development server

## Proje Yapısı

```
iot-platform-frontend/
├── public/
│   └── favicon.ico                    # Favicon
├── src/
│   ├── components/                    # Tekrar kullanılabilir bileşenler
│   │   ├── FilterPanel.vue            # Filtre ve kontrol paneli
│   │   ├── LanguageSwitcher.vue       # Dil değiştirici
│   │   ├── LoadingSpinner.vue         # Yükleme göstergesi
│   │   ├── SensorChart.vue            # Sensör grafik bileşeni
│   │   └── StatsPanel.vue             # İstatistik panel bileşeni
│   ├── composables/                   # Vue 3 Composition API utilities
│   │   ├── useAutoRefresh.js          # Otomatik yenileme yönetimi
│   │   ├── useChartData.js            # Grafik veri işleme
│   │   ├── useChartZoom.js            # Grafik zoom/pan yönetimi
│   │   ├── useDataLoading.js          # Veri yükleme durumu yönetimi
│   │   ├── useFilterPersistence.js    # Filtre kaydetme/yükleme
│   │   └── useTimeRange.js            # Zaman aralığı hesaplamaları
│   ├── services/                      # API servisleri
│   │   ├── authService.js             # Kimlik doğrulama servisi
│   │   └── sensorService.js           # Sensör veri servisi
│   ├── views/                         # Sayfa bileşenleri
│   │   ├── DashboardView.vue          # Ana gösterge paneli
│   │   ├── HistoricalView.vue         # Geçmiş veri sayfası
│   │   ├── LoginView.vue              # Giriş sayfası
│   │   └── RegisterView.vue           # Kayıt sayfası
│   ├── App.vue                        # Ana uygulama bileşeni
│   ├── lang.js                        # Çoklu dil yapılandırması
│   ├── main.js                        # Uygulama giriş noktası
│   └── router.js                      # Vue Router yapılandırması
├── .env                               # Ortam değişkenleri
├── index.html                         # HTML şablonu
├── package.json                       # NPM bağımlılıkları ve scriptler
└── vite.config.js                     # Vite yapılandırması (opsiyonel)
```

## Özellikler

### 🔐 Kimlik Doğrulama

-   **Kullanıcı Kayıt**: Email, kullanıcı adı ve şifre ile kayıt
-   **Güvenli Giriş**: JWT token tabanlı kimlik doğrulama
-   **Otomatik Yönlendirme**: Token süresi dolduğunda otomatik çıkış
-   **Form Validasyonu**: Gerçek zamanlı form doğrulama

### 📊 Dashboard (Ana Gösterge Paneli)

-   **Gerçek Zamanlı Veriler**: En son sensör verilerinin canlı gösterimi
-   **İnteraktif Grafikler**: Zoom, pan ve hover özellikli Chart.js grafikleri
-   **Visual İndikatörler**: Sıcaklık bar, nem dairesel gösterge, CO2 renk kodlu gösterge
-   **Otomatik Yenileme**: Yapılandırılabilir otomatik veri güncelleme
-   **Filtre Sistemi**: Sensör tipi ve zaman aralığı filtreleme

### 📈 Geçmiş Veriler

-   **Gelişmiş Filtreleme**: Tarih aralığı, sensör tipi ve hızlı zaman filtreleri
-   **Veri Tablosu**: Sayfalama, sıralama ve arama özellikli tablo
-   **Dışa Aktarma**: CSV ve Excel formatında veri dışa aktarma
-   **Responsive Tablo**: Mobil uyumlu tablo tasarımı

### 🎨 Kullanıcı Arayüzü

-   **Modern Tasarım**: PrimeVue Saga Blue teması
-   **Responsive**: Mobil, tablet ve masaüstü uyumlu
-   **Dark/Light Mode**: (Tema değiştirme özelliği eklenebilir)
-   **Accessibility**: Erişilebilir tasarım prensipleri

### 🌐 Çoklu Dil Desteği

-   **Türkçe/İngilizce**: Tam çoklu dil desteği
-   **LocalStorage Kalıcılığı**: Dil seçimi tarayıcıda saklanır
-   **Dinamik Çeviri**: Gerçek zamanlı dil değişimi

## Kurulum ve Çalıştırma

### Gereksinimler

-   Node.js 18.x veya üzeri
-   NPM 9.x veya üzeri
-   Modern web tarayıcısı

### Kurulum Adımları

1.  **Projeyi klonlayın:**

bash

```bash
git clone <repository-url>
cd iot-platform-frontend
```

2.  **Bağımlılıkları yükleyin:**

bash

```bash
npm install
```

3.  **Ortam değişkenlerini yapılandırın:** `.env` dosyasını düzenleyin:

env

```env
# API URL - Backend server adresi
VITE_API_URL=https://localhost:7183/api

# Frontend URL (referans için)
VITE_FRONTEND_URL=http://localhost:5174
```

4.  **Development server'ı başlatın:**

bash

```bash
npm run dev
```

Uygulama varsayılan olarak `http://localhost:5174` adresinde çalışacaktır.

### Production Build

bash

```bash
# Production build oluştur
npm run build

# Build önizlemesi
npm run preview
```

## Yapılandırma

### Ortam Değişkenleri

Değişken

Açıklama

Varsayılan

`VITE_API_URL`

Backend API URL'i

`https://localhost:7183/api`

`VITE_FRONTEND_URL`

Frontend URL'i

`http://localhost:5174`

### API Bağlantısı

AuthService ve SensorService otomatik olarak `VITE_API_URL` kullanarak backend ile iletişim kurar. SSL sertifikası sorunları durumunda tarayıcı ayarlarından güvenlik istisnası eklemeniz gerekebilir.

## Kullanıcı Rehberi

### Giriş Yapma

1.  Ana sayfaya gidin
2.  Kullanıcı adı ve şifrenizi girin
3.  "Giriş Yap" butonuna tıklayın
4.  Başarılı girişten sonra Dashboard'a yönlendirilirsiniz

### Dashboard Kullanımı

1.  **En Son Veriler**: Üst panelde güncel sensör değerleri görüntülenir
2.  **Grafik Filtreleme**:
    -   Sensör tipi seçimi (Tümü, Sıcaklık-Nem, CO2)
    -   Hızlı zaman aralıkları (Son 1 saat, 6 saat, 1 gün, vb.)
    -   Özel tarih aralığı seçimi
3.  **Grafik İnteraksiyonu**:
    -   Mouse tekerleği ile zoom
    -   Ctrl + sürükle ile pan
    -   Reset Zoom butonu ile sıfırlama
    -   Fullscreen modu

### Geçmiş Veri Analizi

1.  "Geçmiş Veriler" sekmesine gidin
2.  Filtrelerinizi ayarlayın
3.  "Filtreyi Uygula" butonuna tıklayın
4.  Sonuçları tablo halinde görüntüleyin
5.  CSV veya Excel olarak dışa aktarın

## Composables (Vue 3 Utilities)

### useAutoRefresh

Otomatik veri yenileme işlevselliği sağlar:

javascript

```javascript
const { autoRefresh, toggleAutoRefresh } = useAutoRefresh(refreshCallback, 30000)
```

### useChartData

Sensör verilerini grafik formatına dönüştürür:

javascript

```javascript
const { chartConfigs, temperatureChartData } = useChartData(sensorData)
```

### useChartZoom

Chart.js zoom ve pan işlevlerini yönetir:

javascript

```javascript
const { chartOptions, resetAllChartsZoom } = useChartZoom()
```

### useDataLoading

Veri yükleme durumlarını yönetir:

javascript

```javascript
const { sensorData, loading, loadData } = useDataLoading(calculateTimeRange, getAggregationSettings, filters)
```

### useFilterPersistence

Filtre ayarlarını localStorage'da saklar:

javascript

```javascript
const { saveFilterToStorage, loadFilterFromStorage } = useFilterPersistence(filters, 'dashboard_')
```

### useTimeRange

Zaman aralığı hesaplamaları yapar:

javascript

```javascript
const { calculateTimeRange, isDateRangeValid } = useTimeRange(filters)
```

## Bileşen Geliştirme

### Yeni Bileşen Ekleme

1.  **Bileşen dosyası oluşturun:**

vue

```vue
<!-- src/components/YeniComponent.vue -->
<template>
  <div class="yeni-component">
    <!-- İçerik -->
  </div>
</template>

<script>
export default {
  name: 'YeniComponent',
  props: {
    // Props tanımları
  },
  setup() {
    // Composition API logic
  }
}
</script>

<style scoped>
/* Bileşene özel stiller */
</style>
```

2.  **Bileşeni kullanın:**

vue

```vue
<script>
import YeniComponent from '@/components/YeniComponent.vue'

export default {
  components: {
    YeniComponent
  }
}
</script>
```

### Stil Kuralları

-   **Scoped Styles**: Bileşen stillerinde `scoped` kullanın
-   **CSS Değişkenleri**: PrimeVue tema değişkenlerini kullanın
-   **Responsive Design**: Mobile-first yaklaşımı benimseyin
-   **Consistent Naming**: CSS sınıf adlarında kebab-case kullanın

## API Entegrasyonu

### Sensör Verileri

javascript

```javascript
// En son veriler
const latestData = await sensorService.getLatestSensorData()

// Zaman aralığına göre veriler
const historicalData = await sensorService.getSensorDataByTimeRange(
  startDate, 
  endDate, 
  sensorType, 
  aggregated, 
  bucket
)
```

### Kimlik Doğrulama

javascript

```javascript
// Giriş
const loginResult = await authService.login(username, password)

// Kayıt
const registerResult = await authService.register(username, email, password)

// Çıkış
authService.logout()
```
