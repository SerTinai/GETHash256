using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Globalization;

namespace GetHash256
{
    public class Program
    {
        public abstract class FileAnalyzer
        {
            protected string _filePath;

            // Her analizci bir dosya yoluyla başlar

            protected string _logPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "analiz_sonuclari.txt");

            public FileAnalyzer(string path) => _filePath = path;

            // Her analizcinin kendine has bir çalışma (Run) şekli olacak
            public abstract void Run();

            protected void Log(string message)
            {
                File.AppendAllText(_logPath, message + Environment.NewLine);
            }
        }

        static void SaveReport(AnalysisResult report)
        {
            string jsonPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "rapor.json");
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(report, options);

            File.WriteAllText(jsonPath, jsonString);
            Console.WriteLine("\n[BAŞARI]: JSON raporu masaüstüne kaydedildi!");

        }

        public class AnalysisResult
        {
            public string FILEPATH { get; set; }
            public string Hash { get; set; }
            public List<string> Findings { get; set; } = new List<string>();
            public DateTime AnalysisDatetime { get; set; } = DateTime.Now;
        }


        static void Main(string[] args)
        {
            string fpah = @"C:\Users\PC\Desktop\notepad.exe";
            AnalysisResult rapor = new AnalysisResult { FILEPATH = fpah };
            string masaustuYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "rapor.json");
            var secenekler = new JsonSerializerOptions { WriteIndented = true }; 
            string jsonVerisi = JsonSerializer.Serialize(rapor, secenekler);
            File.WriteAllText(masaustuYolu, jsonVerisi);
            Console.WriteLine($"\n[BAŞARI]: JSON raporu şuraya kaydedildi: {masaustuYolu}");


            // Analizcileri bir listeye koyuyoruz
            List<FileAnalyzer> analyzer = new List<FileAnalyzer>
    {
                new HashAnalyzer(fpah),
                new StringsAnalyzer(fpah),
                new PowerShellAnalyzer(fpah),
                new ImportAnalyzer(fpah)
    };

            // Hepsini sırayla çalıştır
            foreach (var analyze in analyzer)
            {
                analyze.Run();
            }

            Console.WriteLine("İşlem tamam.");
            Console.ReadKey();
        }
    }
}