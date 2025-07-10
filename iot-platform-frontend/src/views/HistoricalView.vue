<template>
  <div class="historical-view">
    <div class="container">
      <div class="historical-header">
        <h2>{{ t('sensor_history') }}</h2>
        <div class="user-info">
          {{ t('user') }}: {{ currentUser?.username }}
        </div>
      </div>
    </div>

    <div class="container">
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
            :label="t('export_csv')"
            icon="pi pi-file"
            class="p-button-outlined"
            @click="exportCSV"
            :disabled="!sensorData.length"
          />
          <Button
            :label="t('export_excel')"
            icon="pi pi-file-excel"
            class="p-button-success"
            @click="exportExcel"
            :disabled="!sensorData.length"
          />
        </template>
      </FilterPanel>
    </div>

    <div class="container">
      <LoadingSpinner
        v-if="loading"
        :message="t('loading_data')"
        height="300px"
      />
      <div v-else-if="authError" class="error-container">
        <i class="pi pi-exclamation-triangle"></i>
        <p>{{ t('authentication_failed') }}</p>
        <Button :label="t('login_again')" @click="goToLogin" />
      </div>
      <div v-else-if="noData" class="no-data-container">
        <p>{{ t('no_data_available') }}</p>
      </div>
      <div v-else class="data-view">
        <div class="data-summary">
          <p><strong>{{ t('total_records') }}:</strong> {{ sensorData.length }}</p>
          <p v-if="lastUpdated"><strong>{{ t('last_updated') }}:</strong> {{ formatTimestamp(lastUpdated) }}</p>
        </div>
        <DataTable
          :value="sensorData"
          stripedRows
          paginator
          :rows="15"
          :rowsPerPageOptions="[10, 15, 25, 50]"
          tableStyle="min-width: 50rem"
          sortField="timestamp"
          :sortOrder="-1"
          class="sensor-table"
        >
          <Column field="type" :header="t('sensor_type')" sortable>
            <template #body="slotProps">
              <span class="sensor-type-badge" :class="getSensorTypeClass(slotProps.data.type)">
                {{ getSensorTypeLabel(slotProps.data.type) }}
              </span>
            </template>
          </Column>
          <Column field="timestamp" :header="t('timestamp')" sortable>
            <template #body="slotProps">
              {{ formatTimestamp(slotProps.data.timestamp) }}
            </template>
          </Column>
          <Column field="temperature" :header="t('temperature')" sortable>
            <template #body="slotProps">
              {{ formatValue('temperature', slotProps.data.temperature) }}
            </template>
          </Column>
          <Column field="humidity" :header="t('humidity')" sortable>
            <template #body="slotProps">
              {{ formatValue('humidity', slotProps.data.humidity) }}
            </template>
          </Column>
          <Column field="co2" :header="t('co2')" sortable>
            <template #body="slotProps">
              {{ formatValue('co2', slotProps.data.co2) }}
            </template>
          </Column>
          <Column field="battery" :header="t('battery')" sortable>
            <template #body="slotProps">
              <span :class="getBatteryClass(slotProps.data.battery)">
                {{ formatValue('battery', slotProps.data.battery) }}
              </span>
            </template>
          </Column>
        </DataTable>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useI18n } from 'vue-i18n'
import authService from '../services/authService'
import { useFilterPersistence } from '../composables/useFilterPersistence'
import { useTimeRange } from '../composables/useTimeRange'
import { useDataLoading } from '../composables/useDataLoading'
import { useAutoRefresh } from '../composables/useAutoRefresh'
import Button from 'primevue/button'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import FilterPanel from '../components/FilterPanel.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import * as XLSX from 'xlsx'
import { saveAs } from 'file-saver'

const { t } = useI18n()
const router = useRouter()

// Filtre değişkenleri
const selectedSensorType = ref(null)
const selectedQuickRange = ref('1h')
const customStart = ref(null)
const customEnd = ref(null)
const filters = { selectedSensorType, selectedQuickRange, customStart, customEnd }

// Filtreleri localStorage’a kaydetme/yükleme
const { saveFilterToStorage, loadFilterFromStorage, resetFilter, setupAutoSave } =
  useFilterPersistence(filters, 'historical_')

// Zaman aralığı ve aggregation ayarları
const { calculateTimeRange, isDateRangeValid } = useTimeRange(filters)

// Data loading composable
const {
  sensorData,
  loading,
  lastUpdated,
  loadingError: authError,
  noData,
  loadData,
  clearData
} = useDataLoading(calculateTimeRange, () => ({ isAggregated: false, selectedBucket: null }), filters)

watch(sensorData, (val) => {
  if (val && val.length) {
    console.log("İlk 1 veri (API'den geldiği haliyle):", val[0]);
    // Sadece temperature örneği
    console.log("Sıcaklık ham:", val[0].temperature, typeof val[0].temperature);
    // Tüm JSON haliyle
    console.log("Tüm veri:", JSON.stringify(val[0]));
  }
});

// Otomatik yenileme composable
const { autoRefresh, toggleAutoRefresh } = useAutoRefresh(loadData, 30000)

// Kullanıcı bilgisi
const currentUser = ref(null)

