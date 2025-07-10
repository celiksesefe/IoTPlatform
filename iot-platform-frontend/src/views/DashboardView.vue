<template>
  <div class="dashboard-view">
    <!-- Dashboard Başlık Bölümü -->
    <div class="dashboard-header">
      <h2>{{ t('sensor_dashboard') }}</h2>
      <!-- Son güncelleme zamanını göster -->
      <div class="last-updated" v-if="lastUpdated">
        {{ t('son_guncelleme') }}: {{ formatTimestamp(lastUpdated) }}
      </div>
    </div>

    <!-- En Son Sensor Verileri Paneli -->
    <StatsPanel 
      :latest-temp-humidity="latestTempHumidity" 
      :latest-co2="latestCo2" 
    />

    <!-- Filtre ve Kontrol Paneli -->
    <FilterPanel 
      v-model:selectedSensorType="selectedSensorType"
      v-model:selectedQuickRange="selectedQuickRange"
      v-model:customStart="customStart"
      v-model:customEnd="customEnd"
      :auto-refresh="autoRefresh"
      :is-date-range-valid="isDateRangeValid"
      @apply-filter="handleApplyFilter"
      @reset-filter="handleResetFilter"
      @toggle-auto-refresh="toggleAutoRefresh"
    >
      <template #extra-buttons>
        <Button 
          :label="t('reset_zoom')" 
          icon="pi pi-refresh" 
          class="p-button-secondary" 
          @click="resetAllChartsZoom" 
        />
      </template>
    </FilterPanel>

    <!-- Yükleniyor Durumu -->
    <LoadingSpinner 
      v-if="loading" 
      :message="t('loading_sensor_data')"
      height="300px"
    />

    <!-- Veri Yoksa -->
    <div v-else-if="noData" class="no-data-container">
      <i class="pi pi-info-circle"></i>
      <p>{{ t('no_data_available') }}</p>
    </div>

    <!-- Grafikler -->
    <div v-else class="charts-grid">
      <SensorChart
        v-for="chart in chartConfigs"
        :key="chart.id"
        v-bind="chart"
        @chart-reset="handleChartReset"
        @chart-fullscreen="handleChartFullscreen"
      />
    </div>
  </div>
</template>

<script>
import { ref, onMounted, onUnmounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useI18n } from 'vue-i18n'
import authService from '../services/authService'

import { useFilterPersistence } from '../composables/useFilterPersistence'
import { useTimeRange } from '../composables/useTimeRange'
import { useAutoRefresh } from '../composables/useAutoRefresh'
import { useDataLoading } from '../composables/useDataLoading'
import { useChartData } from '../composables/useChartData'
import { useChartZoom } from '../composables/useChartZoom'

import StatsPanel from '../components/StatsPanel.vue'
import FilterPanel from '../components/FilterPanel.vue'
import SensorChart from '../components/SensorChart.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import Button from 'primevue/button'

