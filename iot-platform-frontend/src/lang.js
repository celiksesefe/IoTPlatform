import { createI18n } from 'vue-i18n'

const messages = {
  tr: {
    // Genel
    welcome: "IoT Platform'a Hoşgeldiniz",
    login: "Giriş Yap",
    logout: "Çıkış",
    register: "Kayıt Ol",
    dashboard: "Gösterge Paneli",
    historical: "Geçmiş Veriler",
    user: "Kullanıcı",
    son_guncelleme: "Son güncelleme",
    sensor_dashboard: "Sensör Gösterge Paneli",

    // Login
    login_title: "IoT Platform'a Hoşgeldiniz",
    login_subtitle: "Hesabınızla giriş yapın",
    username: "Kullanıcı Adı",
    username_placeholder: "Kullanıcı adınızı girin",
    password: "Şifre",
    password_placeholder: "Şifrenizi girin",
    login_button: "Giriş Yap",
    no_account: "Henüz hesabınız yok mu?",
    register_button: "Kayıt Ol",
    username_required: "Kullanıcı adı gerekli",
    password_required: "Şifre gerekli",
    unexpected_error: "Beklenmeyen bir hata oluştu",

    // Register
    register_title: "Yeni Hesap Oluştur",
    register_subtitle: "IoT Platform'a katılın",
    email: "E-posta",
    email_placeholder: "E-posta adresinizi girin",
    confirm_password: "Şifre Tekrar",
    confirm_password_placeholder: "Şifrenizi tekrar girin",
    register_success: "Kayıt başarılı! Giriş ekranına yönlendiriliyorsunuz.",
    already_have_account: "Zaten hesabınız var mı?",
    password_weak: "Zayıf",
    password_medium: "Orta",
    password_strong: "Güçlü",
    password_prompt: "Şifre giriniz",

    // Validations - Register
    username_min: "Kullanıcı adı en az 3 karakter olmalı",
    email_required: "E-posta gerekli",
    email_invalid: "Geçerli bir e-posta adresi girin",
    password_min: "Şifre en az 6 karakter olmalı",
    confirm_password_required: "Şifre tekrarı gerekli",
    passwords_not_match: "Şifreler eşleşmiyor",

    // DASHBOARD & HISTORICAL (ORTAK/ÖZEL)
    sensor_history: "Sensör Geçmişi",
    sensor_type: "Sensör Tipi",
    all_types: "Tüm Tipler",
    quick_time_range: "Hızlı Zaman Aralığı",
    select_range: "Aralık Seçin",
    start_datetime: "Başlangıç Tarih/Saat",
    end_datetime: "Bitiş Tarih/Saat",
    select_start_datetime: "Başlangıç tarihi ve saati seç",
    select_end_datetime: "Bitiş tarihi ve saati seç",
    apply_filter: "Filtreyi Uygula",
    reset_filter: "Filtreyi Sıfırla",
    export_csv: "CSV Olarak Aktar",
    export_excel: "Excel Olarak Aktar",
    auto_refresh: "Oto Yenile",
    loading_data: "Veriler yükleniyor...",
    authentication_failed: "Kimlik doğrulama başarısız. Lütfen tekrar giriş yapın.",
    login_again: "Tekrar Giriş Yap",
    no_data_available: "Seçilen aralık ve filtreye ait veri yok.",
    total_records: "Toplam Kayıt",
    last_updated: "Son Güncelleme",

    // Tablo başlıkları
    timestamp: "Tarih/Saat",
    temperature: "Sıcaklık",
    humidity: "Nem",
    co2: "CO₂",
    battery: "Batarya",

    // Diğer
    sensor_dashboard: "Sensör Gösterge Paneli",
    temperature_humidity: "Sıcaklık & Nem",
    co2_sensor: "CO₂",
    temp_humidity_battery: "Sıcaklık/Nem Batarya Seviyesi",
    co2_battery: "CO₂ Batarya Seviyesi",
    loading_sensor_data: "Sensör verisi yükleniyor...",
    reset_zoom: "Yakınlaştırmayı Sıfırla",

    last_1_minute: "Son 1 Dakika",
    last_5_minutes: "Son 5 Dakika",
    last_10_minutes: "Son 10 Dakika",
    last_15_minutes: "Son 15 Dakika",
    last_30_minutes: "Son 30 Dakika",
    last_1_hour: "Son 1 Saat",
    last_6_hours: "Son 6 Saat",
    last_12_hours: "Son 12 Saat",
    last_1_day: "Son 1 Gün",
    last_7_days: "Son 7 Gün",
    custom_range: "Özel Aralık",

    temperature_history:"Sıcaklık Seviyesi",
    humidity_history:"Nem Seviyesi",
    co2_history:"Karbondioksit Seviyesi",

    hide_summary:"Özet Verileri Sakla",
    show_summary:"Özet Verileri Göster",

    chart_time_label:"Zaman",
  },
  en: {
    // General
    welcome: "Welcome to IoT Platform",
    login: "Login",
    logout: "Logout",
    register: "Register",
    dashboard: "Dashboard",
    historical: "Historical Data",
    user: "User",
    son_guncelleme: "Last update",
    sensor_dashboard: "Sensor Dashboard",

    // Login
    login_title: "Welcome to IoT Platform",
    login_subtitle: "Log in with your account",
    username: "Username",
    username_placeholder: "Enter your username",
    password: "Password",
    password_placeholder: "Enter your password",
    login_button: "Login",
    no_account: "Don't have an account?",
    register_button: "Register",
    username_required: "Username is required",
    password_required: "Password is required",
    unexpected_error: "An unexpected error occurred",

    // Register
    register_title: "Create New Account",
    register_subtitle: "Join the IoT Platform",
    email: "Email",
    email_placeholder: "Enter your email address",
    confirm_password: "Confirm Password",
    confirm_password_placeholder: "Re-enter your password",
    register_success: "Registration successful! Redirecting to login...",
    already_have_account: "Already have an account?",
    password_weak: "Weak",
    password_medium: "Medium",
    password_strong: "Strong",
    password_prompt: "Enter a password",

    // Validations - Register
    username_min: "Username must be at least 3 characters",
    email_required: "Email is required",
    email_invalid: "Please enter a valid email address",
    password_min: "Password must be at least 6 characters",
    confirm_password_required: "Confirmation password is required",
    passwords_not_match: "Passwords do not match",

    // DASHBOARD & HISTORICAL (COMMON)
    sensor_history: "Sensor History",
    sensor_type: "Sensor Type",
    all_types: "All Types",
    quick_time_range: "Quick Time Range",
    select_range: "Select Range",
    start_datetime: "Start DateTime",
    end_datetime: "End DateTime",
    select_start_datetime: "Select start date and time",
    select_end_datetime: "Select end date and time",
    apply_filter: "Apply Filter",
    reset_filter: "Reset Filter",
    export_csv: "Export as CSV",
    export_excel: "Export as Excel",
    auto_refresh: "Auto Refresh",
    loading_data: "Loading historical data...",
    authentication_failed: "Authentication failed. Please login again.",
    login_again: "Login Again",
    no_data_available: "No data available for the selected time range and filter criteria.",
    total_records: "Total Records",
    last_updated: "Last Updated",

    // Table headers
    timestamp: "Timestamp",
    temperature: "Temperature",
    humidity: "Humidity",
    co2: "CO₂",
    battery: "Battery",

    // Other
    sensor_dashboard: "Sensor Dashboard",
    temperature_humidity: "Temperature & Humidity",
    co2_sensor: "CO₂",
    temp_humidity_battery: "Temperature/Humidity Battery Level",
    co2_battery: "CO₂ Battery Level",
    loading_sensor_data: "Loading sensor data...",
    reset_zoom: "Reset Zoom",
    // Quick Ranges / Filter Options
    last_1_minute: "Last 1 Minute",
    last_5_minutes: "Last 5 Minutes",
    last_10_minutes: "Last 10 Minutes",
    last_15_minutes: "Last 15 Minutes",
    last_30_minutes: "Last 30 Minutes",
    last_1_hour: "Last 1 Hour",
    last_6_hours: "Last 6 Hours",
    last_12_hours: "Last 12 Hours",
    last_1_day: "Last 1 Day",
    last_7_days: "Last 7 Days",
    custom_range: "Custom Range",

    temperature_history:"Temperature Level",
    humidity_history:"Humidity Level",
    co2_history:"Co2 Level",

    hide_summary:"Hide Summary",
    show_summary:"Show Summary",
    chart_time_label:"Time",
  }
}

const lang = createI18n({
  legacy: false,
  locale: localStorage.getItem('locale') || 'tr',
  fallbackLocale: 'en',
  messages,
})

export default lang
