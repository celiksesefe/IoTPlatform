<template>
  <!-- 📊 En Son Gelen Sensor Verilerinin Gösterildiği Panel -->
  <div class="stats-panel">
    <!-- Sıcaklık Göstergesi (Bar Chart Tarzında) -->
    <div class="stat-box">
      <div class="stat-header">🌡️ {{ t('temperature') }}</div>
      <div class="temperature-bar">
        <!-- Sıcaklık değerine göre dolum oranı -->
        <div 
          class="fill" 
          :style="{ width: Math.min(Math.max((latestTempHumidity?.temperature || 0), 0), 100) + '%' }"
        ></div>
      </div>
      <div class="stat-value">{{ formatTemperature(latestTempHumidity?.temperature) }}</div>
    </div>

    <!-- Nem Göstergesi (Dairesel İlerleme Çubuğu) -->
    <div class="stat-box">
      <div class="stat-header">💧 {{ t('humidity') }}</div>
      <div class="circular-progress">
        <svg viewBox="0 0 36 36">
          <!-- Arkaplan dairesi -->
          <path 
            class="bg"
            d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831" 
          />
          <!-- İlerleme dairesi - nem değerine göre dolum -->
          <path 
            class="progress"
            :stroke-dasharray="(latestTempHumidity?.humidity || 0) + ', 100'"
            d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831" 
          />
        </svg>
        <div class="circular-text">{{ formatHumidity(latestTempHumidity?.humidity) }}</div>
      </div>
    </div>

    <!-- Sıcaklık-Nem Sensörü Batarya Göstergesi -->
    <div class="stat-box">
      <div class="stat-header">🔋 {{ t('battery') }} ({{ t('temperature_humidity') }})</div>
      <div class="circular-progress">
        <svg viewBox="0 0 36 36">
          <path 
            class="bg"
            d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831" 
          />
          <!-- Batarya seviyesine göre dairesel dolum -->
          <path 
            class="progress"
            :class="getBatteryProgressClass(latestTempHumidity?.battery)"
            :stroke-dasharray="(latestTempHumidity?.battery || 0) + ', 100'"
            d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831" 
          />
        </svg>
        <div class="circular-text">{{ formatBattery(latestTempHumidity?.battery) }}</div>
      </div>
    </div>

    <!-- CO2 Seviye Göstergesi (Renkli Kutu) -->
    <div class="stat-box">
      <div class="stat-header">🌫️ {{ t('co2') }}</div>
      <!-- CO2 seviyesine göre renk değişen gösterge -->
      <div :class="['co2-indicator', getCo2LevelClass(latestCo2?.co2)]">
        {{ formatCo2(latestCo2?.co2) }}
      </div>
    </div>

    <!-- CO2 Sensörü Batarya Göstergesi -->
    <div class="stat-box">
      <div class="stat-header">🔋 {{ t('battery') }} ({{ t('co2') }})</div>
      <div class="circular-progress">
        <svg viewBox="0 0 36 36">
          <path 
            class="bg"
            d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831" 
          />
          <path 
            class="progress"
            :class="getBatteryProgressClass(latestCo2?.battery)"
            :stroke-dasharray="(latestCo2?.battery || 0) + ', 100'"
            d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831" 
          />
        </svg>
        <div class="circular-text">{{ formatBattery(latestCo2?.battery) }}</div>
      </div>
    </div>
  </div>
</template>

<script>
import { useI18n } from 'vue-i18n'

export default {
  name: 'StatsPanel',
  
  props: {
    // En son sensor verileri
    latestTempHumidity: {
      type: Object,
      default: null
    },
    latestCo2: {
      type: Object,
      default: null
    }
  },

  setup() {
    const { t } = useI18n()

    // Değer formatlama fonksiyonları
    const formatTemperature = (value) => {
      return value != null ? `${value} °C` : '-'
    }

    const formatHumidity = (value) => {
      return value != null ? `${value}%` : '-'
    }

    const formatBattery = (value) => {
      return value != null ? `${value}%` : '-'
    }

    const formatCo2 = (value) => {
      return value != null ? `${value} ppm` : '-'
    }

    // CO2 seviyesine göre CSS sınıfı döndür
    const getCo2LevelClass = (co2) => {
      if (co2 == null) return 'co2-unknown'
      if (co2 < 800) return 'co2-low'        // Düşük - Yeşil
      if (co2 < 1200) return 'co2-medium'    // Orta - Sarı
      return 'co2-high'                       // Yüksek - Kırmızı
    }

    // Batarya seviyesine göre progress rengi
    const getBatteryProgressClass = (battery) => {
      if (battery == null) return 'battery-unknown'
      if (battery <= 20) return 'battery-low'      // Kırmızı
      if (battery <= 50) return 'battery-medium'   // Sarı
      return 'battery-high'                         // Yeşil
    }

    return {
      t,
      formatTemperature,
      formatHumidity,
      formatBattery,
      formatCo2,
      getCo2LevelClass,
      getBatteryProgressClass
    }
  }
}
</script>

