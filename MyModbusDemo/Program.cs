namespace MyModbusDemo
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // 先登录，登录通过才进主窗体；直接关掉登录窗体就退出
            Form_Login login = new Form_Login();
            if (login.ShowDialog() != DialogResult.OK) return;

            Application.Run(new MainForm());
        }
    }
}