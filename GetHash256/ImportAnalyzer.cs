using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GetHash256
{
    public class ImportAnalyzer : Program.FileAnalyzer
    {
        public ImportAnalyzer(string path) : base(path) { }

        public override void Run()
        {
            Console.WriteLine("\n[IMPORT ANALİZİ]: DLL bağımlılıkları ve sistem yetkileri sorgulanıyor...");

            string script = $"Get-Item '{_filePath}' | select-Object -ExpandProperty VersionInfo | Out-String ";

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NProfile -ExecutionPolicy Bypass -Command \" {script}\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(startInfo))
            {
                string output = process.StandardOutput.ReadToEnd();

                var suspectDlls = new Dictionary<string, string>
                {
                    { "kernel32", "Dosya oluşturma, bellek yönetimi ve işlem başlatma." },
                    { "user32", "Pano (Clipboard) izleme, klavye loglama veya pencere yönetimi." },
                    { "advapi32", "Kayıt Defteri (Registry) düzenleme ve servis oluşturma." },
                    { "ws2_32", "Ağ bağlantısı kurma ve veri gönderme/alma." },
                    { "wininet", "HTTP/FTP protokolleri üzerinden internete erişim." }
                };
                Console.WriteLine("--- Kritik Kütüphane Tespiti ---");

                var foundDlls = suspectDlls.Where(d => output.ToLower().Contains(d.Key.ToLower()));

                if (foundDlls.Any())
                {
                    foreach (var dll in foundDlls)
                    {
                        string msg =$"[UYARI]: {dll.Key}.dll aktif! Olası yetenek: {dll.Value}";
                        Console.WriteLine(msg);
                        Log(msg);
                    }
                }
                else
                {
                    Console.WriteLine("[BİLGİ]: Standart dışı, yüksek riskli bir kütüphane izine rastlanmadı.");
                }
            }
        }

    }
}
