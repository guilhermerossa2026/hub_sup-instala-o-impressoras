---
name: software-engineering-innovator
description: Master skill de engenharia de software e inovação que integra UI/UX (Suporte Hub), redes, diagnósticos do Windows e arquitetura C#/WPF para evoluir o Printer Installer Hub.
---

# Master Skill: Engenharia de Software e Inovação Contínua

Esta master skill combina o conhecimento de todas as skills especializadas do repositório ([suportehub-design](file:///c:/Users/Alisson%20Inovar/Desktop/Guilherme/Nova%20pasta/.agents/skills/suportehub-design/SKILL.md), [printer-hub-development](file:///c:/Users/Alisson%20Inovar/Desktop/Guilherme/Nova%20pasta/.agents/skills/printer-hub-development/SKILL.md), [windows-print-diagnostics](file:///c:/Users/Alisson%20Inovar/Desktop/Guilherme/Nova%20pasta/.agents/skills/windows-print-diagnostics/SKILL.md) e [windows-networking-printers](file:///c:/Users/Alisson%20Inovar/Desktop/Guilherme/Nova%20pasta/.agents/skills/windows-networking-printers/SKILL.md)) para guiar refatorações arquiteturais, inovações de produto e melhorias contínuas no **Printer Installer Hub**.

---

## 1. Mapa de Integração de Skills (Orquestração)

```mermaid
graph TD
    A[software-engineering-innovator] --> B[suportehub-design]
    A --> C[printer-hub-development]
    A --> D[windows-print-diagnostics]
    A --> E[windows-networking-printers]

    B -->|UI/UX Tokens & Design System| F[Printer Installer Hub]
    C -->|Arquitetura C#/WPF & P/Invoke| F
    D -->|Auditoria & Patches de Registro| F
    E -->|Scanner TCP/IP & Telemetria SNMP| F
```

---

## 2. Visão de Arquitetura & Refatoração Modular

Para transformar a aplicação em uma solução limpa, escalável e de fácil manutenção, esta skill orienta a separação do código monolítico `Program.cs` em uma arquitetura em camadas baseada nos princípios **SOLID**:

```
PrinterInstallerHub/
├── App.xaml / App.xaml.cs          # Ponto de entrada da aplicação WPF
├── App.manifest                    # Elevação de privilégios como Admin
├── compile.bat                     # Script de compilação rápida com csc.exe
├── Core/
│   ├── RelayCommand.cs            # Implementação de ICommand para MVVM
│   └── ObservableObject.cs        # Implementação de INotifyPropertyChanged
├── Models/
│   ├── PrinterItem.cs             # Modelo de impressoras do sistema
│   ├── BrandItem.cs               # Marca de impressoras do manifesto
│   ├── ModelItem.cs               # Modelo específico de driver
│   └── DiagnosticReport.cs        # Resultado estruturado de auditorias
├── Native/
│   ├── RawPrinterHelper.cs        # Chamadas P/Invoke da winspool.drv
│   └── Win32Api.cs                # Funções nativas do Windows
├── Services/
│   ├── Interfaces/
│   │   ├── IPrinterService.cs
│   │   ├── INetworkScannerService.cs
│   │   ├── IDiagnosticsService.cs
│   │   └── IDriverSyncService.cs
│   ├── PrinterService.cs          # Gerenciador de Spooler, WMI e PowerShell
│   ├── NetworkScannerService.cs   # Varredura de rede, Socket TCP 9100 e Ping
│   ├── DiagnosticsService.cs      # Motor de auditoria em 6 etapas
│   ├── RegistryFixerService.cs    # Solução de erros 0x11b, 0x709 e Firewall
│   └── DriverSyncService.cs       # Sincronização online/offline do drivers.json
├── ViewModels/
│   ├── MainViewModel.cs           # ViewModel principal (orquestração de abas)
│   ├── WizardViewModel.cs         # Lógica do assistente de instalação
│   ├── ManagerViewModel.cs        # Lógica da gestão e testes de bobina
│   ├── NetworkViewModel.cs        # Lógica de conexão por rede UNC/IP
│   └── FixesViewModel.cs          # Lógica de utilitários e correções
└── Views/
    ├── MainWindow.xaml            # Layout principal com tema Suporte Hub
    ├── Controls/                  # Componentes de UI reaproveitáveis
    │   ├── StatCard.xaml          # Card de métrica
    │   ├── NavButton.xaml         # Botão da Sidebar
    │   └── PillBadge.xaml         # Badge de seção
    └── Styles/
        ├── Colors.xaml            # Tokens de cores (Crimson Red #940009, Glassmorphism)
        └── Typography.xaml        # Tipografia e estilos globais
```

---

## 3. Backlog de Inovações para o Software

Integrando as capacidades técnicas de todas as skills, a seguir está o catálogo de inovações recomendadas para o **Printer Installer Hub**:

### A. Autodescoberta Inteligente de Impressoras na Rede Local (Network Auto-Discovery)
- **Como funciona**: Adicionar um scanner automático de sub-rede que identifica impressoras ligadas na rede local testando a porta `9100` e consultando nomes via `mDNS/NetBIOS` ou `SNMP`.
- **Benefício de UX**: O usuário não precisa saber o IP da impressora; o assistente mostra uma lista de impressoras detectadas com 1-clique para instalar.

### B. Redesign Completo UI/UX (Padrão Suporte Hub / VectorOps)
- **Como funciona**: Aplicar o conjunto de cores `#940009` (Crimson Red), `#104D73` (Deep Blue) e o layout moderno escuro de `https://suportehub.vectorops.com.br/atendimentos`.
- **Benefício de UX**: Sensação visual extremamente moderna, limpa e padronizada com as ferramentas Web do ecossistema.

### C. Teste de Bobina Interativo com Pré-Visualização ESC/POS
- **Como funciona**: Criar um painel visual que permite personalizar o cupom de teste (Logotipo, Razão Social, CNPJ, Texto Customizado) e simular a impressão em tela antes de enviar os bytes RAW para a impressora física.
- **Benefício**: Facilita a validação de suporte técnico para técnicos de PDV e automação comercial.

### D. Servidor Web Interno / API REST Local para Envio de Impressões
- **Como funciona**: Embutir um servidor HTTP ultra-leve em C# (`HttpListener` escutando na porta local `localhost:8989`) que aceita requisições JSON de aplicações web da empresa para imprimir cupons e acionar guilhotina/gaveta sem depender de plugins de navegador.
- **Benefício de Negócio**: Permite que o **Suporte Hub** ou sistemas PDV web imprimam em impressoras térmicas locais diretamente do navegador.

### E. Monitor de Telemetria & Alertas de Spooler em Tempo Real
- **Como funciona**: Serviço em segundo plano que monitora o status do Spooler do Windows e avisa quando uma impressora ficar offline ou com papel travado através de notificações no Windows Notification Center.

---

## 4. Metodologia de Execução de Melhorias

Ao propor ou implementar alterações no software:
1. **Analise o Impacto**: Verifique se a mudança exige elevação de privilégios ou afeta compatibilidade com Windows 10/11.
2. **Consulte as Skills de Domínio**:
   - Para UI/UX -> Consulte `suportehub-design`.
   - Para PowerShell/PInvoke/WPF -> Consulte `printer-hub-development`.
   - Para Erros de Spooler/Registro -> Consulte `windows-print-diagnostics`.
   - Para TCP/IP, Firewall e SNMP -> Consulte `windows-networking-printers`.
3. **Valide com Compilação**: Teste sempre a compilação via `compile.bat` ou script de build para assegurar 0 erros.
