using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShop_Management_Syatem
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Cashier());
            Application.Run(new MainForm());
            //Application.Run(new ProductModule());
            //Application.Run(new ProductModule());
            //Application.Run(new Category());
            //Application.Run(new Brand());
            //Application.Run(new UserAccount());
            //Application.Run(new StockIn());
           //Application.Run(new ProductStockIn());
        }
    }
}
