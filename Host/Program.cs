using System;
using System.Windows.Forms;

namespace ExirModuleUnitGlobal
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string error;
            if (!ExirEnvironment.TryInitialize(out error))
            {
                ExirEnvironment.ShowFatalAndExit(error);
                return;
            }

            Application.Run(new frmHarness());
        }
    }
}
