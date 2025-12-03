using System;
using System.Windows.Forms;

namespace SmartNotepad
{
    internal static class Program
    {
        /// <summary>
        ///     Uygulamanın giriş noktası.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}

