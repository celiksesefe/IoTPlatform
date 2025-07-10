// main.js
import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import lang from './lang'
import 'chartjs-adapter-date-fns'

// Chart.js ve Zoom eklentisi
import ChartJS from 'chart.js/auto'
import zoomPlugin from 'chartjs-plugin-zoom'
ChartJS.register(zoomPlugin) // Zoom/pan desteği için

// PrimeVue ve PrimeIcons css
import 'primevue/resources/themes/saga-blue/theme.css'
import 'primevue/resources/primevue.min.css'
import 'primeicons/primeicons.css'

// PrimeVue eklenir
import PrimeVue from 'primevue/config'

// PrimeVue components
import Card from 'primevue/card'
import Button from 'primevue/button'
import Chart from 'primevue/chart'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Calendar from 'primevue/calendar'
import Dropdown from 'primevue/dropdown'
import TabView from 'primevue/tabview'
import TabPanel from 'primevue/tabpanel'
import ProgressSpinner from 'primevue/progressspinner'
import InputText from 'primevue/inputtext'
import Password from 'primevue/password'
import Toast from 'primevue/toast'
import ToastService from 'primevue/toastservice'

const app = createApp(App)

app.use(PrimeVue)
app.use(router)
app.use(ToastService)
app.use(lang)

app.component('Card', Card)
app.component('Button', Button)
app.component('Chart', Chart)
app.component('DataTable', DataTable)
app.component('Column', Column)
app.component('Calendar', Calendar)
app.component('Dropdown', Dropdown)
app.component('TabView', TabView)
app.component('TabPanel', TabPanel)
app.component('ProgressSpinner', ProgressSpinner)
app.component('InputText', InputText)
app.component('Password', Password)
app.component('Toast', Toast)

app.mount('#app')