onMounted(() => {
  if (!authService.isAuthenticated()) {
    router.push('/login')
    return
  }
  currentUser.value = authService.getUser()
  document.title = t('historical')
  loadFilterFromStorage()
  setupAutoSave()
  loadData()
})

// Buton Eventleri
const handleApplyFilter = () => {
  saveFilterToStorage()
  loadData()
}

const handleResetFilter = () => {
  resetFilter()
  clearData()
}

const goToLogin = () => {
  authService.logout()
  router.push('/login')
}

// Gösterim: Sadece birim ekle, value doğrudan göster
const formatValue = (field, value) => {
  if (value === null || value === undefined) return '-'
  switch (field) {
    case 'temperature': return `${value}°C`
    case 'humidity': return `${value}%`
    case 'battery': return `${value}%`
    case 'co2': return `${value} ppm`
    default: return value
  }
}

// Export: Orijinal ham değer
const exportCSV = () => {
  if (!sensorData.value.length) return
  const headers = Object.keys(sensorData.value[0])
  const csvRows = [
    headers.join(','),
    ...sensorData.value.map(row =>
      headers.map(h => JSON.stringify(row[h] ?? '')).join(',')
    )
  ]
  const blob = new Blob([csvRows.join('\n')], { type: 'text/csv;charset=utf-8;' })
  saveAs(blob, generateFilename('csv'))
}

const exportExcel = () => {
  if (!sensorData.value.length) return
  const worksheet = XLSX.utils.json_to_sheet(sensorData.value)
  const workbook = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(workbook, worksheet, 'Sensor Data')
  const excelBuffer = XLSX.write(workbook, { bookType: 'xlsx', type: 'array' })
  const blob = new Blob([excelBuffer], { type: 'application/octet-stream' })
  saveAs(blob, generateFilename('xlsx'))
}

// Yardımcılar
const formatTimestamp = (timestamp) =>
  new Date(timestamp).toLocaleString('tr-TR')

const getSensorTypeLabel = (type) => {
  switch (type) {
    case 'temperature-humidity': return t('temperature_humidity')
    case 'co2': return t('co2')
    default: return type || t('unknown')
  }
}

const getSensorTypeClass = (type) => {
  switch (type) {
    case 'temperature-humidity': return 'temp-humidity-badge'
    case 'co2': return 'co2-badge'
    default: return 'unknown-badge'
  }
}

const getBatteryClass = (battery) => {
  if (battery === null || battery === undefined) return ''
  if (battery <= 20) return 'battery-low'
  if (battery <= 50) return 'battery-medium'
  return 'battery-high'
}

const generateFilename = (ext) => {
  const now = new Date()
  const pad = (n) => String(n).padStart(2, '0')
  const datePart = `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`
  const timePart = `${pad(now.getHours())}-${pad(now.getMinutes())}`
  return `sensor-data_${datePart}_${timePart}.${ext}`
}
</script>

<style scoped>
.historical-view {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

.historical-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
  width: 100%;
  max-width: 1000px;
}

.historical-header h2 {
  color: #2c3e50;
  margin: 0;
  font-size: 1.5rem;
  font-weight: 600;
}


.user-info {
  color: #7f8c8d;
  font-size: 0.9rem;
}

/* YENİ EKLENDİ: ORTA HİZALAMA İÇİN */
.container {
  max-width: 1000px;
  width: 100%;
  margin: 0 auto;
}

/* diğer stiller aşağıda aynı */
.controls-panel {
  background: white;
  border-radius: 0.5rem;
  padding: 1.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.filter-row {
  display: flex;
  flex-wrap: wrap;
  align-items: flex-end;
  gap: 1.5rem;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  min-width: 200px;
}

.loading-container, .no-data-container, .error-container {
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
  gap: 1rem;
}

.error-container {
  color: #c62828;
}

.error-container i {
  font-size: 2rem;
}

.data-view {
  background: white;
  border-radius: 0.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 1.5rem;
}

.data-summary {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
  padding: 1rem;
  background: #f8f9fa;
  border-radius: 0.25rem;
}

.data-summary p {
  margin: 0;
  color: #2c3e50;
}

.sensor-table {
  margin-top: 1rem;
}

.sensor-type-badge {
  padding: 0.25rem 0.5rem;
  border-radius: 0.25rem;
  font-size: 0.875rem;
  font-weight: 500;
}

.temp-humidity-badge {
  background-color: #e3f2fd;
  color: #1976d2;
}

.co2-badge {
  background-color: #e8f5e8;
  color: #2e7d32;
}

.unknown-badge {
  background-color: #f5f5f5;
  color: #666;
}

.battery-low {
  color: #d32f2f;
  font-weight: 600;
}

.battery-medium {
  color: #f57c00;
  font-weight: 500;
}

.battery-high {
  color: #388e3c;
  font-weight: 500;
}

@media (max-width: 768px) {
  .historical-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.5rem;
  }

  .container {
    max-width: 99vw;
    min-width: 0;
    padding-left: 0.5rem;
    padding-right: 0.5rem;
  }

  .filter-row {
    flex-direction: column;
  }

  .data-summary {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.5rem;
  }
}
</style>
