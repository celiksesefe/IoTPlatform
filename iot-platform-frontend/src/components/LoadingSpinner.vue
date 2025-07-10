<template>
  <div class="loading-container" :class="containerClass">
    <ProgressSpinner 
      :style="{ width: size, height: size }" 
      :strokeWidth="strokeWidth"
      :fill="fill"
      :animationDuration="animationDuration"
    />
    <p v-if="message" class="loading-message">{{ message }}</p>
    <div v-if="showProgress" class="progress-info">
      <div class="progress-bar">
        <div class="progress-fill" :style="{ width: progress + '%' }"></div>
      </div>
      <span class="progress-text">{{ progress }}%</span>
    </div>
  </div>
</template>

<script>
import ProgressSpinner from 'primevue/progressspinner'

export default {
  name: 'LoadingSpinner',
  components: {
    ProgressSpinner
  },
  
  props: {
    message: {
      type: String,
      default: ''
    },
    
    size: {
      type: String,
      default: '50px'
    },
    
    strokeWidth: {
      type: String,
      default: '2'
    },
    
    fill: {
      type: String,
      default: 'var(--surface-ground)'
    },
    
    animationDuration: {
      type: String,
      default: '2s'
    },
    
    showProgress: {
      type: Boolean,
      default: false
    },
    
    progress: {
      type: Number,
      default: 0,
      validator: (value) => value >= 0 && value <= 100
    },
    
    height: {
      type: String,
      default: '300px'
    },
    
    overlay: {
      type: Boolean,
      default: false
    },
    
    containerClass: {
      type: String,
      default: ''
    }
  }
}
</script>

<style scoped>
.loading-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  background: white;
  border-radius: 0.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 2rem;
  text-align: center;
  width: 100%;
  max-width: 1000px;
  margin: 0 auto;
  min-height: v-bind(height);
  position: relative;
}

.loading-container.overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  z-index: 9999;
  background: rgba(255, 255, 255, 0.95);
  backdrop-filter: blur(4px);
  max-width: none;
  border-radius: 0;
  box-shadow: none;
  min-height: 100vh;
}

.loading-message {
  margin-top: 1rem;
  color: #666;
  font-size: 1rem;
  font-weight: 500;
  margin-bottom: 0;
}

.progress-info {
  margin-top: 1.5rem;
  width: 100%;
  max-width: 300px;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.5rem;
}

.progress-bar {
  width: 100%;
  height: 8px;
  background-color: #e9ecef;
  border-radius: 4px;
  overflow: hidden;
  position: relative;
}

.progress-fill {
  height: 100%;
  background: linear-gradient(90deg, #3498db, #2ecc71);
  border-radius: 4px;
  transition: width 0.3s ease;
  position: relative;
}

.progress-fill::after {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: linear-gradient(
    90deg,
    transparent 0%,
    rgba(255, 255, 255, 0.3) 50%,
    transparent 100%
  );
  animation: shimmer 1.5s infinite;
}

.progress-text {
  font-size: 0.9rem;
  color: #666;
  font-weight: 600;
  min-width: 40px;
  text-align: center;
}

@keyframes shimmer {
  0% {
    transform: translateX(-100%);
  }
  100% {
    transform: translateX(100%);
  }
}

:deep(.p-progress-spinner-circle) {
  animation: progress-spinner-dash 1.5s ease-in-out infinite,
             progress-spinner-color 6s ease-in-out infinite;
}

@keyframes progress-spinner-color {
  100%,
  0% {
    stroke: #3498db;
  }
  40% {
    stroke: #2ecc71;
  }
  66% {
    stroke: #e74c3c;
  }
  80%,
  90% {
    stroke: #f39c12;
  }
}

.loading-container:not(.overlay) {
  animation: pulse 2s ease-in-out infinite;
}

@keyframes pulse {
  0% {
    transform: scale(1);
  }
  50% {
    transform: scale(1.02);
  }
  100% {
    transform: scale(1);
  }
}

@media (max-width: 768px) {
  .loading-container {
    padding: 1.5rem;
    min-height: 250px;
  }
  
  .loading-message {
    font-size: 0.9rem;
  }
}
</style> 
