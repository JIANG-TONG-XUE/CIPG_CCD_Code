using EvtApp.Controller.Register;
using EvtApp.Ui.Load;
using System;
using System.Windows.Forms;

namespace EvtApp
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new LoadSation());
            Application.Run(new LoadSation());
        }
    }
}
