<template>
  <div class="lang-switcher">
    <button
      v-for="lng in langs"
      :key="lng.code"
      :class="{ active: current === lng.code }"
      @click="changeLang(lng.code)"
      type="button"
    >
      {{ lng.label }}
    </button>
  </div>
</template>

<script setup>
import { useI18n } from 'vue-i18n'
import { ref, watch } from 'vue'

const langs = [
  { code: 'tr', label: 'TR' },
  { code: 'en', label: 'EN' }
]

const { locale } = useI18n()
const current = ref(locale.value)
watch(locale, val => current.value = val) 

function changeLang(code) {
  locale.value = code
  localStorage.setItem('locale', code)
  current.value = code
}
</script>

<style scoped>
.lang-switcher {
  display: flex;
  gap: 0.5rem;
  justify-content: flex-end;
  align-items: center;
}

.lang-switcher button {
  border: none;
  background: #e5edfd; 
  padding: 0.3rem 1.1rem;
  border-radius: 7px;
  font-weight: 600;
  cursor: pointer;
  color: #2563eb; 
  font-size: 1rem;
  transition: background 0.16s, color 0.16s;
  outline: none;
}

.lang-switcher button.active,
.lang-switcher button:hover {
  background: #2563eb; 
  color: #fff;
}
</style>
