<template>
  <!-- Filtre ve Kontrol Paneli -->
  <div class="controls-panel">
    <div class="filter-row">
      <!-- Sensor Tipi Seçimi -->
      <div class="filter-group">
        <label>{{ t('sensor_type') }}:</label>
        <Dropdown
          :modelValue="selectedSensorType"
          @update:modelValue="$emit('update:selectedSensorType', $event)"
          :options="sensorTypes"
          optionLabel="name"
          optionValue="value"
          :placeholder="t('all_types')"
        />
      </div>

      <!-- Hızlı Zaman Aralığı Seçimi -->
      <div class="filter-group">
        <label>{{ t('quick_time_range') }}:</label>
        <Dropdown
          :modelValue="selectedQuickRange"
          @update:modelValue="$emit('update:selectedQuickRange', $event)"
          :options="quickRanges"
          optionLabel="label"
          optionValue="value"
          :placeholder="t('select_range')"
        />
      </div>

      <!-- Özel Tarih Aralığı (sadece 'custom' seçiliyse görünür) -->
      <template v-if="selectedQuickRange === 'custom'">
        <div class="filter-group">
          <label>{{ t('start_datetime') }}:</label>
          <Calendar
            :modelValue="customStart"
            @update:modelValue="$emit('update:customStart', $event)"
            :showTime="true"
            :hourFormat="'24'"
            :showSeconds="true"
            :maxDate="customEnd"
            :manualInput="true"
            :placeholder="t('select_start_datetime')"
          />
        </div>
        <div class="filter-group">
          <label>{{ t('end_datetime') }}:</label>
          <Calendar
            :modelValue="customEnd"
            @update:modelValue="$emit('update:customEnd', $event)"
            :showTime="true"
            :hourFormat="'24'"
            :showSeconds="true"
            :minDate="customStart"
            :maxDate="today"
            :manualInput="true"
            :placeholder="t('select_end_datetime')"
          />
        </div>
      </template>

      <!-- Kontrol Butonları -->
      <Button 
        :label="t('apply_filter')" 
        icon="pi pi-filter" 
        @click="$emit('apply-filter')" 
        :disabled="!isDateRangeValid" 
      />
      
      <Button 
        :label="t('reset_filter')" 
        icon="pi pi-times" 
        class="p-button-secondary" 
        @click="$emit('reset-filter')" 
      />

      <!-- Dashboard'a özel butonlar (slot ile esneklik) -->
      <slot name="extra-buttons"></slot>

      <!-- Otomatik Yenileme Butonu -->
      <Button 
        :label="t('auto_refresh')" 
        :icon="autoRefresh ? 'pi pi-pause' : 'pi pi-play'"
        :class="autoRefresh ? 'p-button-warning' : 'p-button-success'"
        @click="$emit('toggle-auto-refresh')"
      />
    </div>
  </div>
</template>

<script>
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import Dropdown from 'primevue/dropdown'
import Calendar from 'primevue/calendar'
import Button from 'primevue/button'

export default {
  name: 'FilterPanel',
  components: {
    Dropdown,
    Calendar,
    Button
  },
  
  props: {
    // Filtre değerleri
    selectedSensorType: {
      type: [String, Object],
      default: null
    },
    selectedQuickRange: {
      type: String,
      default: ''
    },
    customStart: {
      type: Date,
      default: null
    },
    customEnd: {
      type: Date,
      default: null
    },
    
    // Kontrol durumları
    autoRefresh: {
      type: Boolean,
      default: false
    },
    
    // Tarih validasyonu
    isDateRangeValid: {
      type: Boolean,
      default: false
    }
  },

  emits: [
    'update:selectedSensorType',
    'update:selectedQuickRange', 
    'update:customStart',
    'update:customEnd',
    'apply-filter',
    'reset-filter',
    'toggle-auto-refresh'
  ],

  setup() {
    const { t } = useI18n()
    const today = new Date()

    // Sensor tipi seçenekleri
    const sensorTypes = computed(() => [
      { name: t('all_types'), value: null },
      { name: t('temperature_humidity'), value: 'temperature-humidity' },
      { name: t('co2'), value: 'co2'}
    ])

    // Hızlı zaman aralığı seçenekleri
    const quickRanges = computed(() => [
      { label: t('last_1_minute'), value: '1m' },
      { label: t('last_5_minutes'), value: '5m' },
      { label: t('last_10_minutes'), value: '10m' },
      { label: t('last_15_minutes'), value: '15m' },
      { label: t('last_30_minutes'), value: '30m' },
      { label: t('last_1_hour'), value: '1h' },
      { label: t('last_6_hours'), value: '6h' },
      { label: t('last_12_hours'), value: '12h' },
      { label: t('last_1_day'), value: '1d' },
      { label: t('last_7_days'), value: '7d' },
      { label: t('custom_range'), value: 'custom' }
    ])

    return {
      t,
      today,
      sensorTypes,
      quickRanges
    }
  }
}
</script>

<style scoped>
.controls-panel {
  background: white;
  border-radius: 0.5rem;
  padding: 1.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  width: 100%;
  max-width: 1000px;
  margin: 0 auto;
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

.filter-group label {
  font-weight: 500;
  color: #2c3e50;
  margin-bottom: 0.5rem;
}

@media (max-width: 1100px) {
  .controls-panel {
    max-width: 99vw;
    min-width: 0;
  }
}

@media (max-width: 768px) {
  .filter-row {
    flex-direction: column;
  }
  
  .filter-group {
    min-width: 150px;
  }
}
</style>