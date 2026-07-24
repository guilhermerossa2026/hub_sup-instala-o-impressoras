using System.Windows.Controls;

namespace PrinterInstallerHub.Models {
    public class NavButtonWrapper {
        public string TabId { get; set; }
        public Grid GridContainer { get; set; }
        public Border Indicator { get; set; }
        public Button Button { get; set; }
    }
}