export default {
  name: 'DashboardView',
  components: {
    StatsPanel,
    FilterPanel,
    SensorChart,
    LoadingSpinner,
    Button
  },

  setup() {
    const router = useRouter()
    const { t } = useI18n()

    const today = ref(new Date())
    const customStart = ref(null)
    const customEnd = ref(null)
    const selectedSensorType = ref(null)
    const selectedQuickRange = ref('')
    
    const latestTempHumidity = ref(null)
    const latestCo2 = ref(null)


    const filters = {
      selectedSensorType,
      selectedQuickRange,
      customStart,
      customEnd
    }
    
    const { loadFilterFromStorage, resetFilter: resetFilterStorage, setupAutoSave } = 
      useFilterPersistence(filters, 'dashboard_')

    const { calculateTimeRange, isDateRangeValid, getAggregationSettings } = 
      useTimeRange(filters)

    const { 
      sensorData, 
      loading, 
      lastUpdated, 
      noData, 
      loadData, 
      clearData, 
      loadLatestSensorData 
    } = useDataLoading(calculateTimeRange, getAggregationSettings, filters)

    const { chartConfigs } = useChartData(sensorData)

    const {resetAllChartsZoom } = useChartZoom()

    const refreshCallback = async () => {
      await loadData()
      const latestData = await loadLatestSensorData()
      latestTempHumidity.value = latestData.latestTempHumidity
      latestCo2.value = latestData.latestCo2
    }
    
    const { autoRefresh, toggleAutoRefresh } = useAutoRefresh(refreshCallback)

    
    const handleApplyFilter = async () => {
      resetAllChartsZoom()
      await loadData()
    }

    const handleResetFilter = () => {
      resetFilterStorage()
      clearData()
      latestTempHumidity.value = null
      latestCo2.value = null
    }

    const handleChartReset = (chartId) => {
      console.log(`Chart ${chartId} zoom reset`)
    }

    const handleChartFullscreen = ({ id, fullscreen }) => {
      console.log(`Chart ${id} fullscreen: ${fullscreen}`)
    }

    
    const formatTimestamp = (timestamp) => {
      return new Date(timestamp).toLocaleString('tr-TR')
    }

    
    onMounted(async () => {
      // Kullanıcı giriş kontrolü
      if (!authService.isAuthenticated()) {
        router.push('/login')
        return
      }

      document.title = 'Dashboard - IoT Platform'

      // Filtreleri yükle ve auto-save'i aktifleştir (useFilterPersistence.js)
      loadFilterFromStorage()
      setupAutoSave()

      // İlk verileri yükle
      const latestData = await loadLatestSensorData()
      latestTempHumidity.value = latestData.latestTempHumidity
      latestCo2.value = latestData.latestCo2

      // Ana verileri yükle
      await loadData()
    })

    onUnmounted(() => {
    })

    
    // Filtre değişikliklerinde en son verileri güncelle
    watch([selectedSensorType, selectedQuickRange, customStart, customEnd], async () => {
      const latestData = await loadLatestSensorData()
      latestTempHumidity.value = latestData.latestTempHumidity
      latestCo2.value = latestData.latestCo2
    })

    // Custom range seçilirse tarihleri temizle
    watch(selectedQuickRange, (val) => {
      if (val === 'custom') {
        customEnd.value = null
        customStart.value = null
      }
    })

    return {
      today,
      customStart,
      customEnd,
      selectedSensorType,
      selectedQuickRange,
      latestTempHumidity,
      latestCo2,
      loading,
      lastUpdated,
      noData,
      isDateRangeValid,
      autoRefresh,
      chartConfigs,
      
      handleApplyFilter,
      handleResetFilter,
      handleChartReset,
      handleChartFullscreen,
      toggleAutoRefresh,
      resetAllChartsZoom,
      
      formatTimestamp,
      t
    }
  }
}
</script>

<style scoped>
.dashboard-view {
  display: flex;
  flex-direction: column;
  gap: 2rem;
  min-height: 0;
  flex: 1 1 auto;
  height: 100%;
  align-items: center;
  justify-content: flex-start;
}

.dashboard-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
  width: 100%;
  max-width: 1000px;
}

.dashboard-header h2 {
  color: #2c3e50;
  margin: 0;
  font-size: 1.5rem;
  font-weight: 600;
}

.last-updated {
  color: #7f8c8d;
  font-size: 0.9rem;
  font-weight: 500;
}

.no-data-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 300px;
  background: white;
  border-radius: 0.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 2rem;
  text-align: center;
  width: 100%;
  max-width: 1000px;
  margin: 0 auto;
  color: #666;
  gap: 1rem;
}

.no-data-container i {
  font-size: 3rem;
  color: #bdc3c7;
}

.no-data-container p {
  margin: 0;
  font-size: 1.1rem;
  font-weight: 500;
}

.charts-grid {
  display: flex;
  flex-direction: column;
  gap: 2rem;
  width: 100%;
  max-width: 1000px;
  margin: 0 auto;
}


@media (max-width: 1100px) {
  .dashboard-header,
  .no-data-container,
  .charts-grid {
    max-width: 99vw;
    min-width: 0;
  }
  
  .dashboard-view {
    padding: 0 1rem;
  }
}

@media (max-width: 768px) {
  .dashboard-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.5rem;
  }
  
  .dashboard-header h2 {
    font-size: 1.3rem;
  }
  
  .last-updated {
    font-size: 0.8rem;
  }
  
  .no-data-container {
    height: 250px;
    padding: 1.5rem;
  }
  
  .no-data-container i {
    font-size: 2.5rem;
  }
  
  .no-data-container p {
    font-size: 1rem;
  }
}

@media (max-width: 480px) {
  .dashboard-view {
    gap: 1.5rem;
    padding: 0 0.5rem;
  }
  
  .dashboard-header h2 {
    font-size: 1.2rem;
  }
  
  .last-updated {
    font-size: 0.75rem;
  }
}
</style>