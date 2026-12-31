namespace File_Utilities
{
    static class Program
    {
        [STAThread]
        static void main() 
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}