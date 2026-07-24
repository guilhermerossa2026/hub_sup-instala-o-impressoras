---
name: printer-hub-development
description: Diretrizes de arquitetura, compilação, desenvolvimento e extensibilidade do Printer Installer Hub (WPF/C#).
---

# Printer Installer Hub - Guia de Desenvolvimento & Arquitetura

Este documento define os padrões de desenvolvimento, compilação, estruturação de código e extensibilidade para o **Printer Installer Hub** da Inovar Sistemas.

---

## 1. Visão Geral da Arquitetura

O **Printer Installer Hub** é uma aplicação desktop nativa desenvolvida em **C# / WPF** focada no gerenciamento, instalação automatizada, diagnóstico de spooler e disparo de comandos físicos ESC/POS para impressoras térmicas e de etiquetas no Windows.

### Componentes Chave da Aplicação

| Módulo / Classe | Responsabilidade |
| :--- | :--- |
| **`MainWindow`** | Gerenciador de interface WPF, navegação por abas, controle do Wizard de 4 passos e interação com o usuário. |
| **`CommandExecutor`** | Executor de scripts PowerShell (`-EncodedCommand`) e utilitários executáveis do Windows (`pnputil.exe`, `net.exe`, `printui.exe`). |
| **`RawPrinterHelper`** | Wrapper P/Invoke da API Win32 (`winspool.drv`: `OpenPrinterA`, `StartDocPrinterA`, `WritePrinter`) para envio de bytes RAW diretos (ESC/POS). |
| **`PrinterDiagnosticsEngine`** | Motor de auditoria automatizada em 6 etapas (Spooler, Fila, Rede/USB, Driver, Duplicidade, Firewall). |
| **`RegistryServiceFixer`** | Utilitário de reparo do registro do Windows para soluções dos erros RPC `0x0000011b`, `0x00000709`, SMB Guest e regras de Firewall. |
| **`DriverDownloader` & JSON Sync** | Parser e sincronizador do arquivo `drivers.json` remoto via GitHub com fallback para dados locais pré-carregados. |

---

## 2. Processo de Compilação (`compile.bat`)

O projeto utiliza o compilador nativo do C# (`csc.exe`) do .NET Framework 4.8 / 4.x para gerar o executável sem necessidade de instalação pesada do Visual Studio.

### Comando de Compilação
```bat
@echo off
set CSC_PATH="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
%CSC_PATH% /target:winexe /out:PrinterInstallerHub.exe /win32manifest:App.manifest /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:System.Xaml.dll /r:System.dll /r:System.Data.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:Microsoft.VisualBasic.dll Program.cs
```

### Regras do Manifesto de Privilégios (`App.manifest`)
- O aplicativo **deve exigir elevação de administrador** (`requireAdministrator`) para manipular o Spooler de Impressão, instalar drivers via `PNPUtil`, registrar portas TCP/IP e aplicar correções no Registro (`HKLM`).

---

## 3. Padrões de Protocolo ESC/POS (Impressão RAW)

Para impressoras térmicas de bobina (Elgin, Epson, Bematech, Daruma), os comandos devem ser transmitidos usando a classe `RawPrinterHelper` com tipo de dados `"RAW"`.

### Comandos Padrão ESC/POS
- **Inicialização da Impressora**: `0x1B, 0x40` (`ESC @`)
- **Corte Parcial/Total de Papel**: `0x1D, 0x56, 0x42, 0x00` (`GS V 66 0`) ou `0x1B, 0x6D` (`ESC m` para Bematech)
- **Abertura de Gaveta de Dinheiro**: `0x1B, 0x70, 0x00, 0x19, 0xFA` (`ESC p 0 25 250`)

### Exemplo de Envio em C#
```csharp
List<byte> bytes = new List<byte>();
bytes.AddRange(new byte[] { 0x1B, 0x40 }); // Reset
bytes.AddRange(Encoding.Default.GetBytes("TEXTO DE TESTE\n\n\n"));
bytes.AddRange(new byte[] { 0x1D, 0x56, 0x42, 0x00 }); // Corte

bool enviado = RawPrinterHelper.SendBytesToPrinter("NomeDaImpressora", bytes.ToArray());
```

---

## 4. Estrutura do Manifesto `drivers.json`

O repositório remoto (ou arquivo local) define a biblioteca de drivers com o seguinte schema:

```json
[
  {
    "Brand": "Elgin",
    "Logo": "🖨",
    "Models": [
      {
        "Name": "i9",
        "Version": "3.2.5",
        "Compatibility": "Windows 10/11 x64",
        "DriverZip": "elgin_i9.zip",
        "InfName": "elgin_i9.inf",
        "DriverName": "ELGIN i9(USB)",
        "DefaultPort": "USB",
        "PaperWidth": "80mm",
        "EscPosCut": "1D564200",
        "EscPosDrawer": "1B700019FA"
      }
    ]
  }
]
```

---

## 5. Diretrizes para Futuras Melhorias

1. **Refatoração em Módulos**:
   - Separar o arquivo monolítico `Program.cs` em uma estrutura organizada de pastas:
     - `UI/` (Views, Controls, Styles)
     - `Services/` (PrinterService, NetworkService, RegistryFixerService)
     - `Models/` (PrinterItem, BrandItem, ModelItem)
     - `Native/` (RawPrinterHelper, Win32Api)
2. **Integração com o Design System Suporte Hub**:
   - Substituir cores legadas pela paleta oficial (`#940009` para Crimson Red, `#104D73` para Deep Blue, `bg-white/5` para transparência glassmorphism).
   - Implementar cantos arredondados suavizados (`CornerRadius="16"`) e ícones no padrão visual VectorOps.
3. **Suporte a Novas Marcas e Modelos**:
   - Manter a compatibilidade com Elgin (i7, i8, i9, L42 PRO), Epson (TM-T20, TM-T20III), Bematech (MP-4200 TH, MP-2800) e Zebra (GC420t, ZD220).
