using System.Collections.Generic;

namespace PrinterInstallerHub.Models {
    public class BrandItem {
        public string Brand { get; set; }
        public string Logo { get; set; }
        public List<ModelItem> Models { get; set; }
    }

    public class ModelItem {
        public string Name { get; set; }
        public string Version { get; set; }
        public string Compatibility { get; set; }
        public string DriverZip { get; set; }
        public string InfName { get; set; }
        public string DriverName { get; set; }
        public string DefaultPort { get; set; }
        public string PaperWidth { get; set; }
        public string EscPosCut { get; set; }
        public string EscPosDrawer { get; set; }
    }
}
