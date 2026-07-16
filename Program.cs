
using System;
using System.Windows.Forms;

namespace ProjektNr2_Vynnichyk_75545
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new koktpit()); 
        }
    }
}
