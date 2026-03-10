using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static GetHash256.Program;

namespace GetHash256
{
    public class HashAnalyzer : FileAnalyzer
    {
        public HashAnalyzer(string path) : base(path) { }

        public override void Run()
        {
            using (SHA256 sha256 = SHA256.Create())
            using (FileStream stream = File.OpenRead(_filePath))
            {
                byte[] hashBytes = sha256.ComputeHash(stream);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes) sb.Append(b.ToString("x2"));
                Console.WriteLine($"SHA-256 Hash: {sb.ToString()}");
            }
        }
    }
}
