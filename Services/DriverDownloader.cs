using System;
using System.Net;

namespace PrinterInstallerHub.Services {
    public static class DriverDownloader {
        public static bool DownloadDriver(string baseRepoUrl, string driverZip, string localZipPath, Action<string, string> logAction) {
            try {
                string downloadUrl = baseRepoUrl + "drivers/" + driverZip;
                if (logAction != null) logAction(string.Format("Iniciando download do driver: {0}", downloadUrl), "INFO");
                
                using (WebClient client = new WebClient()) {
                    client.DownloadFile(downloadUrl, localZipPath);
                }
                if (logAction != null) logAction("Download concluído com sucesso.", "SUCCESS");
                return true;
            } catch (Exception ex) {
                if (logAction != null) logAction(string.Format("Falha ao baixar driver do repositório: {0}", ex.Message), "WARNING");
                return false;
            }
        }
    }
}
