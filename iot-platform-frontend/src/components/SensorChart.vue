<template>
  <div v-if="show" class="chart-card" :id="id">
    <div class="chart-header">
      <h3>{{ t(title) }}</h3>
      <div class="chart-controls" v-if="showControls">
        <button 
          @click="resetZoom" 
          class="chart-control-btn"
          :title="t('reset_zoom')"
        >
          <i class="pi pi-refresh"></i>
        </button>
        <button 
          @click="toggleFullscreen" 
          class="chart-control-btn"
          :title="fullscreen ? 'Exit Fullscreen' : 'Fullscreen'"
        >
          <i :class="fullscreen ? 'pi pi-window-minimize' : 'pi pi-window-maximize'"></i>
        </button>
      </div>
    </div>
    
    <div 
      class="chart-container" 
      :class="{ 'fullscreen-chart': fullscreen }"
    >
      <Chart 
        :type="type" 
        :data="data" 
        :options="chartOptions" 
        class="chart"
        :class="{ 'fullscreen': fullscreen }"
      />
    </div>

    <!-- Veri yoksa bilgi mesajı -->
    <div v-if="!hasData" class="no-chart-data">
      <i class="pi pi-info-circle"></i>
      <span>{{ t('no_data_available') }}</span>
    </div>
  </div>
</template>

<script>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useI18n } from 'vue-i18n'
import Chart from 'primevue/chart'
import { useChartZoom } from '../composables/useChartZoom'

export default {
  name: 'SensorChart',
  components: {
    Chart
  },
  
  props: {
    id: {
      type: String,
      required: true
    },
    
    type: {
      type: String,
      default: 'line'
    },
    
    title: {
      type: String,
      required: true
    },
    
    data: {
      type: Object,
      required: true
    },
    
    show: {
      type: Boolean,
      default: true
    },
    
    showControls: {
      type: Boolean,
      default: true
    },
    
    customOptions: {
      type: Object,
      default: () => ({})
    }
  },

  emits: ['chart-reset', 'chart-fullscreen'],

  setup(props, { emit }) {
    const { t } = useI18n()
    const { chartOptions: defaultChartOptions, resetChartZoom } = useChartZoom()
    
    const fullscreen = ref(false)

    // Chart verisi var mı kontrolü
    const hasData = computed(() => {
      return props.data?.datasets?.[0]?.data?.length > 0
    })

    // Chart seçeneklerini birleştir
    const chartOptions = computed(() => {
      return {
        ...defaultChartOptions,
        ...props.customOptions,
        // Fullscreen modda yüksekliği artır
        ...(fullscreen.value && {
          maintainAspectRatio: false,
          aspectRatio: fullscreen.value ? 3 : 2
        })
      }
    })

    // Chart zoom'unu sıfırla
    const resetZoom = () => {
      resetChartZoom(props.id)
      emit('chart-reset', props.id)
    }

    // Fullscreen toggle
    const toggleFullscreen = () => {
      fullscreen.value = !fullscreen.value
      emit('chart-fullscreen', { id: props.id, fullscreen: fullscreen.value })
      
      // Fullscreen değişikliğinde chart'ı yeniden boyutlandır
      setTimeout(() => {
        window.dispatchEvent(new Event('resize'))
      }, 100)
    }

    // ESC tuşu ile fullscreen'den çık
    const handleKeydown = (event) => {
      if (event.key === 'Escape' && fullscreen.value) {
        toggleFullscreen()
      }
    }

    onMounted(() => {
      document.addEventListener('keydown', handleKeydown)
    })

    onUnmounted(() => {
      document.removeEventListener('keydown', handleKeydown)
    })

    return {
      t,
      fullscreen,
      hasData,
      chartOptions,
      resetZoom,
      toggleFullscreen
    }
  }
}
</script>

<style scoped>
.chart-card {
  background: #ffffff;
  border-radius: 0.5rem;
  padding: 1.5rem;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
  border: 1px solid #e0e6ed;
  transition: all 0.3s ease;
  position: relative;
}

.chart-card:hover {
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
}

.chart-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
  padding-bottom: 0.5rem;
  border-bottom: 1px solid #f0f0f0;
}

.chart-header h3 {
  margin: 0;
  color: #2c3e50;
  font-size: 1.1rem;
  font-weight: 600;
}

.chart-controls {
  display: flex;
  gap: 0.5rem;
}

.chart-control-btn {
  background: transparent;
  border: 1px solid #ddd;
  border-radius: 4px;
  padding: 0.4rem 0.6rem;
  cursor: pointer;
  color: #666;
  transition: all 0.2s ease;
  font-size: 0.9rem;
}

.chart-control-btn:hover {
  background: #f8f9fa;
  border-color: #3498db;
  color: #3498db;
}

.chart-control-btn:active {
  transform: scale(0.95);
}

.chart-container {
  position: relative;
  transition: all 0.3s ease;
}

.chart {
  height: 300px;
  width: 100%;
  transition: all 0.3s ease;
}

.fullscreen-chart {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  z-index: 1000;
  background: white;
  padding: 2rem;
  display: flex;
  flex-direction: column;
}

.chart.fullscreen {
  height: calc(100vh - 120px) !important;
  flex: 1;
}

.no-chart-data {
  display: flex;
  align-items: center;
  justify-content: center;
  height: 200px;
  color: #999;
  font-style: italic;
  gap: 0.5rem;
}

.no-chart-data i {
  font-size: 1.2rem;
}

@media (max-width: 768px) {
  .chart-card {
    padding: 1rem;
  }
  
  .chart-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.5rem;
  }
  
  .chart-controls {
    align-self: flex-end;
  }
  
  .chart {
    height: 250px;
  }
  
  .fullscreen-chart {
    padding: 1rem;
  }
  
  .chart.fullscreen {
    height: calc(100vh - 80px) !important;
  }
}

@media (max-width: 480px) {
  .chart {
    height: 200px;
  }
  
  .chart-header h3 {
    font-size: 1rem;
  }
  
  .chart-control-btn {
    padding: 0.3rem 0.5rem;
    font-size: 0.8rem;
  }
}

@keyframes fadeIn {
  from {
    opacity: 0;
    transform: scale(0.95);
  }
  to {
    opacity: 1;
    transform: scale(1);
  }
}

.fullscreen-chart {
  animation: fadeIn 0.3s ease;
}
</style> 
