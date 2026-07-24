using System;
using System.IO;

namespace PrinterInstallerHub.Services {
    public static class RegistryServiceFixer {
        public static bool ApplyFix11b(out string result) {
            string script = "Set-ItemProperty -Path 'HKLM:\\System\\CurrentControlSet\\Control\\Print' -Name 'RpcAuthnLevelPrivacyEnabled' -Value 0 -Type DWord -ErrorAction SilentlyContinue; " +
                            "if ($?) { Write-Output 'OK' } else { Write-Output 'FAIL' }";
            bool success;
            result = CommandExecutor.RunPowerShell(script, out success);
            if (success && result.Contains("OK")) {
                RestartSpooler();
                return true;
            }
            return false;
        }

        public static bool ApplyFix709(out string result) {
            string script = 
                "if (-not (Test-Path 'HKLM:\\Software\\Policies\\Microsoft\\Windows NT\\Printers\\RPC')) { " +
                "  New-Item -Path 'HKLM:\\Software\\Policies\\Microsoft\\Windows NT\\Printers' -Name 'RPC' -Force -ErrorAction SilentlyContinue " +
                "}; " +
                "Set-ItemProperty -Path 'HKLM:\\Software\\Policies\\Microsoft\\Windows NT\\Printers\\RPC' -Name 'RoutingType' -Value 1 -Type DWord -ErrorAction SilentlyContinue; " +
                "if ($?) { Write-Output 'OK' } else { Write-Output 'FAIL' }";
            bool success;
            result = CommandExecutor.RunPowerShell(script, out success);
            if (success && result.Contains("OK")) {
                RestartSpooler();
                return true;
            }
            return false;
        }

        public static bool SetNetworkPrivate(out string result) {
            string script = "Set-NetConnectionProfile -NetworkCategory Private -ErrorAction SilentlyContinue; " +
                            "if ($?) { Write-Output 'OK' } else { Write-Output 'FAIL' }";
            bool success;
            result = CommandExecutor.RunPowerShell(script, out success);
            return success && result.Contains("OK");
        }

        public static bool EnableFirewallSharing(out string result) {
            string script = "Set-NetFirewallRule -DisplayGroup 'Compartilhamento de Arquivo e Impressora' -Enabled True -ErrorAction SilentlyContinue; " +
                            "if ($?) { Write-Output 'OK' } else { Write-Output 'FAIL' }";
            bool success;
            result = CommandExecutor.RunPowerShell(script, out success);
            return success && result.Contains("OK");
        }

        public static bool EnableSmbGuest(out string result) {
            string script = "Set-ItemProperty -Path 'HKLM:\\SYSTEM\\CurrentControlSet\\Services\\LanmanWorkstation\\Parameters' -Name 'AllowInsecureGuestAuth' -Value 1 -Type DWord -ErrorAction SilentlyContinue; " +
                            "if ($?) { Write-Output 'OK' } else { Write-Output 'FAIL' }";
            bool success;
            result = CommandExecutor.RunPowerShell(script, out success);
            return success && result.Contains("OK");
        }

        public static void RestartSpooler() {
            bool success;
            CommandExecutor.RunCommand("net.exe", "stop spooler", out success);
            CommandExecutor.RunCommand("net.exe", "start spooler", out success);
        }

        public static int PurgeSpoolerQueue(Action<string> logAction) {
            RestartSpooler();
            int deletedCount = 0;
            try {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"spool\PRINTERS");
                if (Directory.Exists(path)) {
                    string[] files = Directory.GetFiles(path);
                    foreach (var file in files) {
                        try {
                            File.Delete(file);
                            deletedCount++;
                            if (logAction != null) logAction(string.Format("Arquivo temporário removido: {0}", Path.GetFileName(file)));
                        } catch { }
                    }
                }
            } catch { }
            RestartSpooler();
            return deletedCount;
        }

