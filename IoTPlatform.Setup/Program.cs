using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.Write("Node.js kurulumu yapılsın mı? (Frontend için) (E/H): ");
        string nodeInput = Console.ReadLine()?.Trim().ToUpper();
        if (nodeInput == "E")
            InstallNodeJs();
        else
            Console.WriteLine("Node.js kurulumu atlandı.\n");

        Console.Write("Mosquitto kurulumu yapılsın mı? (E/H): ");
        string mosqInput = Console.ReadLine()?.Trim().ToUpper();
        if (mosqInput == "E")
            InstallMosquitto();
        else
            Console.WriteLine("Mosquitto kurulumu atlandı.\n");

        Console.Write("InfluxDB kurulumu yapılsın mı? (E/H): ");
        string influxInput = Console.ReadLine()?.Trim().ToUpper();
        if (influxInput == "E")
            InstallInfluxDb();
        else
            Console.WriteLine("InfluxDB kurulumu atlandı.\n");

        StartInfluxd();

        Console.WriteLine("\nTüm işlemler tamamlandı. Devam etmek için bir tuşa basın...");
        Console.ReadLine();
    }

    static void InstallNodeJs()
    {
        string installerPath = Path.Combine(Directory.GetCurrentDirectory(), "node-v22.17.0-x64.msi");

        if (!File.Exists(installerPath))
        {
            Console.WriteLine("HATA: Node.js kurulum dosyası bulunamadı: " + installerPath);
            return;
        }

        Console.WriteLine("Node.js otomatik kuruluyor (sessiz mod)...");

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "msiexec",
                Arguments = $"/i \"{installerPath}\" /quiet /norestart",
                UseShellExecute = true,
                Verb = "runas"
            };

            var process = Process.Start(psi);
            if (process != null)
            {
                process.WaitForExit();
                Console.WriteLine("Node.js kurulumu tamamlandı.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Node.js kurulumu başlatılamadı: " + ex.Message);
        }
    }

    static void InstallMosquitto()
    {
        string installerPath = Path.Combine(Directory.GetCurrentDirectory(), "mosquitto-2.0.21a-install-windows-x64.exe");

        if (!File.Exists(installerPath))
        {
            Console.WriteLine("HATA: Kurulum dosyası bulunamadı: " + installerPath);
            return;
        }

        Console.WriteLine("Mosquitto otomatik kuruluyor (sessiz mod)...");

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = installerPath,
                Arguments = "/S",
                UseShellExecute = true,
                Verb = "runas"
            };

            var process = Process.Start(psi);
            if (process != null)
            {
                process.WaitForExit(); // Kurulum bitene kadar bekle

                string installedConfPath = @"C:\Program Files\mosquitto\mosquitto.conf";

                if (File.Exists(installedConfPath))
                {
                    Console.WriteLine("mosquitto.conf bulundu. Şimdi düzenleniyor...");
                    UpdateMosquittoConf(installedConfPath);
                }
                else
                {
                    Console.WriteLine("Kurulum tamamlandı fakat mosquitto.conf bulunamadı!");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Kurulum başlatılamadı: " + ex.Message);
        }
    }

    static void UpdateMosquittoConf(string confPath)
    {
        try
        {
            var lines = File.ReadAllLines(confPath);

            if (lines.Length >= 234)
            {
                if (lines[233].Trim().StartsWith("#listener") || lines[233].Trim().StartsWith("listener"))
                {
                    lines[233] = "listener 2381 0.0.0.0";
                    Console.WriteLine("234. satır listener olarak güncellendi: listener 2381 0.0.0.0");
                }
            }

            if (lines.Length >= 533)
            {
                if (lines[532].Trim().StartsWith("#allow_anonymous") || lines[532].Trim().StartsWith("allow_anonymous"))
                {
                    lines[532] = "allow_anonymous true";
                    Console.WriteLine("533. satır allow_anonymous olarak güncellendi.");
                }
            }

            File.WriteAllLines(confPath, lines);
            Console.WriteLine("mosquitto.conf dosyası başarıyla düzenlendi.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("mosquitto.conf düzenlenirken hata oluştu: " + ex.Message);
        }
    }

    static void InstallInfluxDb()
    {
        string localZip = Path.Combine(Directory.GetCurrentDirectory(), "influxdb2-client-2.7.5-windows-amd64.zip");
        string extractPath = @"C:\Program Files\InfluxData\influxdb";

        if (!File.Exists(localZip))
        {
            Console.WriteLine("HATA: InfluxDB zip dosyası bulunamadı!");
            return;
        }

        Console.WriteLine("InfluxDB kurulumu başlatılıyor...");

        try
        {
            if (!Directory.Exists(extractPath))
                Directory.CreateDirectory(extractPath);

            ZipFile.ExtractToDirectory(localZip, extractPath, true);
            Console.WriteLine("InfluxDB başarıyla çıkarıldı: " + extractPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("InfluxDB çıkarma hatası: " + ex.Message);
        }
    }

    static void StartInfluxd()
    {
        string exePath = @"C:\Program Files\InfluxData\influxdb\influxd.exe";

        if (!File.Exists(exePath))
        {
            Console.WriteLine("influxd.exe bulunamadı: " + exePath);
            return;
        }

        Console.WriteLine("\ninfluxd başlatılıyor...");

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = exePath,
                WorkingDirectory = Path.GetDirectoryName(exePath),
                UseShellExecute = true
            });
            Console.WriteLine("influxd.exe çalıştırıldı.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("influxd başlatılamadı: " + ex.Message);
        }
    }
}