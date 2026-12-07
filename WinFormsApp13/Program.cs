namespace WinFormsApp13
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Сборка MVP: модель + представление + презентер
            MultiplicationModel model = new MultiplicationModel();
            MainForm view = new MainForm();
            MultiplicationPresenter presenter = new MultiplicationPresenter(view, model);

            Application.Run(view);
        }
    }
}