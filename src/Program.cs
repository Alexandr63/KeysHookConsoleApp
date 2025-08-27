using System;
using System.Windows.Forms;

namespace KeysHookConsoleApp
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using InterceptKeys interceptKeys = new InterceptKeys();

            Application.Run();
        }
    }
}
