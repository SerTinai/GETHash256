using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GetHash256.Program;

namespace GetHash256
{
    public class StringsAnalyzer : FileAnalyzer
    {
        public StringsAnalyzer(string path) : base(path) { }

        public override void Run()
        {
            byte[] fileBytes = File.ReadAllBytes(_filePath);
            string currentString = "";
            string logPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "analiz_sonuclari.txt");

            File.WriteAllText(logPath, $"--- {_filePath} Analiz Raporu ---\n\n");

            foreach (byte b in fileBytes)
            {
                if (b >= 32 && b <= 126) { currentString += (char)b; }
                else
                {
                    if (currentString.Length >= 4)
                    {
                        File.AppendAllText(logPath, "[STRING]: " + currentString + Environment.NewLine);
                    }
                    currentString = "";
                }
            }
            Console.WriteLine($"Strings analizi bitti, rapor masaüstünde.");
        }
    }
}
