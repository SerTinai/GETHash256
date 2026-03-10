using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GetHash256.Program;

namespace GetHash256
{
    public class PowerShellAnalyzer : FileAnalyzer
    {
        public PowerShellAnalyzer(string path) : base(path) { }

        public override void Run()
        {
            Console.WriteLine("\n[POWERSHELL]: Starting advanced filtering...");

            /*string script = $"Get-Content Raw '{_filePath} |Out-String|'" +
                "Select-String -AllMatches 'http|https|168\\.|OpenClipboard|SetClipboard|RegCreateKey' | " +
                "ForEach-Object { $_.Matches.Value }";*/

            
            string script = $"Get-Content -Path '{_filePath}' -Raw | " +
                "Select-String -AllMatches 'http|https|168\\.|OpenClipboard|SetClipboard|RegCreateKey' | " +
                "ForEach-Object { $_.Matches.Value }";
            

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (Process process = Process.Start(startInfo))
            {
                using (StreamReader reader = process.StandardOutput)
                {
                    string result = reader.ReadToEnd();
                    if (string.IsNullOrWhiteSpace(result))
                        Console.WriteLine("[PS]: Şüpheli bir eşleşme bulunamadı.");
                    else
                        Console.WriteLine("[PS ŞÜPHELİ BULGU]:\n" + result);
                }
            }
        }

        
    }
}
