using System;
using System.Windows.Forms;
using WindowsFormsApp2;


namespace ZooManagerWorking
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());

        }
    }
}
