using SDT_PM04.UI;

namespace SDT_PM04
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new ContractorPayrollForm());
        }
    }
}