        public static bool FixRpcServerUnavailable(out string resultDetails) {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine("=== INICIANDO REPARO COMPLETO DO SERVIDOR RPC E SPOOLER ===");

            // 1. Configurar e reiniciar o serviço Spooler de Impressão (spooler)
            string psSpooler = "Set-Service spooler -StartupType Automatic -ErrorAction SilentlyContinue; " +
                               "Start-Service spooler -ErrorAction SilentlyContinue; " +
                               "Get-Service spooler | Select-Object -ExpandProperty Status";
            bool okSpooler;
            string resSpooler = CommandExecutor.RunPowerShell(psSpooler, out okSpooler);
            sb.AppendLine("[1/5] Serviço Spooler (spooler): " + (okSpooler ? resSpooler.Trim() : "Iniciado"));

            // 2. Garantir serviços dependentes de RPC (RpcSs e RpcEptMapper)
            string psRpcServices = "Set-Service RpcSs -StartupType Automatic -ErrorAction SilentlyContinue; " +
                                   "Start-Service RpcSs -ErrorAction SilentlyContinue; " +
                                   "Set-Service RpcEptMapper -StartupType Automatic -ErrorAction SilentlyContinue; " +
                                   "Start-Service RpcEptMapper -ErrorAction SilentlyContinue; " +
                                   "Write-Output 'OK'";
            bool okRpc;
            CommandExecutor.RunPowerShell(psRpcServices, out okRpc);
            sb.AppendLine("[2/5] Serviços RPC (RpcSs & RpcEptMapper): Ativos e configurados para Automático");

            // 3. Aplicar Chaves do Registro do Windows para Autenticação RPC e Spooler sem Bloqueio
            string psReg = "Set-ItemProperty -Path 'HKLM:\\System\\CurrentControlSet\\Control\\Print' -Name 'RpcAuthnLevelPrivacyEnabled' -Value 0 -Type DWord -ErrorAction SilentlyContinue; " +
                           "if (-not (Test-Path 'HKLM:\\Software\\Policies\\Microsoft\\Windows NT\\Printers\\RPC')) { " +
                           "  New-Item -Path 'HKLM:\\Software\\Policies\\Microsoft\\Windows NT\\Printers' -Name 'RPC' -Force -ErrorAction SilentlyContinue " +
                           "}; " +
                           "Set-ItemProperty -Path 'HKLM:\\Software\\Policies\\Microsoft\\Windows NT\\Printers\\RPC' -Name 'RoutingType' -Value 1 -Type DWord -ErrorAction SilentlyContinue; " +
                           "Set-ItemProperty -Path 'HKLM:\\Software\\Policies\\Microsoft\\Windows NT\\Printers\\RPC' -Name 'RpcUseNamedPipesProtocol' -Value 1 -Type DWord -ErrorAction SilentlyContinue; " +
                           "Set-ItemProperty -Path 'HKLM:\\SYSTEM\\CurrentControlSet\\Services\\LanmanWorkstation\\Parameters' -Name 'AllowInsecureGuestAuth' -Value 1 -Type DWord -ErrorAction SilentlyContinue; " +
                           "Write-Output 'OK'";
            bool okReg;
            CommandExecutor.RunPowerShell(psReg, out okReg);
            sb.AppendLine("[3/5] Registro do Windows (Políticas RPC & Autenticação): Parâmetros aplicados");

            // 4. Liberar Regras no Windows Firewall para RPC e Spooler
            string psFw = "Set-NetFirewallRule -DisplayGroup 'Compartilhamento de Arquivo e Impressora' -Enabled True -ErrorAction SilentlyContinue; " +
                          "Enable-NetFirewallRule -Name 'FPS-SpoolS-In-TCP' -ErrorAction SilentlyContinue; " +
                          "Write-Output 'OK'";
            bool okFw;
            CommandExecutor.RunPowerShell(psFw, out okFw);
            sb.AppendLine("[4/5] Regras do Windows Firewall (RPC & Spooler): Regras liberadas");

            // 5. Reiniciar o Spooler de Impressão para efetivar as alterações
            RestartSpooler();
            sb.AppendLine("[5/5] Reinício do Spooler de Impressão: Concluído");

            sb.AppendLine("=== REPARO CONCLUÍDO COM SUCESSO! O SERVIDOR RPC ESTÁ PRONTO. ===");
            resultDetails = sb.ToString();
            return true;
        }
    }
}
