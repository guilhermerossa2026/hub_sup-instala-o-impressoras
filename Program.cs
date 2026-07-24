using System;
using System.Windows;
using PrinterInstallerHub.Views;

namespace PrinterInstallerHub {
    public class App : Application {
        [STAThread]
        public static void Main() {
            App app = new App();
            app.Run(new MainWindow());
        }
    }
}
