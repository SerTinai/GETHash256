using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetHash256
{
    public class AnalysisResult
    {
        public string FİLEPATH { get; set; }
        public string Hash {  get; set; }
        public List<string> StringsFound { get; set; } = new List<string>();
        public List<string> SuspiciousFindings { get; set; } = new List<string>();
        public List<string> CriticalDlls { get; set; } = new List<string>();
        public DateTime AnalysisDatetime { get; set; } = DateTime.Now;
    }
}
