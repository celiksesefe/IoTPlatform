*MOSQUİTTO KURULUM AŞAMASI**

Bu proje, Mosquitto MQTT broker'ını otomatik olarak kurmakta ve temel konfigürasyonu gerçekleştirmektedir. 
Kurulum işlemleri, Setup projesi çalıştırıldığında arkaplanda başlatılır.

Eğer mosquittonun MQTT Explorer uygulaması üzerinden çalışmak isterseniz:
Çalışacak portun erişimine Windows Güvenlik Duvarı üzerinden izin vermeniz gerekir,
konsol üzerinde ipconfig yazarak kullandığınız ip adresinizi host kısmına yazmanız gerekir.

Eğer 2381 değil de başka bir portla çalışmak isterseniz:
mosquitto.conf üzerinde "listener 2381" kod blogundaki '2381''i istediğiniz portla değiştirmeniz gerekir.

Ayrıca IoTPlatform.WorkerService üzerindeki appsettings.json kısmındaki port kısmını da güncellemeniz gerekir.


*INFLUXDB KURULUM AŞAMASI**

Kurulum sonrası Influxdbnin varsayılan portu "localhost:8086"'ya erişip gerekli kurulumları yapmanız gerekmektedir.

Org ve Bucket'ınızı belirledikten sonra token oluşturmanız gerekmekte. Ardından da gerekli bilgileri,
Api ve Worker Service üzerindeki appsettings.json üzerinde güncellemeniz gerekmektedir.

Eğer "localhost:8086"'ya erişemiyorsanız kurulum sonrası server'a bir süre erişmemişsiniz demektir.
InfluxDb kullanılmadığı zaman kendini kapatıyor,
Influxdbnin kurulu olduğu dosya yoluna erişim konsol üzerinden "influxd" ile çalıştırmanız gerektedir.
Bu durumun yaşanmaması için NSSM gibi üçüncü bir parti yazılımla sürekli çalışan bir servis haline getirebilirsiniz.