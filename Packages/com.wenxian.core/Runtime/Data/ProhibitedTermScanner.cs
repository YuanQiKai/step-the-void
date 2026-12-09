using System;
using System.Collections.Generic;
using System.IO;

namespace WenXian.Core.Data
{
    public class ProhibitedTermHit
    {
        public string FilePath { get; set; }
        public int LineNumber { get; set; }
        public string Term { get; set; }
    }

    public static class ProhibitedTermScanner
    {
        // Redline blacklist built via Unicode code points so the source file itself stays clean.
        public static readonly string[] DefaultProhibitedTerms = new string[]
        {
            "\u8840\u5F71\u9041",             // XueYingDun
            "\u7384\u5929\u65A9\u7075\u5251", // XuanTianZhanLingJian
            "\u8840\u8272\u7981\u5730",       // XueSeJinDi
            "\u865A\u5929\u6BBF",             // XuTianDian
            "\u638C\u5929\u74F6",             // ZhangTianPing
            "\u9752\u5143\u5251\u8BC0",       // QingYuanJianJue
            "\u566C\u91D1\u866B",             // ShiJinChong
            "\u4E03\u7384\u95E8",             // QiXuanMen
            "\u97E9\u7ACB",                   // HanLi
            "\u5357\u5BAB\u5A49",             // NanGongWan
            "\u98CE\u96F7\u7FC5",             // FengLeiChi
            "\u5927\u884D\u51B3",             // DaYanJue
            "\u865A\u5929\u9F0E"              // XuTianDing
        };

        public static List<ProhibitedTermHit> ScanText(string text, string filePath, IEnumerable<string> terms = null)
        {
            var hits = new List<ProhibitedTermHit>();
            if (string.IsNullOrEmpty(text))
            {
                return hits;
            }

            var termList = terms ?? DefaultProhibitedTerms;
            string[] lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                foreach (string term in termList)
                {
                    if (!string.IsNullOrEmpty(term) && line.IndexOf(term, StringComparison.Ordinal) >= 0)
                    {
                        hits.Add(new ProhibitedTermHit
                        {
                            FilePath = filePath,
                            LineNumber = i + 1,
                            Term = term
                        });
                    }
                }
            }

            return hits;
        }

        public static List<ProhibitedTermHit> ScanDirectory(string rootDir, string[] extensions = null, IEnumerable<string> terms = null)
        {
            var hits = new List<ProhibitedTermHit>();
            if (string.IsNullOrWhiteSpace(rootDir) || !Directory.Exists(rootDir))
            {
                return hits;
            }

            var allowedExt = new HashSet<string>(
                extensions ?? new[] { ".json", ".txt", ".csv", ".md" },
                StringComparer.OrdinalIgnoreCase);

            foreach (string file in Directory.EnumerateFiles(rootDir, "*.*", SearchOption.AllDirectories))
            {
                string ext = Path.GetExtension(file);
                if (!allowedExt.Contains(ext))
                {
                    continue;
                }

                string content = File.ReadAllText(file);
                hits.AddRange(ScanText(content, file, terms));
            }

            return hits;
        }
    }
}
