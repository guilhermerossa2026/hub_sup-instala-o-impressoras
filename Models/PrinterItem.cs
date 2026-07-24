using System;

namespace PrinterInstallerHub.Models {
    public class PrinterItem {
        public string Name { get; set; }
        public string Port { get; set; }
        public string Driver { get; set; }
        public bool Shared { get; set; }
        public string ShareName { get; set; }
        public bool IsDefault { get; set; }

        public string SharedStatus {
            get { return Shared ? "Sim (" + ShareName + ")" : "Não"; }
        }
        
        public string DefaultStatus {
            get { return IsDefault ? "⭐ Sim" : "Não"; }
        }
    }
}
