---
name: windows-print-diagnostics
description: Guia avançado de diagnóstico, auditoria, solução de erros de Spooler, correções RPC (0x11b, 0x709) e conectividade de rede para impressoras no Windows.
---

# Diagnóstico e Resolução de Problemas de Impressoras no Windows

Este guia técnico descreve procedimentos, comandos PowerShell, chaves do Registro e técnicas de auditoria automatizada para resolver falhas em impressoras térmicas e de rede no Windows 10/11.

---

## 1. As 6 Etapas do Motor de Auditoria Automatizada

O motor de diagnóstico do Printer Installer Hub realiza uma auditoria em 6 passos críticos:

```
[1/6] Status do Serviço Spooler (spooler)
 └──> Executa `Get-Service spooler` -> Verifica se está 'Running'.

[2/6] Verificação de Documentos na Fila
 └──> Executa `Get-PrintJob -PrinterName` -> Detecta acúmulo de arquivos .SPL/.SHD.

[3/6] Teste de Comunicação Física & Rede
 ├──> Se TCP/IP: Executa Ping ICMP e testa conexão TCP na Porta 9100.
 └──> Se USB: Consulta `Win32_PnPEntity` onde `Service = 'usbprint'`.

[4/6] Compatibilidade do Driver
 └──> Compara nome da impressora com o driver (detecta drivers 'Generic / Text Only').

[5/6] Detecção de Filas Duplicadas
 └──> Consulta `Get-Printer` procurando cópias órfãs (ex: "Impressora (Cópia 1)").

[6/6] Segurança e Regras de Firewall
 └──> Verifica grupo 'Compartilhamento de Arquivo e Impressora' no Firewall do Windows.
```

---

## 2. Correções Automáticas de Erros Frequentes do Windows

### Erro 0x0000011b (Compartilhamento de Impressora Pós-Update)
Causado pelo enrijecimento de autenticação RPC introduzido nas atualizações de segurança do Windows.

**Chave de Registro para Correção:**
- Path: `HKLM:\System\CurrentControlSet\Control\Print`
- Name: `RpcAuthnLevelPrivacyEnabled`
- Type: `DWORD`
- Value: `0`

**Script PowerShell:**
```powershell
Set-ItemProperty -Path 'HKLM:\System\CurrentControlSet\Control\Print' -Name 'RpcAuthnLevelPrivacyEnabled' -Value 0 -Type DWord -Force
Restart-Service spooler
```

---

### Erro 0x00000709 (Conectividade e Nome do Servidor de Impressão)
Causado por restrições de chamadas de procedimento remoto (RPC) sobre nomes de compartilhamento.

**Chaves de Registro para Correção:**
- Path: `HKLM:\Software\Policies\Microsoft\Windows NT\Printers\RPC`
- Name: `RoutingType`
- Type: `DWORD`
- Value: `1`

**Script PowerShell:**
```powershell
if (-not (Test-Path 'HKLM:\Software\Policies\Microsoft\Windows NT\Printers\RPC')) {
  New-Item -Path 'HKLM:\Software\Policies\Microsoft\Windows NT\Printers' -Name 'RPC' -Force
}
Set-ItemProperty -Path 'HKLM:\Software\Policies\Microsoft\Windows NT\Printers\RPC' -Name 'RoutingType' -Value 1 -Type DWord -Force
Restart-Service spooler
```

---

### Autenticação SMB Convidado sem Senha (`AllowInsecureGuestAuth`)
Permite conectar a impressoras compartilhadas em redes locais sem requerer credenciais de domínio/usuário.

**Chave de Registro:**
- Path: `HKLM:\SYSTEM\CurrentControlSet\Services\LanmanWorkstation\Parameters`
- Name: `AllowInsecureGuestAuth`
- Type: `DWORD`
- Value: `1`

---

## 3. Limpeza Forçada de Fila de Impressão Travada

Quando documentos ficam retidos na pasta `%systemroot%\System32\spool\PRINTERS`, a fila trava e impede novas impressões.

### Procedimento de Purga via Terminal:
```cmd
net stop spooler
del /Q /F /S "%systemroot%\System32\spool\PRINTERS\*.*"
net start spooler
```

---

## 4. Diagnóstico de Portas e Comunicação TCP/IP (Porta 9100)

Impressoras térmicas de rede utilizam o protocolo RAW na **Porta TCP 9100**.

### Comandos de Teste Rápido em C#:
```csharp
// Teste de Ping
Ping ping = new Ping();
PingReply reply = ping.Send(ipAddress, 1200);
bool pingSuccess = reply.Status == IPStatus.Success;

// Teste de Sockets na Porta 9100
using (TcpClient client = new TcpClient()) {
    var result = client.BeginConnect(ipAddress, 9100, null, null);
    bool portOpen = result.AsyncWaitHandle.WaitOne(1200);
}
```

---

## 5. Script de Diagnóstico Rápido para PowerShell

Para auditoria via terminal em clientes:
```powershell
Get-CimInstance Win32_Printer | Select-Object Name, PortName, DriverName, Shared, Default | Format-Table -AutoSize
Get-Service spooler | Select-Object Name, Status
```
