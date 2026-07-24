using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using PrinterInstallerHub.Models;

namespace PrinterInstallerHub.Services {
    public static class DriverRepositoryService {
        
        public static string GetDriversDirectory() {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string driversDir = Path.Combine(baseDir, "Drivers");
            if (!Directory.Exists(driversDir)) {
                Directory.CreateDirectory(driversDir);
            }
            return driversDir;
        }

        public static string GetLocalManifestPath() {
            return Path.Combine(GetDriversDirectory(), "drivers.json");
        }

        public static List<BrandItem> LoadLocalManifest() {
            string manifestPath = GetLocalManifestPath();
            if (File.Exists(manifestPath)) {
                try {
                    string jsonStr = File.ReadAllText(manifestPath, Encoding.UTF8);
                    List<BrandItem> parsed = Views.MainWindow.ParseDriversJson(jsonStr);
                    if (parsed != null && parsed.Count > 0) {
                        return parsed;
                    }
                } catch { }
            }
            return GetBackupLocalBrands();
        }

        public static string FindLocalDriverInf(string brand, string modelName, string infName) {
            string driversDir = GetDriversDirectory();
            
            // Tentar 1: Drivers/Marca/Modelo/InfName
            string p1 = Path.Combine(driversDir, brand, modelName.Replace(" ", "_"), infName);
            if (File.Exists(p1)) return p1;

            // Tentar 2: Drivers/Marca/InfName
            string p2 = Path.Combine(driversDir, brand, infName);
            if (File.Exists(p2)) return p2;

            // Tentar 3: Busca recursiva dentro de Drivers/Marca
            string brandDir = Path.Combine(driversDir, brand);
            if (Directory.Exists(brandDir)) {
                string[] files = Directory.GetFiles(brandDir, infName, SearchOption.AllDirectories);
                if (files.Length > 0) return files[0];
            }

            // Tentar 4: Busca geral em Drivers/
            if (Directory.Exists(driversDir)) {
                string[] files = Directory.GetFiles(driversDir, infName, SearchOption.AllDirectories);
                if (files.Length > 0) return files[0];
            }

            return null;
        }

        public static List<BrandItem> GetBackupLocalBrands() {
            List<BrandItem> driverBrands = new List<BrandItem>();

            // Bematech
            BrandItem bema = new BrandItem { Brand = "Bematech", Logo = "🖨", Models = new List<ModelItem>() };
            bema.Models.Add(new ModelItem { Name = "MP-4200 TH", Version = "4.2.1", Compatibility = "Windows 10/11 x64", DriverZip = "bematech_4200th.zip", InfName = "bema4200.inf", DriverName = "Bematech MP-4200 TH", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "1B6D", EscPosDrawer = "1B700019FA" });
            bema.Models.Add(new ModelItem { Name = "MP-4200 ADV", Version = "4.3.0", Compatibility = "Windows 10/11 x64", DriverZip = "bematech_4200adv.zip", InfName = "bema4200adv.inf", DriverName = "Bematech MP-4200 ADV", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "1B6D", EscPosDrawer = "1B700019FA" });
            bema.Models.Add(new ModelItem { Name = "MP-4200 HS", Version = "4.4.0", Compatibility = "Windows 10/11 x64", DriverZip = "bematech_4200hs.zip", InfName = "bema4200hs.inf", DriverName = "Bematech MP-4200 HS", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "1B6D", EscPosDrawer = "1B700019FA" });

            // Epson
            BrandItem epson = new BrandItem { Brand = "Epson", Logo = "🖨", Models = new List<ModelItem>() };
            epson.Models.Add(new ModelItem { Name = "TM-T20", Version = "5.0.0", Compatibility = "Windows 10/11 x64", DriverZip = "epson_t20.zip", InfName = "epson_t20.inf", DriverName = "EPSON TM-T20 Receipt", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "1D564200", EscPosDrawer = "1B700019FA" });
            epson.Models.Add(new ModelItem { Name = "TM-T20X", Version = "5.2.0", Compatibility = "Windows 10/11 x64", DriverZip = "epson_t20x.zip", InfName = "epson_t20x.inf", DriverName = "EPSON TM-T20X Receipt", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "1D564200", EscPosDrawer = "1B700019FA" });
            epson.Models.Add(new ModelItem { Name = "TM-T20III", Version = "5.1.0", Compatibility = "Windows 10/11 x64", DriverZip = "epson_t20iii.zip", InfName = "epson_t20iii.inf", DriverName = "EPSON TM-T20III Receipt", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "1D564200", EscPosDrawer = "1B700019FA" });

            // Elgin
            BrandItem elgin = new BrandItem { Brand = "Elgin", Logo = "🖨", Models = new List<ModelItem>() };
            elgin.Models.Add(new ModelItem { Name = "i8", Version = "3.1.2", Compatibility = "Windows 10/11 x64", DriverZip = "elgin_i8.zip", InfName = "elgin_i8.inf", DriverName = "ELGIN i8", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "1D564200", EscPosDrawer = "1B700019FA" });
            elgin.Models.Add(new ModelItem { Name = "i9", Version = "3.2.5", Compatibility = "Windows 10/11 x64", DriverZip = "elgin_i9.zip", InfName = "elgin_i9.inf", DriverName = "ELGIN i9(USB)", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "1D564200", EscPosDrawer = "1B700019FA" });
            elgin.Models.Add(new ModelItem { Name = "L42 PRO", Version = "1.4.1", Compatibility = "Windows 10/11 x64", DriverZip = "elgin_l42pro.zip", InfName = "elgin_l42.inf", DriverName = "Elgin L42 PRO", DefaultPort = "USB", PaperWidth = "80mm", EscPosCut = "", EscPosDrawer = "" });

            driverBrands.Add(bema);
            driverBrands.Add(epson);
            driverBrands.Add(elgin);

            return driverBrands;
        }
    }
}
