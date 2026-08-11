using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoWalker
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (Globals.showWelcome)
            {
                FormWelcome frm = new FormWelcome();
                frm.ShowDialog();
            }

            if (!Globals.closeAfterWelcome)
            {
                Application.Run(new FormMain());
            }
        }
    }
}
