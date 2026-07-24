---
name: windows-networking-printers
description: Especialista em redes de computadores, conectividade TCP/IP, compartilhamento SMB, firewall, protocolos de impressão (RAW/9100, LPR, IPP, SNMP) e ambiente Windows.
---

# Guia Especializado em Redes, Windows e Conectividade de Impressoras

Este guia contém especificações avançadas de arquitetura de rede, protocolos de comunicação de periféricos de impressão, segurança no Windows e diagnóstico de infraestrutura local para integração com o **Printer Installer Hub**.

---

## 1. Topologia e Protocolos de Rede para Impressão

### A. Portas e Protocolos Principais
| Protocolo | Porta TCP/UDP | Descrição / Uso |
| :--- | :--- | :--- |
| **RAW / JetDirect** | TCP 9100 | Protocolo padrão de transmissão rápida de fluxo de dados de impressão RAW/ESC-POS sem cabeçalhos complexos. |
| **LPR / LPD** | TCP 515 | Line Printer Remote. Utilizado para filas de impressão legadas em ambientes de rede segmentada. |
| **IPP / IPPS** | TCP 631 / 443 | Internet Printing Protocol. Suporta autenticação, criptografia SSL/TLS e descoberta de recursos. |
| **SMB / NetBIOS** | TCP 445 / 139 | Compartilhamento nativo do Windows para impressoras conectadas a outros PCs na rede local. |
| **SNMP** | UDP 161 / 162 | Simple Network Management Protocol. Utilizado para telemetria, consulta de status físico (papel, tampa aberta, nível de fita/toner). |
| **WS-Discovery / mDNS** | UDP 3702 / 5353 | Autodescoberta de dispositivos e impressoras conectadas na mesma sub-rede local. |

---

## 2. Diagnóstico da Camada de Rede (TCP/IP & ICMP)

Para validar a integridade da comunicação com impressoras de rede em C# / PowerShell:

### A. Teste de Socket e Latência (C#)
```csharp
public static class NetworkDiagnostics {
    // Validação de Ping com Timeout Configurável
    public static bool PingHost(string ipAddress, int timeoutMs = 1000) {
        try {
            using (Ping ping = new Ping()) {
                PingReply reply = ping.Send(ipAddress, timeoutMs);
                return reply.Status == IPStatus.Success;
            }
        } catch { return false; }
    }

    // Validação de Porta de Impressão RAW 9100
    public static bool TestPort(string ipAddress, int port = 9100, int timeoutMs = 1200) {
        try {
            using (TcpClient client = new TcpClient()) {
                var ar = client.BeginConnect(ipAddress, port, null, null);
                if (ar.AsyncWaitHandle.WaitOne(timeoutMs)) {
                    client.EndConnect(ar);
                    return true;
                }
            }
        } catch { }
        return false;
    }
}
```

---

## 3. Configurações de Segurança e Firewall do Windows

Para garantir a comunicação transparente de impressoras locais e compartilhadas em ambientes corporativos:

### A. Regras de Firewall para Compartilhamento e Spooler
- **Ativação do Grupo de Regras Padrão**:
  ```powershell
  Set-NetFirewallRule -DisplayGroup "Compartilhamento de Arquivo e Impressora" -Enabled True -Direction Inbound
  ```
- **Liberação de Portas Específicas**:
  ```powershell
  New-NetFirewallRule -DisplayName "Inovar Printer Hub RAW 9100" -Direction Outbound -Protocol TCP -LocalPort 9100 -Action Allow
  ```

### B. Correção do Perfil de Rede (Público vs Privado)
Descoberta e compartilhamento de impressoras são bloqueados por padrão em perfis de rede marcados como "Público".

- **Definir todas as interfaces como Privadas**:
  ```powershell
  Set-NetConnectionProfile -NetworkCategory Private
  ```

### C. Ajuste de Políticas SMB Guest sem Senha
- **Caminho do Registro**: `HKLM:\SYSTEM\CurrentControlSet\Services\LanmanWorkstation\Parameters`
- **Valor**: `AllowInsecureGuestAuth` = `1` (DWORD)

---

## 4. Telemetria e Monitoramento via SNMP (v1 / v2c)

A consulta via SNMP permite que o aplicativo obtenha dados físicos da impressora em tempo real sem precisar enviar trabalhos de impressão:

### OIDs Padrão MIB-II / Printer-MIB (`1.3.6.1.2.1.43`)
- **Status Geral da Impressora (`hrPrinterStatus`)**: `.1.3.6.1.2.1.25.3.5.1.1.1`
  - `3`: Idle (Pronta)
  - `4`: Printing (Imprimindo)
  - `5`: Warmup / Processing
- **Erros Detectados (`hrPrinterDetectedErrorState`)**: `.1.3.6.1.2.1.25.3.5.1.2.1`
  - Detecta: `Low Paper`, `No Paper`, `Low Toner`, `Door Open`, `Jammed`.

---

## 5. Estratégias para Autodescoberta de Impressoras na Rede

1. **Scanner de Sub-rede Ativo**:
   - Varredura assíncrona (`Task.WhenAll`) no intervalo da máscara da sub-rede local (ex: `192.168.1.1` a `192.168.1.254`) testando respostas na porta 9100.
2. **Consulta WS-Discovery (WSD)**:
   - Envio de pacote Multicast UDP para a porta `3702` para listar dispositivos PnP de rede compatíveis com Windows.
