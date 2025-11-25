/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Text_to_ASCII_Generator
{
    internal class ASCII
    {
        public Dictionary<char, string[]> szotar;
        public string text;
        public bontott = new Dictionary<char, string[]>;
        public ASCII(string text)
        {
            text = text.ToUpper();
            var nyers = new Dictionary<char, string>
            {
                ['A'] = @"  ___  
 / _ \ 
/ /_\ \
|  _  |
| | | |
\_| |_/
       
       ",
                ['B'] = @"______ 
| ___ \
| |_/ /
| ___ \
| |_/ /
\____/ 
       
       "
            };

            foreach (var i in nyers)
            {
                var alma = i.Value ?? string.Empty;
                var sorok = alma.Split(new[] {"\r\n", "\n"}, StringSplitOptions.None);
                bontott[i.Key] = sorok;
            }
        }
        public string Kiiras()
        {
            int hg = bontott['A'].Length;
            string eredmeny = "";
            for (int sor = 0; sor < hg; sor++)
            {
                foreach (char c in text)
                {
                    if (bontott.ContainsKey(c))
                    {
                        eredmeny += bontott[c][sor] + "   ";
                    }
                }
                eredmeny += "\n";
            }
            return eredmeny;
        }
    }
}*/
