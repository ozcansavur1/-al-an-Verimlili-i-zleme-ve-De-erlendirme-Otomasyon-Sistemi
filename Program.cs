using System;
using System.Windows.Forms;

namespace CalisanFormu  // Projenizin namespace adı ile uyumlu olmalı
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());  // Form1'i doğru çağırıyoruz
        }
    }
}
