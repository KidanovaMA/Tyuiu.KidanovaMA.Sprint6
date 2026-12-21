using System;
using System.Windows.Forms;

namespace Tyuiu.KidanovaMA.Sprint6.Task1.V1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain());
        }
    }
}