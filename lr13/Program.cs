using System;
using System.Windows.Forms;

namespace FormulaCalculatorApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Глобальная обработка исключений
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                ShowError("Фатальная ошибка при запуске приложения", ex);
            }
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            ShowError("Необработанное исключение в потоке UI", e.Exception);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            ShowError("Необработанное исключение в домене приложения", e.ExceptionObject as Exception);
        }

        private static void ShowError(string title, Exception ex)
        {
            string message = $"{title}:\n\n{ex?.Message}\n\n{ex?.StackTrace}";
            MessageBox.Show(message, "Критическая ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}