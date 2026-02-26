using System;
using System.Windows.Forms;

namespace ChatHealthcareWinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var initialQuestion = args != null && args.Length > 0 ? string.Join(" ", args) : string.Empty;
            Application.Run(new MainForm(initialQuestion));
        }
    }
}
