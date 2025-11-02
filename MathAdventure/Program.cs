using MatematikMacerasi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

// DİKKAT: Buradaki "MatematikMacerası" kelimesi, senin proje adınla aynı olmalı!
// Eğer proje adın farklıysa, burayı ona göre düzelt.
namespace MatematikMacerasi
{
    static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainMenuForm());
        }
    }
}