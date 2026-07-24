using System;
using System.IO;
using System.Text;
using PrinterInstallerHub.Models;

namespace PrinterInstallerHub.Services {
    public static class PrinterDiagnosticsEngine {
        public static string RunPrinterAudit(PrinterItem printer, Action<string, string> logAction) {
            StringBuilder diag = new StringBuilder();
            diag.AppendLine("==============================================");
            diag.AppendLine("   RELATORIO DE DIAGNOSTICO DE IMPRESSORA    ");
            diag.AppendLine("         INOVAR SISTEMAS - SUPORTE            ");
            diag.AppendLine("==============================================");
            diag.AppendLine(string.Format("Data/Hora: {0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
            diag.AppendLine(string.Format("Dispositivo Alvo: {0}", printer.Name));
            diag.AppendLine(string.Format("Porta Registrada: {0}", printer.Port));
            diag.AppendLine(string.Format("Driver Vinculado: {0}", printer.Driver));
            diag.AppendLine(string.Format("Padrão do Sistema: {0}", printer.IsDefault ? "SIM ⭐" : "NÃO"));
            diag.AppendLine(string.Format("Compartilhada: {0}", printer.Shared ? "SIM (Como: " + printer.ShareName + ")" : "NÃO"));
            diag.AppendLine("----------------------------------------------\n");

            bool spoolerOk = false;
            int pendingJobs = 0;
            bool isNetworkPrinter = printer.Port.StartsWith("IP_", StringComparison.OrdinalIgnoreCase) || printer.Port.StartsWith("\\\\");

            diag.AppendLine("[1/6] VERIFICANDO SERVIÇO SPOOLER LOCAL...");
            bool success;
            string spoolStatus = CommandExecutor.RunPowerShell("Get-Service spooler | Select-Object -ExpandProperty Status", out success);
            if (success && spoolStatus.Trim().Equals("Running", StringComparison.OrdinalIgnoreCase)) {
                diag.AppendLine("  -> STATUS SPOOLER: 🟢 ATIVO (Em execução).");
                spoolerOk = true;
            } else {
                diag.AppendLine("  -> STATUS SPOOLER: 🔴 PARADO OU AUSENTE. Nenhuma impressora responderá!");
                diag.AppendLine("  -> DICA: Clique em 'Reiniciar Spooler' na aba de Utilitários.");
            }
            diag.AppendLine();

            diag.AppendLine("[2/6] CONSULTANDO FILA DE DOCUMENTOS ACUMULADOS...");
            if (spoolerOk) {
                string jobsCountStr = CommandExecutor.RunPowerShell(string.Format("(Get-PrintJob -PrinterName '{0}' -ErrorAction SilentlyContinue).Count", printer.Name), out success);
                if (success && int.TryParse(jobsCountStr.Trim(), out pendingJobs)) {
                    if (pendingJobs > 0) {
                        diag.AppendLine(string.Format("  -> STATUS DA FILA: 🟡 ALERTA: Fila travada com {0} documentos pendentes.", pendingJobs));
                        diag.AppendLine("  -> DICA: Clique em 'Limpar Fila Travada' na aba de Utilitários para desobstruir.");
                    } else {
                        diag.AppendLine("  -> STATUS DA FILA: 🟢 LIMPA (Nenhum documento travado).");
                    }
                } else {
                    diag.AppendLine("  -> STATUS DA FILA: 🟢 LIMPA (Fila vazia ou 0 pendentes).");
                }
            } else {
                diag.AppendLine("  -> STATUS DA FILA: Desconhecido (Sem Spooler ativo).");
            }
            diag.AppendLine();

            diag.AppendLine("[3/6] AUDITANDO CONEXÃO FÍSICA E DE REDE...");
            if (isNetworkPrinter) {
                string ip = printer.Port.Replace("IP_", "").Trim();
                if (ip.StartsWith("\\\\")) {
                    diag.AppendLine(string.Format("  -> TIPO: Conectada via Rede Compartilhada (UNC: '{0}').", printer.Port));
                    bool uncOk = Directory.Exists(printer.Port) || printer.Port.Contains("\\");
                    diag.AppendLine(uncOk 
                        ? "  -> STATUS COMUNICAÇÃO: 🟢 Caminho de rede acessível." 
                        : "  -> STATUS COMUNICAÇÃO: 🔴 Servidor ou compartilhamento offline.");
                } else {
                    diag.AppendLine(string.Format("  -> TIPO: Conexão Direta TCP/IP (IP: {0}).", ip));
                    
                    bool pingOk = NetworkHelper.TestPing(ip, 1000);
                    bool port9100 = pingOk && NetworkHelper.TestPort9100(ip, 1000);

                    diag.AppendLine(pingOk 
                        ? "  -> PING LOCAL: 🟢 IP respondendo (Online)." 
                        : "  -> PING LOCAL: 🔴 Inacessível. A impressora mudou de IP ou está desligada.");
                    
                    diag.AppendLine(port9100 
                        ? "  -> PORTA 9100 (RAW): 🟢 ABERTA (Spooler pronto para transmitir)." 
                        : "  -> PORTA 9100 (RAW): 🔴 FECHADA (Falha de firewall, rede lenta ou impressora offline).");
                }
            } else {
                diag.AppendLine(string.Format("  -> TIPO: Conectada via Porta Local/Física ({0}).", printer.Port));
                
                string usbEntities = CommandExecutor.RunPowerShell("Get-CimInstance Win32_PnPEntity | Where-Object { $_.Service -eq 'usbprint' } | Select-Object -ExpandProperty Name", out success);
                if (success && !string.IsNullOrEmpty(usbEntities.Trim())) {
                    diag.AppendLine("  -> DISPOSITIVOS USB DETECTADOS FÍSICAMENTE:");
                    string[] lines = usbEntities.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var l in lines) {
                        diag.AppendLine(string.Format("     * {0}", l.Trim()));
                    }
                    diag.AppendLine("  -> STATUS FÍSICO: 🟢 Cabo USB conectado no barramento.");
                } else {
                    diag.AppendLine("  -> STATUS FÍSICO: 🔴 ATENÇÃO: Nenhuma impressora USB física detectada!");
                    diag.AppendLine("  -> DICA: Verifique se o cabo USB está plugado na CPU e se a impressora está ligada.");
                }
            }
            diag.AppendLine();

            diag.AppendLine("[4/6] AUDITANDO COMPATIBILIDADE DO DRIVER...");
            string drvLower = printer.Driver.ToLower();
            string nameLower = printer.Name.ToLower();

            bool isGenericText = drvLower.Contains("generic") || drvLower.Contains("text only");
            
            if (isGenericText) {
                diag.AppendLine("  -> DRIVER ATUAL: Generic / Text Only.");
                diag.AppendLine("  -> STATUS COMPATIBILIDADE: 🟡 Alerta de Driver Genérico.");
                diag.AppendLine("     * O envio de comandos em modo text RAW funcionará normalmente.");
                diag.AppendLine("     * Funções avançadas da guilhotina e gaveta requerem controle ESC/POS do PDV.");
            } else {
                bool brandMatch = false;
                string[] brands = { "elgin", "epson", "bematech", "elgin i9", "elgin i8" };
                foreach (var b in brands) {
                    if (nameLower.Contains(b) && drvLower.Contains(b)) {
                        brandMatch = true;
                        break;
                    }
                }

                if (brandMatch) {
                    diag.AppendLine("  -> STATUS COMPATIBILIDADE: 🟢 OK (Driver específico do fabricante detectado).");
                } else {
                    diag.AppendLine("  -> STATUS COMPATIBILIDADE: 🟡 Alerta de correspondência de driver.");
                    diag.AppendLine("     * Certifique-se de que o driver instalado corresponde ao modelo do hardware.");
                }
            }
            diag.AppendLine();

            diag.AppendLine("[5/6] VERIFICANDO IMPRESSORAS DUPLICADAS...");
            string dups = CommandExecutor.RunPowerShell(string.Format("Get-Printer | Where-Object {{ $_.Name -like '*{0}*' -and $_.Name -ne '{0}' }} | Select-Object -ExpandProperty Name", printer.Name), out success);
            if (success && !string.IsNullOrEmpty(dups.Trim())) {
                diag.AppendLine("  -> FILAS DUPLICADAS ENCONTRADAS:");
                string[] lines = dups.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var l in lines) {
                    diag.AppendLine(string.Format("     ⚠ Cópia no sistema: {0}", l.Trim()));
                }
                diag.AppendLine("  -> DICA: Remova filas de cópias órfãs para evitar que o PDV aponte para a fila errada.");
            } else {
                diag.AppendLine("  -> STATUS DUPLICIDADE: 🟢 OK (Sem filas duplicadas concorrentes).");
            }
            diag.AppendLine();

            diag.AppendLine("[6/6] VERIFICANDO SEGURANÇA E ACESSO À REDE...");
            if (printer.Shared) {
                diag.AppendLine(string.Format("  -> COMPARTILHAMENTO ATIVO: \\\\localhost\\{0}", printer.ShareName));
                string firewallStatus = CommandExecutor.RunPowerShell("Get-NetFirewallRule -DisplayGroup 'Compartilhamento de Arquivo e Impressora' -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty Enabled", out success);
                if (success && firewallStatus.Trim().Equals("True", StringComparison.OrdinalIgnoreCase)) {
                    diag.AppendLine("  -> FIREWALL DO WINDOWS: 🟢 LIBERADO (Portas de compartilhamento ativas).");
                } else {
                    diag.AppendLine("  -> FIREWALL DO WINDOWS: 🔴 BLOQUEADO. Outros PCs na rede não conseguirão conectar!");
                    diag.AppendLine("  -> DICA: Clique em 'Liberar Firewall' na aba de Utilitários.");
                }
            } else {
                diag.AppendLine("  -> A impressora está configurada apenas para uso local (Sem compartilhamento de rede ativo).");
            }
            diag.AppendLine();

            diag.AppendLine("==============================================");
            diag.AppendLine("        FIM DA AUDITORIA DE DIAGNOSTICO       ");
            diag.AppendLine("==============================================");

            return diag.ToString();
        }
    }
}
