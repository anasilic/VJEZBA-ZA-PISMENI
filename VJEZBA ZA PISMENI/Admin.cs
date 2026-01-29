using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VJEZBA_ZA_PISMENI
{
    public static class Admin
    {
        public static void SaveBook(string zapis)
        {
            StreamWriter sw = new StreamWriter("knjige.txt");
            sw.WriteLine(zapis);
            sw.Close();
        }

        public static List<string> SearchByTitleOrAuthor(string kriterij)
        {
            List<string> knjige = new List<string>();
            if (File.Exists("knjige.txt"))
            {
                StreamReader sr = new StreamReader("knjige.txt");
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] dijelovi = line.Split(' ');
                    if (dijelovi[0] == (kriterij) || dijelovi[1] == (kriterij))
                        knjige.Add(line);
                }
                sr.Close();
            }
            return knjige;
        }
    }
}