<style scoped>
/* ===== İSTATİSTİK PANELİ STİLLERİ ===== */
.stats-panel {
  display: flex;
  flex-wrap: wrap;
  justify-content: center;
  gap: 1.5rem;
  margin-bottom: 2rem;
}

/* Her bir istatistik kutusu */
.stat-box {
  width: 180px;
  height: 180px;
  background: #ffffff;
  border: 1px solid #dcdcdc;
  border-radius: 12px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.05);
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 1rem;
  transition: box-shadow 0.3s ease;
}

.stat-box:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.stat-header {
  font-weight: 600;
  font-size: 1.1rem;
  margin-bottom: 0.5rem;
  color: #2c3e50;
}

.stat-value {
  font-size: 1.3rem;
  font-weight: bold;
  color: #333;
  margin-top: 0.5rem;
}

/* ===== SICAKLIK BAR GÖSTERGESİ ===== */
.temperature-bar {
  width: 100%;
  height: 20px;
  background-color: #f2f2f2;
  border-radius: 10px;
  overflow: hidden;
  margin-bottom: 0.5rem;
}

.temperature-bar .fill {
  height: 100%;
  background: linear-gradient(90deg, #3498db 0%, #e74c3c 100%);
  transition: width 0.5s ease-in-out;
  border-radius: 10px;
}

/* ===== DAİRESEL İLERLEME ÇUBUĞU ===== */
.circular-progress {
  position: relative;
  width: 80px;
  height: 80px;
}

.circular-progress svg {
  width: 100%;
  height: 100%;
  transform: rotate(-90deg); /* Üstten başlamak için döndür */
}

.circular-progress .bg {
  fill: none;
  stroke: #e6e6e6;      /* Arkaplan rengi */
  stroke-width: 3;
}

.circular-progress .progress {
  fill: none;
  stroke-width: 3;
  stroke-linecap: round; /* Yuvarlak uçlar */
  transition: stroke-dasharray 0.5s ease;
}

/* Batarya seviye renkleri */
.battery-high {
  stroke: #2ecc71;  
}

.battery-medium {
  stroke: #f1c40f;  
}

.battery-low {
  stroke: #e74c3c;  
}

.battery-unknown {
  stroke: #95a5a6;  
}

/* Nem için varsayılan mavi renk */
.circular-progress .progress:not([class*="battery"]) {
  stroke: #3498db;  /* Mavi */
}

.circular-text {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  font-size: 1rem;
  font-weight: bold;
  color: #333;
}

/* ===== CO2 SEVİYE GÖSTERGESİ ===== */
.co2-indicator {
  font-size: 1.4rem;
  font-weight: bold;
  padding: 0.3rem 0.6rem;
  border-radius: 0.4rem;
  color: #fff;
  transition: all 0.3s ease;
  min-width: 80px;
  text-align: center;
}

/* CO2 seviye renkleri */
.co2-low {
  background-color: #2ecc71;    
}

.co2-medium {
  background-color: #f1c40f;    
}

.co2-high {
  background-color: #e74c3c;    
}

.co2-unknown {
  background-color: #95a5a6;    
  color: #fff;
}

@media (max-width: 768px) {
  .stats-panel {
    gap: 1rem;
  }
  
  .stat-box {
    width: 160px;
    height: 160px;
  }
}

@media (max-width: 480px) {
  .stat-box {
    width: 140px;
    height: 140px;
  }
  
  .stat-header {
    font-size: 1rem;
  }
  
  .stat-value {
    font-size: 1.1rem;
  }
}
</style>