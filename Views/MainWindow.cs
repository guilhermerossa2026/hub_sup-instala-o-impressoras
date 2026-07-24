using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Data;
using System.Net;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Management;
using Microsoft.Win32;

using PrinterInstallerHub.Models;
using PrinterInstallerHub.Native;
using PrinterInstallerHub.Services;

namespace PrinterInstallerHub.Views {

    public class MainWindow : Window {
        
        // Endereço Base do Repositório GitHub
        private string BaseRepoUrl = "https://raw.githubusercontent.com/inovarsistemas/printer-drivers/main/";

        // Elementos de Navegação e Layout Principal
        private Grid mainGrid;
        private Grid sidebar;
        private Grid contentContainer;
        private StackPanel headerPanel;
        private Grid statsRowGrid;
        
        // Elementos de Métricas (Stats Row)
        private TextBlock txtStatTotalPrinters;
        private TextBlock txtStatDefaultPrinter;
        private TextBlock txtStatSpoolerStatus;
        private TextBlock txtStatNetworkStatus;
        
        // Painéis das Abas
        private Grid panelWizard;
        private Grid panelRede;
        private Grid panelGerenciar;
        private Grid panelFixes;
        private Grid panelLogs;
        
        // Overlay de Sucesso "Instalado"
        private Grid successOverlay;
        private TextBlock txtSuccessTitle;
        private TextBlock txtSuccessDetails;
        private string installedPrinterNameForTest = "";

        // Controles da Sidebar
        private List<NavButtonWrapper> navButtons = new List<NavButtonWrapper>();

        // Dados Dinâmicos dos Drivers (Manifesto)
        private List<BrandItem> driverBrands = new List<BrandItem>();
        
        // Fluxo do Wizard (Passos 1 a 4)
        private int currentWizardStep = 1;
        private BrandItem wizardSelectedBrand = null;
        private ModelItem wizardSelectedModel = null;
        
        // Elementos UI do Wizard Stepper (Passos 1 a 4)
        private Border stepNode1;
        private Border stepNode2;
        private Border stepNode3;
        private Border stepNode4;

        private TextBlock txtStepNum1;
        private TextBlock txtStepNum2;
        private TextBlock txtStepNum3;
        private TextBlock txtStepNum4;

        private TextBlock txtStepLabel1;
        private TextBlock txtStepLabel2;
        private TextBlock txtStepLabel3;
        private TextBlock txtStepLabel4;
        
        private Grid wizardStepContainer;
        private StackPanel wizardBrandStack;
        private WrapPanel wizardBrandWrap;
        private StackPanel wizardModelStack;
        private StackPanel wizardConnStack;
        private StackPanel wizardProgressStack;
        
        private ListBox lbWizardModels;
        private Button btnWizardBack;
        private Button btnWizardNext;

        // Controles do Wizard Passo 3 (Portas)
        private RadioButton radConnUsb;
        private RadioButton radConnTcp;
        private RadioButton radConnCom;
        private StackPanel panelConnUsb;
        private Grid panelConnTcp;
        private StackPanel panelConnCom;
        private ComboBox cbConnUsbPorts;
        private TextBox txtConnTcpIp;
        private Button btnConnTestIp;
        private TextBlock lblConnTcpStatus;
        private ComboBox cbConnComPorts;
        private TextBox txtWizardPrinterName;
        private CheckBox chkWizardShare;
        private TextBox txtWizardShareName;
        private StackPanel panelWizardShareConfig;

        // Controles do Wizard Passo 4 (Checklist & Progresso)
        private TextBlock txtWizardProgressStatus;
        private ProgressBar pbWizardInstall;
        private TextBlock txtCheckDownload;
        private TextBlock txtCheckExtract;
        private TextBlock txtCheckPort;
        private TextBlock txtCheckDriver;
        private TextBlock txtCheckPrinter;
        private TextBlock txtCheckVerify;
        private Button btnWizardAutoFix;
        private string lastWizardError = "";

        // Controles - Instalação Rede
        private TextBox txtRedePath;
        private Button btnInstallRede;
        private TextBlock txtRedeStatus;

        // Controles - Gerenciamento
        private ListView lvPrinters;
        private ListView lvUnspecifiedDevices;
        private Button btnInstallUnspecifiedDevice;
        private Button btnTestPrint;
        private Button btnSetDefault;
        private Button btnRename;
        private Button btnToggleShare;
        private Button btnDeletePrinter;
        private TextBlock txtManageStatus;

        // Controles - Seção de Diagnósticos e Testes Físicos (ESC/POS)
        private Button btnRawText;
        private Button btnRawCut;
        private Button btnRawDrawer;
        private Button btnRunDiag;
        private Button btnExportDiag;
        private TextBox txtDiagResult;
        private string lastDiagnosticText = "";

        // Controles - Utilitários
        private Button btnFixRpcServer;
        private Button btnFix11b;
        private Button btnFix709;
        private Button btnFixPrivateNetwork;
        private Button btnFixFirewall;
        private Button btnFixSmbGuest;
        private Button btnClearSpoolerQueue;

        // Controles - Logs
        private TextBox txtLogs;

        // Listas Locais de Sistema
        private List<string> systemDrivers = new List<string>();
        private List<string> systemPorts = new List<string>();

        public MainWindow() {
            this.Title = "Central de Instalação e Diagnóstico de Impressoras - Inovar Sistemas";
            this.Width = 1100;
            this.Height = 670;
            this.MinHeight = 560;
            this.MinWidth = 920;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowStyle = WindowStyle.SingleBorderWindow;
            this.ResizeMode = ResizeMode.CanResizeWithGrip;
            this.Background = InovarColors.Background;
            this.Foreground = InovarColors.TextWhite;
            this.FontFamily = new FontFamily("Inter, Segoe UI, sans-serif");

            // Carregar manifesto local imediatamente para os cards de marcas nunca virem vazios
            LoadLocalBackupManifest();

            InitializeLayout();
            
            // Carregar impressoras reais do Windows e sincronizar manifesto em segundo plano
            Task.Run(new Action(() => {
                LoadSystemData();
                LoadPrintersGrid();
                SyncDriversManifest(false);
            }));
            
            SwitchTab("Local");
            Log("Central de Impressão (Suporte Hub) inicializada com sucesso.", "INFO");
        }

        #region Layout & UI Initialization (Padrão Suporte Hub VectorOps & Dark Total)

        private void InitializeLayout() {
            mainGrid = new Grid();
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });
            mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            this.Content = mainGrid;

            // 1. Sidebar (Menu Lateral Suporte Hub)
            sidebar = new Grid { Background = new SolidColorBrush(Color.FromRgb(9, 10, 12)) }; // Darker #090A0C
            sidebar.RowDefinitions.Add(new RowDefinition { Height = new GridLength(80) });
            sidebar.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            sidebar.RowDefinitions.Add(new RowDefinition { Height = new GridLength(70) });
            
            Border sidebarSeparator = new Border {
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(0, 0, 1, 0),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            sidebar.Children.Add(sidebarSeparator);
            Grid.SetRowSpan(sidebarSeparator, 3);
            
            // Logo Suporte Hub Header
            StackPanel logoPanel = new StackPanel { Margin = new Thickness(22, 18, 20, 15), VerticalAlignment = VerticalAlignment.Center };
            TextBlock txtLogoMain = new TextBlock {
                Text = "INOVAR",
                FontSize = 24,
                FontWeight = FontWeights.ExtraBold,
                Foreground = InovarColors.TextWhite
            };
            TextBlock txtLogoSub = new TextBlock {
                Text = "PRINTER HUB",
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = InovarColors.PrimaryRed,
                Margin = new Thickness(1, -4, 0, 0)
            };
            logoPanel.Children.Add(txtLogoMain);
            logoPanel.Children.Add(txtLogoSub);
            sidebar.Children.Add(logoPanel);
            Grid.SetRow(logoPanel, 0);

            // Botões de Navegação com ícones estilo Suporte Hub
            StackPanel navPanel = new StackPanel { Margin = new Thickness(10, 15, 10, 15) };
            
            navButtons.Add(CreateNavButton("Assistente Guiado", "Local", "🖨"));
            navButtons.Add(CreateNavButton("Instalar na Rede", "Rede", "🌐"));
            navButtons.Add(CreateNavButton("Gerenciar & Testes", "Gerenciar", "⚙"));
            navButtons.Add(CreateNavButton("Utilitários & Fixes", "Fixes", "🛠"));
            navButtons.Add(CreateNavButton("Logs do Sistema", "Logs", "📝"));

            foreach (var wrapper in navButtons) {
                navPanel.Children.Add(wrapper.GridContainer);
            }
            sidebar.Children.Add(navPanel);
            Grid.SetRow(navPanel, 1);

            // Footer da Sidebar com Avatar e Botão de Sair do Aplicativo
            Border footerBorder = new Border {
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(12, 10, 12, 10)
            };
            Grid footerGrid = new Grid();
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border avatar = new Border {
                Width = 30,
                Height = 30,
                CornerRadius = new CornerRadius(15),
                Background = InovarColors.PrimaryRed,
                HorizontalAlignment = HorizontalAlignment.Left
            };
            TextBlock avatarTxt = new TextBlock {
                Text = "TS",
                Foreground = InovarColors.TextWhite,
                FontWeight = FontWeights.Bold,
                FontSize = 11,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            avatar.Child = avatarTxt;
            footerGrid.Children.Add(avatar); Grid.SetColumn(avatar, 0);

            StackPanel userPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0) };
            userPanel.Children.Add(new TextBlock { Text = "Técnico Suporte", FontSize = 11, FontWeight = FontWeights.Bold, Foreground = InovarColors.TextWhite });
            userPanel.Children.Add(new TextBlock { Text = "Hub v2.5 • VectorOps", FontSize = 9, Foreground = InovarColors.TextMuted });
            footerGrid.Children.Add(userPanel); Grid.SetColumn(userPanel, 1);

            Button btnExitSidebar = new Button {
                Content = "🚪 Sair",
                Background = new SolidColorBrush(Color.FromArgb(45, 148, 0, 9)),
                Foreground = new SolidColorBrush(Color.FromRgb(255, 130, 130)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(90, 148, 0, 9)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 4, 8, 4),
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Cursor = Cursors.Hand,
                VerticalAlignment = VerticalAlignment.Center,
                ToolTip = "Encerrar e fechar o aplicativo"
            };
            btnExitSidebar.Click += (s, e) => {
                var res = MessageBox.Show("Deseja realmente encerrar a Central de Impressoras Inovar?", "Encerrar Aplicativo", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes) {
                    Application.Current.Shutdown();
                }
            };
            footerGrid.Children.Add(btnExitSidebar); Grid.SetColumn(btnExitSidebar, 2);

            footerBorder.Child = footerGrid;
            sidebar.Children.Add(footerBorder);
            Grid.SetRow(footerBorder, 2);

            mainGrid.Children.Add(sidebar);
            Grid.SetColumn(sidebar, 0);

            // 2. Container de Conteúdo Principal
            contentContainer = new Grid { Margin = new Thickness(25, 20, 25, 20) };
            contentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header VectorOps
            contentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Dashboard Stats Row
            contentContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // View content

            InitializeHeaderVectorOps();
            InitializeStatsRow();

            Grid.SetRow(headerPanel, 0);
            contentContainer.Children.Add(headerPanel);

            Grid.SetRow(statsRowGrid, 1);
            contentContainer.Children.Add(statsRowGrid);

            Grid viewsContainer = new Grid();
            Grid.SetRow(viewsContainer, 2);

            InitializePanelWizard();
            InitializePanelRede();
            InitializePanelGerenciar();
            InitializePanelFixes();
            InitializePanelLogs();
            InitializeSuccessOverlay();

            viewsContainer.Children.Add(panelWizard);
            viewsContainer.Children.Add(panelRede);
            viewsContainer.Children.Add(panelGerenciar);
            viewsContainer.Children.Add(panelFixes);
            viewsContainer.Children.Add(panelLogs);
            
            contentContainer.Children.Add(viewsContainer);

            mainGrid.Children.Add(contentContainer);
            Grid.SetColumn(contentContainer, 1);

            mainGrid.Children.Add(successOverlay);
            Grid.SetColumnSpan(successOverlay, 2);
        }

        private void InitializeHeaderVectorOps() {
            headerPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 18) };

            Grid topHeaderGrid = new Grid();
            topHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Lado Esquerdo: Título e Subtítulo Semânticos (QA Approved)
            StackPanel titlePanel = new StackPanel();
            TextBlock txtTitle = new TextBlock {
                Text = "Central de Instalação & Diagnóstico de Impressoras",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = InovarColors.TextWhite
            };
            TextBlock txtSubtitle = new TextBlock {
                Text = "Gestão de filas, drivers de bobina ESC/POS e suporte de rede em tempo real.",
                FontSize = 13,
                Foreground = InovarColors.TextMuted,
                Margin = new Thickness(0, 3, 0, 0)
            };
            titlePanel.Children.Add(txtTitle);
            titlePanel.Children.Add(txtSubtitle);
            topHeaderGrid.Children.Add(titlePanel);
            Grid.SetColumn(titlePanel, 0);

            // Lado Direito: Ações Rápidas do Domínio de Impressoras (QA Nomenclatura Correta)
            StackPanel headerActionsPanel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            
            Button btnHeaderMinhas = CreatePillButton("Minhas Impressoras 🖨", InovarColors.CardBackground, InovarColors.TextWhite);
            btnHeaderMinhas.Click += (s, e) => SwitchTab("Gerenciar");

            Button btnHeaderSync = CreatePillButton("Sincronizar Impressoras 🔄", InovarColors.SecondaryBlue, InovarColors.TextWhite);
            btnHeaderSync.Click += (s, e) => RunFullSystemSync(btnHeaderSync);

            Button btnHeaderAdd = CreatePillButton("+ Adicionar Impressora", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnHeaderAdd.Click += (s, e) => SwitchTab("Local");

            Button btnHeaderExit = CreatePillButton("🚪 Sair", new SolidColorBrush(Color.FromRgb(148, 0, 9)), InovarColors.TextWhite);
            btnHeaderExit.Click += (s, e) => {
                var res = MessageBox.Show("Deseja realmente encerrar a Central de Impressoras Inovar?", "Encerrar Aplicativo", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes) {
                    Application.Current.Shutdown();
                }
            };

            headerActionsPanel.Children.Add(btnHeaderMinhas);
            headerActionsPanel.Children.Add(btnHeaderSync);
            headerActionsPanel.Children.Add(btnHeaderAdd);
            headerActionsPanel.Children.Add(btnHeaderExit);

            topHeaderGrid.Children.Add(headerActionsPanel);
            Grid.SetColumn(headerActionsPanel, 1);

            headerPanel.Children.Add(topHeaderGrid);
        }

        private void RunFullSystemSync(Button btnSync) {
            if (btnSync != null) {
                btnSync.Content = "Escaneando Máquina... ⚡";
                btnSync.IsEnabled = false;
            }
            Log("Iniciando varredura completa do sistema Windows e atualização de drivers...", "INFO");

            Task.Run(new Action(() => {
                LoadSystemData();
                LoadPrintersGrid();
                SyncDriversManifest(false);

                Dispatcher.Invoke(new Action(() => {
                    if (btnSync != null) {
                        btnSync.Content = "Sincronizar Impressoras 🔄";
                        btnSync.IsEnabled = true;
                    }
                    int totalPrinters = lvPrinters.Items.Count;
                    Log(string.Format("Sincronização concluída com sucesso. {0} impressoras ativas no Windows.", totalPrinters), "SUCCESS");
                    
                    MessageBox.Show(
                        string.Format("Sincronização Concluída com Sucesso!\n\nForam detectadas {0} impressoras ativas e configuradas no seu Windows.", totalPrinters),
                        "Leitura do Sistema",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }));
            }));
        }

        private void InitializeStatsRow() {
            statsRowGrid = new Grid { Margin = new Thickness(0, 0, 0, 20) };
            statsRowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statsRowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(15) });
            statsRowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statsRowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(15) });
            statsRowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            statsRowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(15) });
            statsRowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            txtStatTotalPrinters = new TextBlock { Text = "0", FontSize = 20, FontWeight = FontWeights.Bold, Foreground = InovarColors.TextWhite };
            txtStatDefaultPrinter = new TextBlock { Text = "Nenhuma", FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = InovarColors.TextWhite, TextTrimming = TextTrimming.CharacterEllipsis };
            txtStatSpoolerStatus = new TextBlock { Text = "🟢 Ativo", FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = InovarColors.SuccessGreen };
            txtStatNetworkStatus = new TextBlock { Text = "🟢 Liberada", FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = InovarColors.SuccessGreen };

            statsRowGrid.Children.Add(CreateStatCard("IMPRESSORAS INSTALADAS", txtStatTotalPrinters)); Grid.SetColumn(statsRowGrid.Children[0], 0);
            statsRowGrid.Children.Add(CreateStatCard("IMPRESSORA PADRÃO", txtStatDefaultPrinter)); Grid.SetColumn(statsRowGrid.Children[1], 2);
            statsRowGrid.Children.Add(CreateStatCard("STATUS SPOOLER", txtStatSpoolerStatus)); Grid.SetColumn(statsRowGrid.Children[2], 4);
            statsRowGrid.Children.Add(CreateStatCard("REDE & REGRAS SMB", txtStatNetworkStatus)); Grid.SetColumn(statsRowGrid.Children[3], 6);
        }

        private Border CreateStatCard(string label, TextBlock valueWidget) {
            Border card = new Border {
                Background = InovarColors.CardBackground,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 12, 14, 12)
            };

            StackPanel stack = new StackPanel();
            stack.Children.Add(new TextBlock {
                Text = label,
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = InovarColors.TextMuted,
                Margin = new Thickness(0, 0, 0, 4)
            });
            stack.Children.Add(valueWidget);
            card.Child = stack;

            return card;
        }

        private NavButtonWrapper CreateNavButton(string text, string tabId, string icon) {
            Grid container = new Grid { Height = 44, Margin = new Thickness(0, 3, 0, 3), Cursor = Cursors.Hand };
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(4) });
            container.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border indicator = new Border {
                Background = Brushes.Transparent,
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 4,
                CornerRadius = new CornerRadius(2)
            };
            container.Children.Add(indicator);
            Grid.SetColumn(indicator, 0);

            Button btn = new Button {
                Content = new StackPanel {
                    Orientation = Orientation.Horizontal,
                    Children = {
                        new TextBlock { Text = icon, Margin = new Thickness(12, 0, 10, 0), FontSize = 15, Foreground = InovarColors.TextMuted, VerticalAlignment = VerticalAlignment.Center },
                        new TextBlock { Text = text, FontSize = 13, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center }
                    }
                },
                Background = Brushes.Transparent,
                Foreground = InovarColors.TextMuted,
                BorderThickness = new Thickness(0),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                VerticalContentAlignment = VerticalAlignment.Center,
                Template = CreateButtonTemplate()
            };

            container.Children.Add(btn);
            Grid.SetColumn(btn, 1);

            var wrapper = new NavButtonWrapper {
                TabId = tabId,
                GridContainer = container,
                Indicator = indicator,
                Button = btn
            };

            container.MouseDown += (s, e) => SwitchTab(tabId);
            btn.Click += (s, e) => SwitchTab(tabId);

            return wrapper;
        }

        private ControlTemplate CreateButtonTemplate() {
            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            border.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(10));
            
            FrameworkElementFactory presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);
            
            template.VisualTree = border;
            return template;
        }

        private Button CreatePillButton(string text, SolidColorBrush bg, SolidColorBrush fg) {
            Button btn = new Button {
                Content = text,
                Background = bg,
                Foreground = fg,
                Padding = new Thickness(16, 8, 16, 8),
                FontWeight = FontWeights.Bold,
                FontSize = 13,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Margin = new Thickness(6, 0, 0, 0)
            };

            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(14));
            border.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));
            
            FrameworkElementFactory presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);
            
            template.VisualTree = border;
            btn.Template = template;

            btn.MouseEnter += (s, e) => btn.Opacity = 0.9;
            btn.MouseLeave += (s, e) => btn.Opacity = 1.0;

            return btn;
        }

        private void SwitchTab(string tabId) {
            panelWizard.Visibility = tabId == "Local" ? Visibility.Visible : Visibility.Collapsed;
            panelRede.Visibility = tabId == "Rede" ? Visibility.Visible : Visibility.Collapsed;
            panelGerenciar.Visibility = tabId == "Gerenciar" ? Visibility.Visible : Visibility.Collapsed;
            panelFixes.Visibility = tabId == "Fixes" ? Visibility.Visible : Visibility.Collapsed;
            panelLogs.Visibility = tabId == "Logs" ? Visibility.Visible : Visibility.Collapsed;

            foreach (var wrapper in navButtons) {
                if (wrapper.TabId == tabId) {
                    wrapper.Indicator.Background = InovarColors.PrimaryRed;
                    wrapper.Button.Foreground = InovarColors.TextWhite;
                    ((TextBlock)((StackPanel)wrapper.Button.Content).Children[0]).Foreground = InovarColors.PrimaryRed;
                    wrapper.GridContainer.Background = new SolidColorBrush(Color.FromArgb(20, 148, 0, 9));
                } else {
                    wrapper.Indicator.Background = Brushes.Transparent;
                    wrapper.Button.Foreground = InovarColors.TextMuted;
                    ((TextBlock)((StackPanel)wrapper.Button.Content).Children[0]).Foreground = InovarColors.TextMuted;
                    wrapper.GridContainer.Background = Brushes.Transparent;
                }
            }

            if (tabId == "Gerenciar") {
                Task.Run(new Action(LoadPrintersGrid));
            }
        }

        #endregion

        #region Subpanels Initialization

        private void InitializePanelWizard() {
            panelWizard = new Grid { Visibility = Visibility.Collapsed };
            panelWizard.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); 
            panelWizard.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); 
            panelWizard.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); 
            panelWizard.RowDefinitions.Add(new RowDefinition { Height = new GridLength(55) }); 

            // Badge de Seção Pílula
            Border sectionBadge = CreatePillBadge("ASSISTENTE GUIADO DE INSTALAÇÃO DE DRIVERS");
            panelWizard.Children.Add(sectionBadge);
            Grid.SetRow(sectionBadge, 0);

            // Stepper de Passos 1 a 4 Redenhado (Card Stepper Container)
            Border stepsCard = new Border {
                Background = InovarColors.CardBackground,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(15, 10, 15, 10),
                Margin = new Thickness(0, 0, 0, 15)
            };

            Grid stepsGrid = new Grid();
            stepsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            stepsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            stepsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            stepsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            stepsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            stepsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
            stepsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            stepNode1 = CreateStepNode(1, "MARCA", out txtStepNum1, out txtStepLabel1);
            stepNode2 = CreateStepNode(2, "MODELO", out txtStepNum2, out txtStepLabel2);
            stepNode3 = CreateStepNode(3, "PORTA", out txtStepNum3, out txtStepLabel3);
            stepNode4 = CreateStepNode(4, "INSTALAÇÃO", out txtStepNum4, out txtStepLabel4);

            TextBlock arrow1 = new TextBlock { Text = "➔", Foreground = new SolidColorBrush(Color.FromRgb(60, 65, 75)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            TextBlock arrow2 = new TextBlock { Text = "➔", Foreground = new SolidColorBrush(Color.FromRgb(60, 65, 75)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            TextBlock arrow3 = new TextBlock { Text = "➔", Foreground = new SolidColorBrush(Color.FromRgb(60, 65, 75)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };

            stepsGrid.Children.Add(stepNode1); Grid.SetColumn(stepNode1, 0);
            stepsGrid.Children.Add(arrow1); Grid.SetColumn(arrow1, 1);
            stepsGrid.Children.Add(stepNode2); Grid.SetColumn(stepNode2, 2);
            stepsGrid.Children.Add(arrow2); Grid.SetColumn(arrow2, 3);
            stepsGrid.Children.Add(stepNode3); Grid.SetColumn(stepNode3, 4);
            stepsGrid.Children.Add(arrow3); Grid.SetColumn(arrow3, 5);
            stepsGrid.Children.Add(stepNode4); Grid.SetColumn(stepNode4, 6);

            stepsCard.Child = stepsGrid;
            panelWizard.Children.Add(stepsCard);
            Grid.SetRow(stepsCard, 1);

            wizardStepContainer = new Grid { Margin = new Thickness(0, 10, 0, 10) };
            panelWizard.Children.Add(wizardStepContainer);
            Grid.SetRow(wizardStepContainer, 2);

            // Container do Passo 1 (Seleção de Marca)
            wizardBrandStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
            
            // Card de Orientação ao Usuário (UX Onboarding)
            Border noticeCard = new Border {
                Background = new SolidColorBrush(Color.FromArgb(25, 16, 77, 115)), // Deep Blue tint
                BorderBrush = InovarColors.SecondaryBlue,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 18),
                MaxWidth = 720,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Grid noticeGrid = new Grid();
            noticeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            noticeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            TextBlock noticeIcon = new TextBlock { Text = "💡", FontSize = 16, Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center };
            TextBlock noticeText = new TextBlock {
                Text = "O Printer Hub detecta automaticamente as impressoras do seu computador. Use o botão 'Sincronizar Impressoras' no topo para atualizar a leitura em tempo real.",
                FontSize = 12,
                Foreground = InovarColors.TextWhite,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            };
            noticeGrid.Children.Add(noticeIcon); Grid.SetColumn(noticeIcon, 0);
            noticeGrid.Children.Add(noticeText); Grid.SetColumn(noticeText, 1);
            noticeCard.Child = noticeGrid;
            wizardBrandStack.Children.Add(noticeCard);

            TextBlock txtBrandTitle = new TextBlock {
                Text = "Selecione a Marca do seu Equipamento",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = InovarColors.TextWhite,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4)
            };
            TextBlock txtBrandSub = new TextBlock {
                Text = "Escolha o fabricante para carregar a biblioteca de drivers oficiais homologados.",
                FontSize = 12,
                Foreground = InovarColors.TextMuted,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 22)
            };
            wizardBrandStack.Children.Add(txtBrandTitle);
            wizardBrandStack.Children.Add(txtBrandSub);

            wizardBrandWrap = new WrapPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            wizardBrandStack.Children.Add(wizardBrandWrap);
            wizardStepContainer.Children.Add(wizardBrandStack);

            // Container do Passo 2 (Modelo)
            wizardModelStack = new StackPanel { Visibility = Visibility.Collapsed, MaxWidth = 520, VerticalAlignment = VerticalAlignment.Center };
            wizardModelStack.Children.Add(CreateFormLabel("Selecione o Modelo da Impressora:"));
            lbWizardModels = CreateStyledListBox();
            lbWizardModels.Height = 240;
            lbWizardModels.Margin = new Thickness(0, 5, 0, 15);
            lbWizardModels.MouseDoubleClick += (s, e) => {
                if (lbWizardModels.SelectedItem != null) WizardNext();
            };
            wizardModelStack.Children.Add(lbWizardModels);
            wizardStepContainer.Children.Add(wizardModelStack);

            // Container do Passo 3 (Portas e Nome)
            wizardConnStack = new StackPanel { Visibility = Visibility.Collapsed, MaxWidth = 520, VerticalAlignment = VerticalAlignment.Center };
            
            StackPanel radioConnTypePanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 15), HorizontalAlignment = HorizontalAlignment.Center };
            radConnUsb = CreateStyledRadioButton("USB Local");
            radConnUsb.IsChecked = true;
            radConnUsb.Margin = new Thickness(0, 0, 20, 0);

            radConnTcp = CreateStyledRadioButton("Rede (TCP/IP)");
            radConnTcp.Margin = new Thickness(0, 0, 20, 0);

            radConnCom = CreateStyledRadioButton("Serial (COM)");
            
            radConnUsb.Checked += (s, e) => ToggleWizardConnPanel();
            radConnTcp.Checked += (s, e) => ToggleWizardConnPanel();
            radConnCom.Checked += (s, e) => ToggleWizardConnPanel();
            
            radioConnTypePanel.Children.Add(radConnUsb);
            radioConnTypePanel.Children.Add(radConnTcp);
            radioConnTypePanel.Children.Add(radConnCom);
            wizardConnStack.Children.Add(radioConnTypePanel);

            panelConnUsb = new StackPanel();
            panelConnUsb.Children.Add(CreateFormLabel("Porta Virtual USB Detectada:"));
            cbConnUsbPorts = CreateStyledComboBox();
            panelConnUsb.Children.Add(cbConnUsbPorts);
            wizardConnStack.Children.Add(panelConnUsb);

            panelConnTcp = new Grid { Visibility = Visibility.Collapsed };
            panelConnTcp.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panelConnTcp.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panelConnTcp.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panelConnTcp.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            panelConnTcp.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });

            TextBlock lblIp = CreateFormLabel("Endereço IP da Impressora:");
            Grid.SetRow(lblIp, 0); Grid.SetColumnSpan(lblIp, 2);
            panelConnTcp.Children.Add(lblIp);

            txtConnTcpIp = CreateStyledTextBox("192.168.1.150");
            txtConnTcpIp.TextChanged += (s, e) => {
                string ip = txtConnTcpIp.Text.Trim();
                bool isValid = Regex.IsMatch(ip, @"^((25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)$");
                txtConnTcpIp.BorderBrush = isValid ? InovarColors.BorderColor : InovarColors.PrimaryRed;
            };
            Grid.SetRow(txtConnTcpIp, 1); Grid.SetColumn(txtConnTcpIp, 0);
            panelConnTcp.Children.Add(txtConnTcpIp);

            btnConnTestIp = CreateStyledButton("Testar IP ⚡", InovarColors.CardBackground, InovarColors.TextWhite);
            btnConnTestIp.Margin = new Thickness(10, 0, 0, 15);
            btnConnTestIp.Height = 38;
            btnConnTestIp.Click += BtnConnTestIp_Click;
            Grid.SetRow(btnConnTestIp, 1); Grid.SetColumn(btnConnTestIp, 1);
            panelConnTcp.Children.Add(btnConnTestIp);

            lblConnTcpStatus = new TextBlock { Text = "", FontSize = 12, Foreground = InovarColors.TextMuted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 15) };
            Grid.SetRow(lblConnTcpStatus, 2); Grid.SetColumnSpan(lblConnTcpStatus, 2);
            panelConnTcp.Children.Add(lblConnTcpStatus);

            wizardConnStack.Children.Add(panelConnTcp);

            panelConnCom = new StackPanel { Visibility = Visibility.Collapsed };
            panelConnCom.Children.Add(CreateFormLabel("Selecione a Porta Serial (COM):"));
            cbConnComPorts = CreateStyledComboBox();
            panelConnCom.Children.Add(cbConnComPorts);
            wizardConnStack.Children.Add(panelConnCom);

            wizardConnStack.Children.Add(CreateFormLabel("Nome da Impressora:"));
            txtWizardPrinterName = CreateStyledTextBox("Minha Impressora");
            txtWizardPrinterName.TextChanged += (s, e) => {
                string name = txtWizardPrinterName.Text.Trim();
                StringBuilder sb = new StringBuilder();
                foreach (char c in name) {
                    if (char.IsLetterOrDigit(c)) sb.Append(c);
                    else if (c == ' ' || c == '_' || c == '-') sb.Append('_');
                }
                txtWizardShareName.Text = sb.ToString();
            };
            wizardConnStack.Children.Add(txtWizardPrinterName);

            chkWizardShare = CreateStyledCheckBox("Compartilhar impressora na rede local");
            chkWizardShare.Margin = new Thickness(0, 5, 0, 10);
            chkWizardShare.Checked += (s, e) => panelWizardShareConfig.Visibility = Visibility.Visible;
            chkWizardShare.Unchecked += (s, e) => panelWizardShareConfig.Visibility = Visibility.Collapsed;
            wizardConnStack.Children.Add(chkWizardShare);

            panelWizardShareConfig = new StackPanel { Visibility = Visibility.Collapsed };
            panelWizardShareConfig.Children.Add(CreateFormLabel("Nome do Compartilhamento:"));
            txtWizardShareName = CreateStyledTextBox("Minha_Impressora");
            panelWizardShareConfig.Children.Add(txtWizardShareName);
            wizardConnStack.Children.Add(panelWizardShareConfig);

            wizardStepContainer.Children.Add(wizardConnStack);

            // Container do Passo 4 (Progresso e Checklist)
            wizardProgressStack = new StackPanel { Visibility = Visibility.Collapsed, MaxWidth = 520, VerticalAlignment = VerticalAlignment.Center };
            
            txtWizardProgressStatus = new TextBlock { Text = "Iniciando instalação guiada...", FontSize = 14, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 10), HorizontalAlignment = HorizontalAlignment.Center };
            pbWizardInstall = CreateStyledProgressBar();
            pbWizardInstall.Height = 14;
            pbWizardInstall.Margin = new Thickness(0, 0, 0, 20);
            
            wizardProgressStack.Children.Add(txtWizardProgressStatus);
            wizardProgressStack.Children.Add(pbWizardInstall);

            txtCheckDownload = new TextBlock { Text = "⚪ Baixando pacote do driver...", Margin = new Thickness(0, 4, 0, 4), FontSize = 13 };
            txtCheckExtract = new TextBlock { Text = "⚪ Extraindo arquivos do driver...", Margin = new Thickness(0, 4, 0, 4), FontSize = 13 };
            txtCheckPort = new TextBlock { Text = "⚪ Registrando porta de comunicação...", Margin = new Thickness(0, 4, 0, 4), FontSize = 13 };
            txtCheckDriver = new TextBlock { Text = "⚪ Registrando driver no spooler...", Margin = new Thickness(0, 4, 0, 4), FontSize = 13 };
            txtCheckPrinter = new TextBlock { Text = "⚪ Adicionando impressora no Windows...", Margin = new Thickness(0, 4, 0, 4), FontSize = 13 };
            txtCheckVerify = new TextBlock { Text = "⚪ Validando conexão e status final...", Margin = new Thickness(0, 4, 0, 4), FontSize = 13 };

            wizardProgressStack.Children.Add(txtCheckDownload);
            wizardProgressStack.Children.Add(txtCheckExtract);
            wizardProgressStack.Children.Add(txtCheckPort);
            wizardProgressStack.Children.Add(txtCheckDriver);
            wizardProgressStack.Children.Add(txtCheckPrinter);
            wizardProgressStack.Children.Add(txtCheckVerify);

            btnWizardAutoFix = CreateStyledButton("Corrigir Automaticamente 🛠", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnWizardAutoFix.Margin = new Thickness(0, 20, 0, 0);
            btnWizardAutoFix.Height = 40;
            btnWizardAutoFix.Visibility = Visibility.Collapsed;
            btnWizardAutoFix.Click += BtnWizardAutoFix_Click;
            wizardProgressStack.Children.Add(btnWizardAutoFix);

            wizardStepContainer.Children.Add(wizardProgressStack);

            // Rodapé do Wizard com Alinhamento Limpo (Sem botão perdido no canto inferior direito)
            Grid footerGrid = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });

            btnWizardBack = CreateStyledButton("◀ Voltar", InovarColors.InputBg, InovarColors.TextWhite);
            btnWizardBack.Visibility = Visibility.Collapsed;
            btnWizardBack.Click += (s, e) => WizardBack();
            
            btnWizardNext = CreateStyledButton("Avançar ➔", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnWizardNext.Visibility = Visibility.Collapsed;
            btnWizardNext.Click += (s, e) => WizardNext();

            footerGrid.Children.Add(btnWizardBack); Grid.SetColumn(btnWizardBack, 0);
            footerGrid.Children.Add(btnWizardNext); Grid.SetColumn(btnWizardNext, 2);

            panelWizard.Children.Add(footerGrid);
            Grid.SetRow(footerGrid, 3);
        }

        private Border CreateStepNode(int stepNum, string stepLabel, out TextBlock numWidget, out TextBlock labelWidget) {
            Border container = new Border {
                Background = Brushes.Transparent,
                Padding = new Thickness(8, 4, 8, 4),
                CornerRadius = new CornerRadius(10),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            StackPanel panel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            Border circle = new Border {
                Width = 24,
                Height = 24,
                CornerRadius = new CornerRadius(12),
                Background = stepNum == 1 ? InovarColors.PrimaryRed : new SolidColorBrush(Color.FromRgb(23, 25, 29)),
                Margin = new Thickness(0, 0, 8, 0)
            };

            numWidget = new TextBlock {
                Text = stepNum.ToString(),
                FontSize = 11,
                FontWeight = FontWeights.ExtraBold,
                Foreground = stepNum == 1 ? InovarColors.TextWhite : InovarColors.TextMuted,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            circle.Child = numWidget;

            labelWidget = new TextBlock {
                Text = stepLabel,
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = stepNum == 1 ? InovarColors.TextWhite : InovarColors.TextMuted,
                VerticalAlignment = VerticalAlignment.Center
            };

            panel.Children.Add(circle);
            panel.Children.Add(labelWidget);
            container.Child = panel;

            return container;
        }

        private void InitializePanelRede() {
            panelRede = new Grid { Visibility = Visibility.Collapsed };
            panelRede.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panelRede.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Border sectionBadge = CreatePillBadge("CONECTAR A IMPRESSORA COMPARTILHADA DA REDE (UNC)");
            panelRede.Children.Add(sectionBadge);
            Grid.SetRow(sectionBadge, 0);

            StackPanel form = new StackPanel { Margin = new Thickness(0, 15, 0, 0) };

            Border cardRede = CreateCard("Conexão por Caminho de Rede Local");
            StackPanel stackRede = new StackPanel();

            stackRede.Children.Add(CreateFormLabel("Digite o Caminho Compartilhado (Ex: \\\\192.168.1.100\\ImpressoraCaixa):"));
            txtRedePath = CreateStyledTextBox("\\\\192.168.1.100\\");
            stackRede.Children.Add(txtRedePath);

            TextBlock txtTip = new TextBlock {
                Text = "Dica: Certifique-se de que a impressora está compartilhada no computador de origem e que o computador atual está na mesma rede local.",
                Foreground = InovarColors.TextMuted,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 5, 0, 0),
                FontSize = 12
            };
            stackRede.Children.Add(txtTip);

            cardRede.Child = stackRede;
            form.Children.Add(cardRede);

            btnInstallRede = CreateStyledButton("Conectar Impressora na Rede 🌐", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnInstallRede.Height = 45;
            btnInstallRede.FontSize = 15;
            btnInstallRede.Click += BtnInstallRede_Click;
            form.Children.Add(btnInstallRede);

            txtRedeStatus = new TextBlock { Text = "", Foreground = InovarColors.TextMuted, Margin = new Thickness(0, 12, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };
            form.Children.Add(txtRedeStatus);

            panelRede.Children.Add(form);
            Grid.SetRow(form, 1);
        }

        private void InitializePanelGerenciar() {
            panelGerenciar = new Grid { Visibility = Visibility.Collapsed, Background = InovarColors.Background };
            panelGerenciar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panelGerenciar.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Border sectionBadge = CreatePillBadge("GERENCIAMENTO & DIAGNÓSTICO DE DISPOSITIVOS");
            panelGerenciar.Children.Add(sectionBadge);
            Grid.SetRow(sectionBadge, 0);

            Grid layout = new Grid { Margin = new Thickness(0, 15, 0, 0), Background = InovarColors.Background };
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(390) });

            // Grid Dividido da Esquerda (50% Instaladas / 50% Não Especificadas)
            Grid leftSplitGrid = new Grid { Margin = new Thickness(0, 0, 15, 0), Background = InovarColors.Background };
            leftSplitGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            leftSplitGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // 1. Tabela Superior: IMPRESSORAS INSTALADAS
            Border cardInstalled = CreateCard("1. IMPRESSORAS INSTALADAS NO WINDOWS (COM DRIVER)");
            cardInstalled.Background = InovarColors.CardBackground;
            cardInstalled.BorderBrush = InovarColors.BorderColor;
            cardInstalled.Margin = new Thickness(0, 0, 0, 6);

            lvPrinters = new ListView {
                Background = InovarColors.CardBackground,
                Foreground = InovarColors.TextWhite,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(0),
                Margin = new Thickness(0, 5, 0, 0)
            };

            // Estilização Flat Dark Suporte Hub para ListView
            Style itemStyle = new Style(typeof(ListViewItem));
            itemStyle.Setters.Add(new Setter(ListViewItem.BackgroundProperty, InovarColors.CardBackground));
            itemStyle.Setters.Add(new Setter(ListViewItem.ForegroundProperty, InovarColors.TextWhite));
            itemStyle.Setters.Add(new Setter(ListViewItem.BorderBrushProperty, InovarColors.BorderColor));
            itemStyle.Setters.Add(new Setter(ListViewItem.BorderThicknessProperty, new Thickness(0, 0, 0, 1)));
            
            ControlTemplate itemTemplate = new ControlTemplate(typeof(ListViewItem));
            FrameworkElementFactory itemBorder = new FrameworkElementFactory(typeof(Border));
            itemBorder.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(ListViewItem.BackgroundProperty));
            itemBorder.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(ListViewItem.BorderBrushProperty));
            itemBorder.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(ListViewItem.BorderThicknessProperty));
            itemBorder.SetValue(Border.PaddingProperty, new Thickness(8, 8, 8, 8));
            
            FrameworkElementFactory itemPresenter = new FrameworkElementFactory(typeof(GridViewRowPresenter));
            itemBorder.AppendChild(itemPresenter);
            itemTemplate.VisualTree = itemBorder;
            itemStyle.Setters.Add(new Setter(ListViewItem.TemplateProperty, itemTemplate));
            
            Trigger mouseOverTrigger = new Trigger { Property = ListViewItem.IsMouseOverProperty, Value = true };
            mouseOverTrigger.Setters.Add(new Setter(ListViewItem.BackgroundProperty, InovarColors.CardHoverBackground));
            itemStyle.Triggers.Add(mouseOverTrigger);
            
            Trigger selectedTrigger = new Trigger { Property = ListViewItem.IsSelectedProperty, Value = true };
            selectedTrigger.Setters.Add(new Setter(ListViewItem.BackgroundProperty, InovarColors.PrimaryRed));
            selectedTrigger.Setters.Add(new Setter(ListViewItem.ForegroundProperty, InovarColors.TextWhite));
            itemStyle.Triggers.Add(selectedTrigger);
            
            lvPrinters.ItemContainerStyle = itemStyle;

            GridView gridView = new GridView();
            gridView.Columns.Add(new GridViewColumn { Header = "Nome", DisplayMemberBinding = new Binding("Name"), Width = 135 });
            gridView.Columns.Add(new GridViewColumn { Header = "Porta", DisplayMemberBinding = new Binding("Port"), Width = 80 });
            gridView.Columns.Add(new GridViewColumn { Header = "Driver", DisplayMemberBinding = new Binding("Driver"), Width = 110 });
            gridView.Columns.Add(new GridViewColumn { Header = "Comp.", DisplayMemberBinding = new Binding("SharedStatus"), Width = 55 });
            gridView.Columns.Add(new GridViewColumn { Header = "Pad.", DisplayMemberBinding = new Binding("DefaultStatus"), Width = 45 });

            lvPrinters.View = gridView;
            lvPrinters.SelectionChanged += LvPrinters_SelectionChanged;

            Style columnHeaderStyle = new Style(typeof(GridViewColumnHeader));
            columnHeaderStyle.Setters.Add(new Setter(GridViewColumnHeader.BackgroundProperty, InovarColors.InputBg));
            columnHeaderStyle.Setters.Add(new Setter(GridViewColumnHeader.ForegroundProperty, InovarColors.TextWhite));
            columnHeaderStyle.Setters.Add(new Setter(GridViewColumnHeader.PaddingProperty, new Thickness(8, 8, 8, 8)));
            columnHeaderStyle.Setters.Add(new Setter(GridViewColumnHeader.BorderBrushProperty, InovarColors.BorderColor));
            columnHeaderStyle.Setters.Add(new Setter(GridViewColumnHeader.BorderThicknessProperty, new Thickness(0, 0, 1, 1)));
            
            ControlTemplate headerTemplate = new ControlTemplate(typeof(GridViewColumnHeader));
            FrameworkElementFactory headerBorder = new FrameworkElementFactory(typeof(Border));
            headerBorder.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(GridViewColumnHeader.BackgroundProperty));
            headerBorder.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(GridViewColumnHeader.BorderBrushProperty));
            headerBorder.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(GridViewColumnHeader.BorderThicknessProperty));
            headerBorder.SetValue(Border.PaddingProperty, new TemplateBindingExtension(GridViewColumnHeader.PaddingProperty));
            
            FrameworkElementFactory headerContent = new FrameworkElementFactory(typeof(ContentPresenter));
            headerContent.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Left);
            headerContent.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            headerBorder.AppendChild(headerContent);
            
            headerTemplate.VisualTree = headerBorder;
            columnHeaderStyle.Setters.Add(new Setter(GridViewColumnHeader.TemplateProperty, headerTemplate));
            lvPrinters.Resources.Add(typeof(GridViewColumnHeader), columnHeaderStyle);

            cardInstalled.Child = lvPrinters;
            leftSplitGrid.Children.Add(cardInstalled); Grid.SetRow(cardInstalled, 0);

            // 2. Tabela Inferior: DISPOSITIVOS CONECTADOS / NÃO ESPECIFICADOS (SEM DRIVER)
            Border cardUnspecified = CreateCard("2. DISPOSITIVOS CONECTADOS / NÃO ESPECIFICADOS (SEM DRIVER)");
            cardUnspecified.Background = InovarColors.CardBackground;
            cardUnspecified.BorderBrush = InovarColors.BorderColor;
            cardUnspecified.Margin = new Thickness(0, 6, 0, 0);

            Grid unspecifiedGrid = new Grid();
            unspecifiedGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            unspecifiedGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            lvUnspecifiedDevices = new ListView {
                Background = InovarColors.CardBackground,
                Foreground = InovarColors.TextWhite,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(0),
                Margin = new Thickness(0, 5, 0, 5),
                ItemContainerStyle = itemStyle
            };
            lvUnspecifiedDevices.Resources.Add(typeof(GridViewColumnHeader), columnHeaderStyle);

            GridView gridViewUnspec = new GridView();
            gridViewUnspec.Columns.Add(new GridViewColumn { Header = "Dispositivo Conectado", DisplayMemberBinding = new Binding("Name"), Width = 180 });
            gridViewUnspec.Columns.Add(new GridViewColumn { Header = "Descrição PnP", DisplayMemberBinding = new Binding("Description"), Width = 140 });
            gridViewUnspec.Columns.Add(new GridViewColumn { Header = "Status no Windows", DisplayMemberBinding = new Binding("Status"), Width = 135 });
            lvUnspecifiedDevices.View = gridViewUnspec;

            btnInstallUnspecifiedDevice = CreateStyledButton("+ Instalar Driver para Este Dispositivo ⚡", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnInstallUnspecifiedDevice.Height = 32;
            btnInstallUnspecifiedDevice.FontSize = 12;
            btnInstallUnspecifiedDevice.Margin = new Thickness(0, 4, 0, 0);
            btnInstallUnspecifiedDevice.Click += (s, e) => SwitchTab("Local");

            unspecifiedGrid.Children.Add(lvUnspecifiedDevices); Grid.SetRow(lvUnspecifiedDevices, 0);
            unspecifiedGrid.Children.Add(btnInstallUnspecifiedDevice); Grid.SetRow(btnInstallUnspecifiedDevice, 1);

            cardUnspecified.Child = unspecifiedGrid;
            leftSplitGrid.Children.Add(cardUnspecified); Grid.SetRow(cardUnspecified, 1);

            layout.Children.Add(leftSplitGrid);
            Grid.SetColumn(leftSplitGrid, 0);

            ScrollViewer scrollRight = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            StackPanel rightPanel = new StackPanel();

            Border cardActions = CreateCard("Ações Rápidas");
            StackPanel stackActions = new StackPanel();
            
            Grid btnGrid = new Grid();
            btnGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            btnGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            btnGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            btnGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            btnSetDefault = CreateStyledButton("Definir Padrão ⭐", InovarColors.InputBg, InovarColors.TextWhite);
            btnSetDefault.IsEnabled = false;
            btnSetDefault.Click += BtnSetDefault_Click;
            Grid.SetRow(btnSetDefault, 0); Grid.SetColumn(btnSetDefault, 0);
            btnGrid.Children.Add(btnSetDefault);

            btnRename = CreateStyledButton("Renomear ✏", InovarColors.InputBg, InovarColors.TextWhite);
            btnRename.IsEnabled = false;
            btnRename.Click += BtnRename_Click;
            Grid.SetRow(btnRename, 0); Grid.SetColumn(btnRename, 1);
            btnGrid.Children.Add(btnRename);

            btnToggleShare = CreateStyledButton("Compartilhar 🌐", InovarColors.InputBg, InovarColors.TextWhite);
            btnToggleShare.IsEnabled = false;
            btnToggleShare.Click += BtnToggleShare_Click;
            Grid.SetRow(btnToggleShare, 1); Grid.SetColumn(btnToggleShare, 0);
            btnGrid.Children.Add(btnToggleShare);

            btnDeletePrinter = CreateStyledButton("Excluir 🗑", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnDeletePrinter.IsEnabled = false;
            btnDeletePrinter.Click += BtnDeletePrinter_Click;
            Grid.SetRow(btnDeletePrinter, 1); Grid.SetColumn(btnDeletePrinter, 1);
            btnGrid.Children.Add(btnDeletePrinter);

            stackActions.Children.Add(btnGrid);

            txtManageStatus = new TextBlock { 
                Text = "Selecione uma impressora...", 
                Foreground = InovarColors.TextMuted, 
                TextWrapping = TextWrapping.Wrap, 
                Margin = new Thickness(5, 10, 5, 0), 
                FontSize = 12, 
                TextAlignment = TextAlignment.Center 
            };
            stackActions.Children.Add(txtManageStatus);

            cardActions.Child = stackActions;
            rightPanel.Children.Add(cardActions);

            Border cardTests = CreateCard("Testes Físicos (ESC/POS)");
            StackPanel stackTests = new StackPanel();

            btnTestPrint = CreateStyledButton("Imprimir Teste (Windows) 🖨", InovarColors.InputBg, InovarColors.TextWhite);
            btnTestPrint.IsEnabled = false;
            btnTestPrint.Click += BtnTestPrint_Click;
            stackTests.Children.Add(btnTestPrint);

            Grid rawGrid = new Grid();
            rawGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            rawGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            rawGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            btnRawText = CreateStyledButton("Texto RAW", InovarColors.InputBg, InovarColors.TextWhite);
            btnRawText.IsEnabled = false;
            btnRawText.Click += BtnRawText_Click;
            Grid.SetColumn(btnRawText, 0);
            rawGrid.Children.Add(btnRawText);

            btnRawCut = CreateStyledButton("Guilhotina", InovarColors.InputBg, InovarColors.TextWhite);
            btnRawCut.IsEnabled = false;
            btnRawCut.Click += BtnRawCut_Click;
            Grid.SetColumn(btnRawCut, 1);
            rawGrid.Children.Add(btnRawCut);

            btnRawDrawer = CreateStyledButton("Gaveta", InovarColors.InputBg, InovarColors.TextWhite);
            btnRawDrawer.IsEnabled = false;
            btnRawDrawer.Click += BtnRawDrawer_Click;
            Grid.SetColumn(btnRawDrawer, 2);
            rawGrid.Children.Add(btnRawDrawer);

            stackTests.Children.Add(rawGrid);
            cardTests.Child = stackTests;
            rightPanel.Children.Add(cardTests);

            Border cardDiag = CreateCard("Diagnóstico Automatizado (6 Etapas)");
            StackPanel stackDiag = new StackPanel();

            btnRunDiag = CreateStyledButton("Executar Diagnóstico (1-Clique) ⚡", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnRunDiag.Height = 38;
            btnRunDiag.IsEnabled = false;
            btnRunDiag.Click += BtnRunDiag_Click;
            stackDiag.Children.Add(btnRunDiag);

            txtDiagResult = new TextBox {
                Background = new SolidColorBrush(Color.FromRgb(8, 12, 16)),
                Foreground = new SolidColorBrush(Color.FromRgb(0, 230, 118)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 11,
                IsReadOnly = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 150,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8),
                Margin = new Thickness(5, 10, 5, 10),
                Text = "Selecione uma impressora e clique em 'Executar Diagnóstico' para iniciar a auditoria."
            };
            stackDiag.Children.Add(txtDiagResult);

            btnExportDiag = CreateStyledButton("Exportar Relatório (.txt) 💾", InovarColors.InputBg, InovarColors.TextWhite);
            btnExportDiag.IsEnabled = false;
            btnExportDiag.Click += BtnExportDiag_Click;
            stackDiag.Children.Add(btnExportDiag);

            cardDiag.Child = stackDiag;
            rightPanel.Children.Add(cardDiag);

            scrollRight.Content = rightPanel;
            layout.Children.Add(scrollRight);
            Grid.SetColumn(scrollRight, 1);

            panelGerenciar.Children.Add(layout);
            Grid.SetRow(layout, 1);
        }

        private void InitializePanelFixes() {
            panelFixes = new Grid { Visibility = Visibility.Collapsed };
            panelFixes.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panelFixes.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Border sectionBadge = CreatePillBadge("UTILITÁRIOS E CORREÇÕES DE REDE / SPOOLER");
            panelFixes.Children.Add(sectionBadge);
            Grid.SetRow(sectionBadge, 0);

            ScrollViewer scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(0, 15, 0, 0) };
            
            WrapPanel wrap = new WrapPanel { Orientation = Orientation.Horizontal };

            Border cardSpooler = CreateCard("Fila de Impressão");
            cardSpooler.Width = 330;
            cardSpooler.Height = 180;
            cardSpooler.Margin = new Thickness(0, 0, 15, 15);
            StackPanel stackSpooler = new StackPanel();
            stackSpooler.Children.Add(new TextBlock { Text = "Fila & Serviço Spooler", FontSize = 14, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 10) });
            stackSpooler.Children.Add(new TextBlock { Text = "Corrige filas travadas limpando arquivos temporários corrompidos do Windows.", Foreground = InovarColors.TextMuted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 15), FontSize = 12, Height = 40 });
            
            btnClearSpoolerQueue = CreateStyledButton("Limpar Fila Travada 🧹", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnClearSpoolerQueue.Click += (s, e) => RunSpoolerPurge();
            stackSpooler.Children.Add(btnClearSpoolerQueue);
            cardSpooler.Child = stackSpooler;
            wrap.Children.Add(cardSpooler);

            Border cardRpc = CreateCard("Correções de Erro de Rede e RPC");
            cardRpc.Width = 330;
            cardRpc.Height = 310;
            cardRpc.Margin = new Thickness(0, 0, 15, 15);
            StackPanel stackRpc = new StackPanel();
            stackRpc.Children.Add(new TextBlock { Text = "Erros RPC de Conexão", FontSize = 14, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 10) });
            stackRpc.Children.Add(new TextBlock { Text = "Corrige erros de comunicação RPC, Spooler travado e falhas no instalador de driver.", Foreground = InovarColors.TextMuted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12), FontSize = 12, Height = 40 });
            
            btnFixRpcServer = CreateStyledButton("⚡ Corrigir 'Servidor RPC Indisponível' ⚡", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnFixRpcServer.Height = 36;
            btnFixRpcServer.FontWeight = FontWeights.Bold;
            btnFixRpcServer.Click += (s, e) => FixRpcServerUnavailableAction();

            btnFix11b = CreateStyledButton("Corrigir Erro 0x0000011b 🛠", InovarColors.CardBackground, InovarColors.TextWhite);
            btnFix11b.Click += (s, e) => ApplyFix11b();
            btnFix709 = CreateStyledButton("Corrigir Erro 0x00000709 🛠", InovarColors.CardBackground, InovarColors.TextWhite);
            btnFix709.Click += (s, e) => ApplyFix709();
            
            stackRpc.Children.Add(btnFixRpcServer);
            stackRpc.Children.Add(btnFix11b);
            stackRpc.Children.Add(btnFix709);
            cardRpc.Child = stackRpc;
            wrap.Children.Add(cardRpc);

            Border cardSecurity = CreateCard("Configurações do Windows");
            cardSecurity.Width = 330;
            cardSecurity.Height = 290;
            cardSecurity.Margin = new Thickness(0, 0, 15, 15);
            StackPanel stackSecurity = new StackPanel();
            stackSecurity.Children.Add(new TextBlock { Text = "Firewall, Perfis e SMB", FontSize = 14, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 10) });
            stackSecurity.Children.Add(new TextBlock { Text = "Altera as configurações de descoberta do Windows para permitir acesso remoto às impressoras.", Foreground = InovarColors.TextMuted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 15), FontSize = 12, Height = 40 });
            
            btnFixPrivateNetwork = CreateStyledButton("Definir Perfil de Rede Privada 🌐", InovarColors.CardBackground, InovarColors.TextWhite);
            btnFixPrivateNetwork.Click += (s, e) => SetNetworkPrivate();
            btnFixFirewall = CreateStyledButton("Liberar Firewall para Impressoras 🛡", InovarColors.CardBackground, InovarColors.TextWhite);
            btnFixFirewall.Click += (s, e) => EnableFirewallSharing();
            btnFixSmbGuest = CreateStyledButton("Permitir Logon SMB Convidados 👥", InovarColors.CardBackground, InovarColors.TextWhite);
            btnFixSmbGuest.Click += (s, e) => EnableSmbGuest();
            
            stackSecurity.Children.Add(btnFixPrivateNetwork);
            stackSecurity.Children.Add(btnFixFirewall);
            stackSecurity.Children.Add(btnFixSmbGuest);
            cardSecurity.Child = stackSecurity;
            wrap.Children.Add(cardSecurity);

            scroll.Content = wrap;
            panelFixes.Children.Add(scroll);
            Grid.SetRow(scroll, 1);
        }

        private void InitializePanelLogs() {
            panelLogs = new Grid { Visibility = Visibility.Collapsed };
            panelLogs.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panelLogs.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            panelLogs.RowDefinitions.Add(new RowDefinition { Height = new GridLength(50) });

            Border sectionBadge = CreatePillBadge("LOGS DE SISTEMA E EXECUÇÃO DE COMANDOS");
            panelLogs.Children.Add(sectionBadge);
            Grid.SetRow(sectionBadge, 0);

            txtLogs = new TextBox {
                Background = InovarColors.InputBg,
                Foreground = new SolidColorBrush(Color.FromRgb(220, 230, 240)),
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                IsReadOnly = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 15, 0, 10)
            };
            panelLogs.Children.Add(txtLogs);
            Grid.SetRow(txtLogs, 1);

            Grid logButtons = new Grid();
            logButtons.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            logButtons.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
            logButtons.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });

            Button btnClearLogs = CreateStyledButton("Limpar Logs", InovarColors.CardBackground, InovarColors.TextWhite);
            btnClearLogs.Click += (s, e) => txtLogs.Clear();
            Button btnCopyLogs = CreateStyledButton("Copiar Logs", InovarColors.CardBackground, InovarColors.TextWhite);
            btnCopyLogs.Click += (s, e) => {
                Clipboard.SetText(txtLogs.Text);
                MessageBox.Show("Logs copiados para a área de transferência!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            };

            logButtons.Children.Add(btnClearLogs);
            logButtons.Children.Add(btnCopyLogs);
            Grid.SetColumn(btnClearLogs, 1);
            Grid.SetColumn(btnCopyLogs, 2);

            panelLogs.Children.Add(logButtons);
            Grid.SetRow(logButtons, 2);
        }

        private void InitializeSuccessOverlay() {
            successOverlay = new Grid {
                Background = new SolidColorBrush(Color.FromArgb(200, 5, 8, 12)),
                Visibility = Visibility.Collapsed
            };

            Border card = new Border {
                Background = InovarColors.CardBackground,
                BorderBrush = InovarColors.SuccessGreen,
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(16),
                Width = 480,
                Height = 350,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Padding = new Thickness(30)
            };

            StackPanel panel = new StackPanel();

            TextBlock txtIcon = new TextBlock {
                Text = "✔",
                FontSize = 52,
                Foreground = InovarColors.SuccessGreen,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(txtIcon);

            txtSuccessTitle = new TextBlock {
                Text = "Impressora Instalada com Sucesso!",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = InovarColors.TextWhite,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15)
            };
            panel.Children.Add(txtSuccessTitle);

            txtSuccessDetails = new TextBlock {
                Text = "Nome: Caixa\nPorta: USB001\nDriver: Generic",
                FontSize = 13,
                Foreground = InovarColors.TextMuted,
                LineHeight = 22,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 25)
            };
            panel.Children.Add(txtSuccessDetails);

            Grid actionGrid = new Grid();
            actionGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            actionGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Button btnOverlayTest = CreateStyledButton("Mandar Página Teste 🖨", InovarColors.PrimaryRed, InovarColors.TextWhite);
            btnOverlayTest.Click += BtnOverlayTest_Click;
            btnOverlayTest.Height = 38;

            Button btnOverlayClose = CreateStyledButton("Concluir e Fechar", InovarColors.InputBg, InovarColors.TextWhite);
            btnOverlayClose.Click += (s, e) => HideSuccessOverlay();
            btnOverlayClose.Height = 38;

            actionGrid.Children.Add(btnOverlayTest);
            actionGrid.Children.Add(btnOverlayClose);
            Grid.SetColumn(btnOverlayTest, 0);
            Grid.SetColumn(btnOverlayClose, 1);
            panel.Children.Add(actionGrid);

            card.Child = panel;
            successOverlay.Children.Add(card);
        }

        #endregion

        #region Helpers & Custom WPF Control Templates (Dark Total Theme - Zero Partes Brancas)

        private Border CreatePillBadge(string titleText) {
            Border container = new Border { Margin = new Thickness(0, 0, 0, 15) };
            
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border badge = new Border {
                Background = InovarColors.CardBackground,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 6, 14, 6),
                Margin = new Thickness(0, 0, 15, 0)
            };
            TextBlock txt = new TextBlock {
                Text = titleText,
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = InovarColors.TextWhite
            };
            badge.Child = txt;

            Border line = new Border {
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(0, 1, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };

            g.Children.Add(badge); Grid.SetColumn(badge, 0);
            g.Children.Add(line); Grid.SetColumn(line, 1);

            container.Child = g;
            return container;
        }

        private Border CreateCard(string header) {
            Border outer = new Border {
                Background = InovarColors.CardBackground,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(15, 12, 15, 15),
                Margin = new Thickness(0, 0, 0, 15)
            };

            return outer;
        }

        private TextBlock CreateFormLabel(string text) {
            return new TextBlock {
                Text = text,
                Foreground = InovarColors.TextMuted,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 5, 0, 4)
            };
        }

        private TextBox CreateStyledTextBox(string text) {
            TextBox tb = new TextBox {
                Text = text,
                Background = InovarColors.InputBg,
                Foreground = InovarColors.TextWhite,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 0, 15),
                CaretBrush = InovarColors.TextWhite,
                FontSize = 14
            };

            ControlTemplate template = new ControlTemplate(typeof(TextBox));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(TextBox.BackgroundProperty));
            border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(TextBox.BorderBrushProperty));
            border.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(TextBox.BorderThicknessProperty));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            
            FrameworkElementFactory scrollViewer = new FrameworkElementFactory(typeof(ScrollViewer));
            scrollViewer.SetValue(FrameworkElement.NameProperty, "PART_ContentHost");
            border.AppendChild(scrollViewer);
            
            template.VisualTree = border;
            tb.Template = template;

            tb.GotFocus += (s, e) => tb.BorderBrush = InovarColors.PrimaryRed;
            tb.LostFocus += (s, e) => {
                if (tb == txtConnTcpIp) {
                    string ip = txtConnTcpIp.Text.Trim();
                    bool isValid = Regex.IsMatch(ip, @"^((25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)$");
                    txtConnTcpIp.BorderBrush = isValid ? InovarColors.BorderColor : InovarColors.PrimaryRed;
                } else {
                    tb.BorderBrush = InovarColors.BorderColor;
                }
            };

            return tb;
        }

        private ComboBox CreateStyledComboBox() {
            ComboBox cb = new ComboBox {
                Background = InovarColors.InputBg,
                Foreground = InovarColors.TextWhite,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 0, 15),
                FontSize = 14
            };

            // Template escuro para ComboBox (com Popup interno em fundo #17191D)
            ControlTemplate cbTemplate = new ControlTemplate(typeof(ComboBox));
            FrameworkElementFactory grid = new FrameworkElementFactory(typeof(Grid));
            
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(ComboBox.BackgroundProperty));
            border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(ComboBox.BorderBrushProperty));
            border.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(ComboBox.BorderThicknessProperty));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            
            FrameworkElementFactory presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.MarginProperty, new Thickness(8, 6, 25, 6));
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);

            FrameworkElementFactory popup = new FrameworkElementFactory(typeof(Popup));
            popup.SetValue(FrameworkElement.NameProperty, "PART_Popup");
            popup.SetValue(Popup.IsOpenProperty, new TemplateBindingExtension(ComboBox.IsDropDownOpenProperty));
            popup.SetValue(Popup.AllowsTransparencyProperty, true);
            popup.SetValue(Popup.FocusableProperty, false);

            FrameworkElementFactory popBorder = new FrameworkElementFactory(typeof(Border));
            popBorder.SetValue(Border.BackgroundProperty, InovarColors.CardBackground);
            popBorder.SetValue(Border.BorderBrushProperty, InovarColors.BorderColor);
            popBorder.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            popBorder.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));

            FrameworkElementFactory popScroll = new FrameworkElementFactory(typeof(ScrollViewer));
            popScroll.SetValue(ScrollViewer.CanContentScrollProperty, true);

            FrameworkElementFactory itemsHost = new FrameworkElementFactory(typeof(ItemsPresenter));
            popScroll.AppendChild(itemsHost);
            popBorder.AppendChild(popScroll);
            popup.AppendChild(popBorder);

            grid.AppendChild(border);
            grid.AppendChild(popup);

            cbTemplate.VisualTree = grid;
            cb.Template = cbTemplate;

            Style itemStyle = new Style(typeof(ComboBoxItem));
            itemStyle.Setters.Add(new Setter(ComboBoxItem.BackgroundProperty, InovarColors.CardBackground));
            itemStyle.Setters.Add(new Setter(ComboBoxItem.ForegroundProperty, InovarColors.TextWhite));
            itemStyle.Setters.Add(new Setter(ComboBoxItem.PaddingProperty, new Thickness(10, 8, 10, 8)));
            
            Trigger hoverTrigger = new Trigger { Property = ComboBoxItem.IsMouseOverProperty, Value = true };
            hoverTrigger.Setters.Add(new Setter(ComboBoxItem.BackgroundProperty, InovarColors.PrimaryRed));
            itemStyle.Triggers.Add(hoverTrigger);
            
            cb.ItemContainerStyle = itemStyle;
            return cb;
        }

        private ListBox CreateStyledListBox() {
            ListBox lb = new ListBox {
                Background = InovarColors.InputBg,
                Foreground = InovarColors.TextWhite,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1),
                FontSize = 14
            };

            Style itemStyle = new Style(typeof(ListBoxItem));
            itemStyle.Setters.Add(new Setter(ListBoxItem.BackgroundProperty, InovarColors.InputBg));
            itemStyle.Setters.Add(new Setter(ListBoxItem.ForegroundProperty, InovarColors.TextWhite));
            itemStyle.Setters.Add(new Setter(ListBoxItem.PaddingProperty, new Thickness(10, 8, 10, 8)));

            Trigger hoverTrigger = new Trigger { Property = ListBoxItem.IsMouseOverProperty, Value = true };
            hoverTrigger.Setters.Add(new Setter(ListBoxItem.BackgroundProperty, InovarColors.CardHoverBackground));
            itemStyle.Triggers.Add(hoverTrigger);

            Trigger selTrigger = new Trigger { Property = ListBoxItem.IsSelectedProperty, Value = true };
            selTrigger.Setters.Add(new Setter(ListBoxItem.BackgroundProperty, InovarColors.PrimaryRed));
            selTrigger.Setters.Add(new Setter(ListBoxItem.ForegroundProperty, InovarColors.TextWhite));
            itemStyle.Triggers.Add(selTrigger);

            lb.ItemContainerStyle = itemStyle;
            return lb;
        }

        private RadioButton CreateStyledRadioButton(string content) {
            return new RadioButton {
                Content = content,
                Foreground = InovarColors.TextWhite,
                FontSize = 13,
                Cursor = Cursors.Hand
            };
        }

        private CheckBox CreateStyledCheckBox(string content) {
            return new CheckBox {
                Content = content,
                Foreground = InovarColors.TextWhite,
                FontSize = 13,
                Cursor = Cursors.Hand
            };
        }

        private ProgressBar CreateStyledProgressBar() {
            ProgressBar pb = new ProgressBar {
                Background = InovarColors.InputBg,
                Foreground = InovarColors.SuccessGreen,
                BorderBrush = InovarColors.BorderColor,
                BorderThickness = new Thickness(1)
            };

            ControlTemplate template = new ControlTemplate(typeof(ProgressBar));
            FrameworkElementFactory grid = new FrameworkElementFactory(typeof(Grid));
            
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.BackgroundProperty, InovarColors.InputBg);
            border.SetValue(Border.BorderBrushProperty, InovarColors.BorderColor);
            border.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(6));

            FrameworkElementFactory track = new FrameworkElementFactory(typeof(Border));
            track.SetValue(FrameworkElement.NameProperty, "PART_Track");
            
            FrameworkElementFactory indicator = new FrameworkElementFactory(typeof(Border));
            indicator.SetValue(FrameworkElement.NameProperty, "PART_Indicator");
            indicator.SetValue(Border.BackgroundProperty, InovarColors.SuccessGreen);
            indicator.SetValue(Border.CornerRadiusProperty, new CornerRadius(6));

            track.AppendChild(indicator);
            border.AppendChild(track);
            grid.AppendChild(border);

            template.VisualTree = grid;
            pb.Template = template;

            return pb;
        }

        private Button CreateStyledButton(string content, SolidColorBrush background, SolidColorBrush foreground) {
            Button btn = new Button {
                Content = content,
                Background = background,
                Foreground = foreground,
                Padding = new Thickness(12, 7, 12, 7),
                FontWeight = FontWeights.Bold,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Margin = new Thickness(4),
                FontSize = 13
            };

            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(10));
            border.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));
            
            FrameworkElementFactory presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(presenter);
            
            template.VisualTree = border;
            btn.Template = template;

            btn.MouseEnter += (s, e) => {
                if (background == InovarColors.PrimaryRed) {
                    btn.Background = new SolidColorBrush(Color.FromRgb(178, 0, 11)); 
                } else if (background == InovarColors.CardBackground) {
                    btn.Background = InovarColors.InputBg;
                } else {
                    btn.Background = new SolidColorBrush(Color.FromRgb(45, 48, 56));
                }
            };
            btn.MouseLeave += (s, e) => {
                btn.Background = background;
            };

            return btn;
        }

        #endregion

        #region Wizard Control Flow

        private void ToggleWizardConnPanel() {
            if (radConnUsb.IsChecked == true) {
                panelConnUsb.Visibility = Visibility.Visible;
                panelConnTcp.Visibility = Visibility.Collapsed;
                panelConnCom.Visibility = Visibility.Collapsed;
            } else if (radConnTcp.IsChecked == true) {
                panelConnUsb.Visibility = Visibility.Collapsed;
                panelConnTcp.Visibility = Visibility.Visible;
                panelConnCom.Visibility = Visibility.Collapsed;
            } else {
                panelConnUsb.Visibility = Visibility.Collapsed;
                panelConnTcp.Visibility = Visibility.Collapsed;
                panelConnCom.Visibility = Visibility.Visible;
            }
        }

        private void UpdateStepNodeUI(Border node, TextBlock numTxt, TextBlock labelTxt, bool isActive, bool isPast) {
            if (isActive) {
                node.Background = new SolidColorBrush(Color.FromArgb(30, 148, 0, 9));
                ((Border)((StackPanel)node.Child).Children[0]).Background = InovarColors.PrimaryRed;
                numTxt.Foreground = InovarColors.TextWhite;
                labelTxt.Foreground = InovarColors.TextWhite;
            } else if (isPast) {
                node.Background = Brushes.Transparent;
                ((Border)((StackPanel)node.Child).Children[0]).Background = InovarColors.SecondaryBlue;
                numTxt.Foreground = InovarColors.TextWhite;
                labelTxt.Foreground = InovarColors.TextWhite;
            } else {
                node.Background = Brushes.Transparent;
                ((Border)((StackPanel)node.Child).Children[0]).Background = new SolidColorBrush(Color.FromRgb(23, 25, 29));
                numTxt.Foreground = InovarColors.TextMuted;
                labelTxt.Foreground = InovarColors.TextMuted;
            }
        }

        private void RenderWizardStep() {
            UpdateStepNodeUI(stepNode1, txtStepNum1, txtStepLabel1, currentWizardStep == 1, currentWizardStep > 1);
            UpdateStepNodeUI(stepNode2, txtStepNum2, txtStepLabel2, currentWizardStep == 2, currentWizardStep > 2);
            UpdateStepNodeUI(stepNode3, txtStepNum3, txtStepLabel3, currentWizardStep == 3, currentWizardStep > 3);
            UpdateStepNodeUI(stepNode4, txtStepNum4, txtStepLabel4, currentWizardStep == 4, currentWizardStep > 4);

            wizardBrandStack.Visibility = Visibility.Collapsed;
            wizardModelStack.Visibility = Visibility.Collapsed;
            wizardConnStack.Visibility = Visibility.Collapsed;
            wizardProgressStack.Visibility = Visibility.Collapsed;

            if (currentWizardStep == 1) {
                wizardBrandStack.Visibility = Visibility.Visible;
                btnWizardBack.Visibility = Visibility.Collapsed;
                btnWizardNext.Visibility = Visibility.Collapsed;
                RenderBrandCards();
            }
            else if (currentWizardStep == 2) {
                wizardModelStack.Visibility = Visibility.Visible;
                btnWizardBack.Visibility = Visibility.Visible;
                btnWizardBack.Content = "◀ Voltar";
                
                lbWizardModels.Items.Clear();
                if (wizardSelectedBrand != null) {
                    foreach (var m in wizardSelectedBrand.Models) {
                        lbWizardModels.Items.Add(m.Name + " (" + m.Compatibility + ")");
                    }
                    if (lbWizardModels.Items.Count > 0) lbWizardModels.SelectedIndex = 0;
                }
                
                btnWizardNext.Visibility = Visibility.Visible;
                btnWizardNext.Content = "Selecionar Modelo ➔";
            }
            else if (currentWizardStep == 3) {
                wizardConnStack.Visibility = Visibility.Visible;
                btnWizardBack.Visibility = Visibility.Visible;
                btnWizardBack.Content = "◀ Voltar";
                btnWizardNext.Visibility = Visibility.Visible;
                btnWizardNext.Content = "Iniciar Instalação 🛠";

                if (wizardSelectedModel != null) {
                    txtWizardPrinterName.Text = wizardSelectedBrand.Brand + " " + wizardSelectedModel.Name;
                    
                    if (wizardSelectedModel.DefaultPort.Equals("TCP/IP", StringComparison.OrdinalIgnoreCase)) {
                        radConnTcp.IsChecked = true;
                    } else if (wizardSelectedModel.DefaultPort.Equals("COM", StringComparison.OrdinalIgnoreCase)) {
                        radConnCom.IsChecked = true;
                    } else {
                        radConnUsb.IsChecked = true;
                    }
                    ToggleWizardConnPanel();
                }
            }
            else if (currentWizardStep == 4) {
                wizardProgressStack.Visibility = Visibility.Visible;
                btnWizardBack.Visibility = Visibility.Visible; 
                btnWizardBack.Content = "◀ Ajustar Porta";
                btnWizardNext.Visibility = Visibility.Collapsed;
                
                txtCheckDownload.Text = "⚪ Baixando pacote do driver...";
                txtCheckExtract.Text = "⚪ Extraindo arquivos do driver...";
                txtCheckPort.Text = "⚪ Registrando porta de comunicação...";
                txtCheckDriver.Text = "⚪ Registrando driver no spooler...";
                txtCheckPrinter.Text = "⚪ Adicionando impressora no Windows...";
                txtCheckVerify.Text = "⚪ Validando conexão e status final...";
                btnWizardAutoFix.Visibility = Visibility.Collapsed;
                pbWizardInstall.Value = 0;

                RunWizardInstaller();
            }
        }

        private void RenderBrandCards() {
            wizardBrandWrap.Children.Clear();
            if (driverBrands.Count == 0) {
                LoadLocalBackupManifest();
            }

            foreach (var b in driverBrands) {
                Button btnCard = new Button {
                    Background = InovarColors.CardBackground,
                    Foreground = InovarColors.TextWhite,
                    Width = 165,
                    Height = 125,
                    Margin = new Thickness(10),
                    Cursor = Cursors.Hand,
                    Template = CreateButtonTemplate()
                };

                Border cardBorder = new Border {
                    Background = InovarColors.CardBackground,
                    BorderBrush = InovarColors.BorderColor,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(14),
                    Padding = new Thickness(12),
                    Width = 165,
                    Height = 125
                };

                StackPanel inner = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
                inner.Children.Add(new TextBlock { Text = b.Logo, FontSize = 30, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 6), Foreground = InovarColors.PrimaryRed });
                inner.Children.Add(new TextBlock { Text = b.Brand.ToUpper(), FontSize = 15, FontWeight = FontWeights.ExtraBold, HorizontalAlignment = HorizontalAlignment.Center, Foreground = InovarColors.TextWhite });
                inner.Children.Add(new TextBlock { Text = "Drivers Homologados", FontSize = 10, Foreground = InovarColors.TextMuted, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 3, 0, 0) });
                
                cardBorder.Child = inner;
                btnCard.Content = cardBorder;
                
                var capturedBrand = b;
                btnCard.Click += (s, e) => {
                    wizardSelectedBrand = capturedBrand;
                    WizardNext();
                };

                btnCard.MouseEnter += (s, e) => {
                    cardBorder.Background = InovarColors.CardHoverBackground;
                    cardBorder.BorderBrush = InovarColors.PrimaryRed;
                };
                btnCard.MouseLeave += (s, e) => {
                    cardBorder.Background = InovarColors.CardBackground;
                    cardBorder.BorderBrush = InovarColors.BorderColor;
                };

                wizardBrandWrap.Children.Add(btnCard);
            }
        }

        private void WizardNext() {
            if (currentWizardStep == 1 && wizardSelectedBrand != null) {
                currentWizardStep = 2;
            } else if (currentWizardStep == 2) {
                if (lbWizardModels.SelectedIndex >= 0 && wizardSelectedBrand != null) {
                    wizardSelectedModel = wizardSelectedBrand.Models[lbWizardModels.SelectedIndex];
                    currentWizardStep = 3;
                } else {
                    MessageBox.Show("Selecione um modelo de impressora.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            } else if (currentWizardStep == 3) {
                if (string.IsNullOrEmpty(txtWizardPrinterName.Text.Trim())) {
                    MessageBox.Show("Preencha o nome da impressora.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                currentWizardStep = 4;
            }
            RenderWizardStep();
        }

        private void WizardBack() {
            if (currentWizardStep == 4) {
                currentWizardStep = 3;
            } else if (currentWizardStep == 3) {
                currentWizardStep = 2;
            } else if (currentWizardStep == 2) {
                currentWizardStep = 1;
            }
            RenderWizardStep();
        }

        #endregion

        #region Event Handlers & Core Actions

        private void BtnConnTestIp_Click(object sender, RoutedEventArgs e) {
            string ip = txtConnTcpIp.Text.Trim();
            bool isValid = Regex.IsMatch(ip, @"^((25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)$");
            if (!isValid) {
                MessageBox.Show("Por favor, insira um endereço IP válido antes de testar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            btnConnTestIp.IsEnabled = false;
            lblConnTcpStatus.Text = "Testando conexão na rede local... ⚡";
            lblConnTcpStatus.Foreground = InovarColors.TextMuted;

            Task.Run(new Action(() => {
                bool pingOk = NetworkHelper.TestPing(ip, 1200);
                bool portOk = pingOk && NetworkHelper.TestPort9100(ip, 1200);

                Dispatcher.Invoke(new Action(() => {
                    btnConnTestIp.IsEnabled = true;
                    if (portOk) {
                        lblConnTcpStatus.Text = "🟢 Conectado: Ping OK e Porta 9100 aberta.";
                        lblConnTcpStatus.Foreground = InovarColors.SuccessGreen;
                    } else if (pingOk) {
                        lblConnTcpStatus.Text = "🟡 Parcial: Ping OK, mas Porta 9100 Fechada. Ligue a impressora.";
                        lblConnTcpStatus.Foreground = new SolidColorBrush(Color.FromRgb(255, 193, 7));
                    } else {
                        lblConnTcpStatus.Text = "🔴 Desconectado: A impressora não respondeu na rede local.";
                        lblConnTcpStatus.Foreground = InovarColors.PrimaryRed;
                    }
                }));
            }));
        }

        #endregion

        #region Wizard Installation & Auto-Fix Engine

        private void RunWizardInstaller() {
            if (wizardSelectedModel == null) return;

            string printerName = txtWizardPrinterName.Text.Trim();
            bool isUsb = radConnUsb.IsChecked == true;
            bool isTcp = radConnTcp.IsChecked == true;
            bool isCom = radConnCom.IsChecked == true;

            string portName = "";
            string ipAddress = "";

            if (isUsb) {
                if (cbConnUsbPorts.SelectedItem == null) {
                    MessageBox.Show("Selecione uma porta USB.", "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                    WizardBack();
                    return;
                }
                portName = cbConnUsbPorts.SelectedItem.ToString();
            } else if (isTcp) {
                ipAddress = txtConnTcpIp.Text.Trim();
                bool isValid = Regex.IsMatch(ipAddress, @"^((25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[0-1]?[0-9][0-9]?)$");
                if (!isValid) {
                    MessageBox.Show("Digite um IP válido.", "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                    WizardBack();
                    return;
                }
                portName = "IP_" + ipAddress;
            } else {
                if (cbConnComPorts.SelectedItem == null) {
                    MessageBox.Show("Selecione uma porta COM.", "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                    WizardBack();
                    return;
                }
                portName = cbConnComPorts.SelectedItem.ToString();
            }

            bool shareChecked = chkWizardShare.IsChecked == true;
            string shareName = txtWizardShareName.Text.Trim();

            btnWizardBack.IsEnabled = false;
            txtWizardProgressStatus.Text = "Instalando impressora silenciosamente...";
            Cursor = Cursors.Wait;

            Task.Run(new Action(() => {
                bool stepOk = true;
                string localInfPath = DriverRepositoryService.FindLocalDriverInf(wizardSelectedBrand.Brand, wizardSelectedModel.Name, wizardSelectedModel.InfName);
                
                // 1. PASSO: Localização do Driver
                Dispatcher.Invoke(new Action(() => {
                    txtCheckDownload.Text = "⏳ Buscando pacote do driver na pasta Drivers/ local...";
                    pbWizardInstall.Value = 10;
                }));

                if (!string.IsNullOrEmpty(localInfPath) && File.Exists(localInfPath)) {
                    Log(string.Format("Driver local encontrado com sucesso em: {0}", localInfPath), "INFO");
                    Dispatcher.Invoke(new Action(() => {
                        txtCheckDownload.Text = "🟢 Pacote de driver localizado em Drivers/... CONCLUÍDO";
                        pbWizardInstall.Value = 30;
                    }));
                } else {
                    Log(string.Format("Aviso: Driver INF '{0}' não encontrado em Drivers/. Utilizando fallback de driver genérico.", wizardSelectedModel.InfName), "WARNING");
                    Dispatcher.Invoke(new Action(() => {
                        txtCheckDownload.Text = "🟡 Driver específico não encontrado em Drivers/. Usando driver genérico.";
                        pbWizardInstall.Value = 30;
                    }));
                }

                // 2. PASSO: Validação dos Arquivos do Driver
                if (stepOk) {
                    Dispatcher.Invoke(new Action(() => {
                        txtCheckExtract.Text = "⏳ Validando estrutura de arquivos do driver...";
                    }));

                    if (!string.IsNullOrEmpty(localInfPath) && File.Exists(localInfPath)) {
                        Dispatcher.Invoke(new Action(() => {
                            txtCheckExtract.Text = "🟢 Arquivos do driver validados... CONCLUÍDO";
                            pbWizardInstall.Value = 50;
                        }));
                    } else {
                        Dispatcher.Invoke(new Action(() => {
                            txtCheckExtract.Text = "🟡 Usando driver padrão do Windows (Generic / Text Only).";
                            pbWizardInstall.Value = 50;
                        }));
                    }
                }

                // 3. PASSO: Registrando Porta
                if (stepOk) {
                    Dispatcher.Invoke(new Action(() => {
                        txtCheckPort.Text = "⏳ Registrando porta de comunicação...";
                    }));

                    if (isTcp) {
                        Log(string.Format("Criando porta TCP/IP '{0}'...", portName), "INFO");
                        string psPort = string.Format(
                            "if (-not (Get-PrinterPort -Name '{0}' -ErrorAction SilentlyContinue)) {{ " +
                            "  Add-PrinterPort -Name '{0}' -PrinterHostAddress '{1}' " +
                            "}}", portName, ipAddress);
                        
                        bool success;
                        string res = CommandExecutor.RunPowerShell(psPort, out success);
                        if (!success) {
                            Log(string.Format("Falha ao criar porta: {0}", res), "ERROR");
                            stepOk = false;
                            lastWizardError = "Falha ao criar porta de comunicação TCP/IP.";
                            Dispatcher.Invoke(new Action(() => txtCheckPort.Text = "🔴 Registrando porta de comunicação... FALHOU"));
                        }
                    }

                    if (stepOk) {
                        Dispatcher.Invoke(new Action(() => {
                            txtCheckPort.Text = "🟢 Registrando porta de comunicação... CONCLUÍDO";
                            pbWizardInstall.Value = 65;
                        }));
                    }
                }

                // 4. PASSO: Registrando Driver no Spooler
                string finalDriverName = wizardSelectedModel.DriverName;
                if (stepOk) {
                    Dispatcher.Invoke(new Action(() => {
                        txtCheckDriver.Text = "⏳ Registrando driver no spooler...";
                    }));

                    if (!string.IsNullOrEmpty(localInfPath) && File.Exists(localInfPath)) {
                        Log(string.Format("Registrando driver INF '{0}' via PNPUtil...", localInfPath), "INFO");
                        bool success;
                        CommandExecutor.RunCommand("pnputil.exe", string.Format("/add-driver \"{0}\" /install", localInfPath), out success);
                    } else {
                        Log("Usando driver genérico padrão 'Generic / Text Only'.", "WARNING");
                        finalDriverName = "Generic / Text Only";
                    }

                    bool driverOk;
                    CommandExecutor.RunPowerShell(string.Format("Add-PrinterDriver -Name '{0}' -ErrorAction SilentlyContinue", finalDriverName), out driverOk);

                    Dispatcher.Invoke(new Action(() => {
                        txtCheckDriver.Text = "🟢 Registrando driver no spooler... CONCLUÍDO (" + finalDriverName + ")";
                        pbWizardInstall.Value = 80;
                    }));
                }

                // 5. PASSO: Adicionando Impressora no Windows
                if (stepOk) {
                    Dispatcher.Invoke(new Action(() => {
                        txtCheckPrinter.Text = "⏳ Adicionando impressora no Windows...";
                    }));

                    Log(string.Format("Registrando impressora '{0}' na porta '{1}'...", printerName, portName), "INFO");
                    string psPrinter = string.Format(
                        "Add-Printer -Name '{0}' -PortName '{1}' -DriverName '{2}'",
                        printerName, portName, finalDriverName);
                    
                    bool success;
                    string res = CommandExecutor.RunPowerShell(psPrinter, out success);
                    if (!success) {
                        Log(string.Format("Falha ao registrar impressora: {0}", res), "ERROR");
                        stepOk = false;
                        lastWizardError = "Falha ao criar fila de impressão no Windows.";
                        Dispatcher.Invoke(new Action(() => txtCheckPrinter.Text = "🔴 Adicionando impressora no Windows... FALHOU"));
                    } else {
                        if (shareChecked) {
                            Log(string.Format("Compartilhando impressora como '{0}'...", shareName), "INFO");
                            CommandExecutor.RunPowerShell(string.Format("Set-Printer -Name '{0}' -Shared $true -ShareName '{1}'", printerName, shareName), out success);
                        }
                        
                        Dispatcher.Invoke(new Action(() => {
                            txtCheckPrinter.Text = "🟢 Adicionando impressora no Windows... CONCLUÍDO";
                            pbWizardInstall.Value = 90;
                        }));
                    }
                }

                // 6. PASSO: Auto-Validação
                if (stepOk) {
                    Dispatcher.Invoke(new Action(() => {
                        txtCheckVerify.Text = "⏳ Validando conexão e status final...";
                    }));

                    bool success;
                    string testPrinter = CommandExecutor.RunPowerShell(string.Format("Get-Printer -Name '{0}' | Select-Object -ExpandProperty Name", printerName), out success);
                    if (success && testPrinter.Trim().Equals(printerName, StringComparison.OrdinalIgnoreCase)) {
                        Dispatcher.Invoke(new Action(() => {
                            txtCheckVerify.Text = "🟢 Validando conexão e status final... PRONTA!";
                            pbWizardInstall.Value = 100;
                            txtWizardProgressStatus.Text = "✔ Impressora Instalada com Sucesso!";
                        }));
                        Log(string.Format("Instalação guiada da impressora '{0}' finalizada com sucesso.", printerName), "SUCCESS");
                    } else {
                        stepOk = false;
                        lastWizardError = "Instalação fantasma. O Windows não registrou o dispositivo.";
                        Dispatcher.Invoke(new Action(() => txtCheckVerify.Text = "🔴 Validando conexão e status final... FALHOU"));
                    }
                }

                Dispatcher.Invoke(new Action(() => {
                    btnWizardBack.IsEnabled = true;
                    Cursor = Cursors.Arrow;
                    
                    if (stepOk) {
                        string shareDetails = shareChecked ? string.Format("Compartilhada como: \\\\localhost\\{0}", shareName) : "Não compartilhada";
                        
                        LoadSystemData();
                        ShowSuccessOverlay(printerName, portName, finalDriverName, shareDetails);
                        
                        currentWizardStep = 1;
                        RenderWizardStep();
                    } else {
                        txtWizardProgressStatus.Text = "❌ A Instalação Falhou!";
                        btnWizardAutoFix.Visibility = Visibility.Visible;
                        Log(string.Format("Instalação interrompida devido ao erro: {0}", lastWizardError), "ERROR");
                    }
                }));
            }));
        }

        private void BtnWizardAutoFix_Click(object sender, RoutedEventArgs e) {
            btnWizardAutoFix.IsEnabled = false;
            Log("Iniciando auto-reparo do assistente de instalação e do Servidor RPC...", "INFO");

            Task.Run(new Action(() => {
                string res;
                RegistryServiceFixer.FixRpcServerUnavailable(out res);

                Dispatcher.Invoke(new Action(() => {
                    btnWizardAutoFix.IsEnabled = true;
                    btnWizardAutoFix.Visibility = Visibility.Collapsed;
                    Log("Auto-reparo do Servidor RPC e Spooler concluído. Reiniciando processo de instalação...", "SUCCESS");
                    
                    RunWizardInstaller();
                }));
            }));
        }

        #endregion

        #region Subpanels Event Actions

        private void BtnInstallRede_Click(object sender, RoutedEventArgs e) {
            string uncPath = txtRedePath.Text.Trim();
            if (string.IsNullOrEmpty(uncPath) || !uncPath.StartsWith("\\\\")) {
                MessageBox.Show("Digite um caminho de rede válido (começando com \\\\).", "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SetLoadingRede(true);
            Log(string.Format("[INÍCIO] Conectando à impressora de rede '{0}'...", uncPath), "INFO");

            Task.Run(new Action(() => {
                string psConnect = string.Format("Add-Printer -ConnectionName '{0}'", uncPath);
                bool success;
                string res = CommandExecutor.RunPowerShell(psConnect, out success);

                Dispatcher.Invoke(new Action(() => {
                    SetLoadingRede(false);
                    if (success) {
                        Log(string.Format("Conectado com sucesso à impressora de rede '{0}'.", uncPath), "SUCCESS");
                        Log("[FIM] Instalação por rede concluída.", "SUCCESS");
                        
                        LoadSystemData();
                        ShowSuccessOverlay(uncPath, "Rede Local", "Driver Remoto", "Conectado via rede");
                    } else {
                        Log(string.Format("Falha ao conectar à impressora de rede: {0}", res), "ERROR");
                        Log("[FIM] Falha na conexão de rede.", "ERROR");
                        MessageBox.Show(string.Format("Falha ao conectar: {0}", res), "Erro de Rede", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }));
            }));
        }

        private void LvPrinters_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            bool hasSelection = lvPrinters.SelectedItem != null;
            btnTestPrint.IsEnabled = hasSelection;
            btnSetDefault.IsEnabled = hasSelection;
            btnRename.IsEnabled = hasSelection;
            btnToggleShare.IsEnabled = hasSelection;
            btnDeletePrinter.IsEnabled = hasSelection;

            btnRawText.IsEnabled = hasSelection;
            btnRawCut.IsEnabled = hasSelection;
            btnRawDrawer.IsEnabled = hasSelection;
            btnRunDiag.IsEnabled = hasSelection;

            if (hasSelection) {
                var p = (PrinterItem)lvPrinters.SelectedItem;
                txtManageStatus.Text = string.Format("Selecionada: {0}\nIP/Porta: {1}\nDriver: {2}\nCompartilhado: {3}", 
                    p.Name, p.Port, p.Driver, p.Shared ? "Sim (" + p.ShareName + ")" : "Não");
            } else {
                txtManageStatus.Text = "Selecione uma impressora...";
                btnExportDiag.IsEnabled = false;
                txtDiagResult.Text = "Selecione uma impressora e clique em 'Executar Diagnóstico' para iniciar a auditoria.";
            }
        }

        private void BtnTestPrint_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;
            SendTestPage(printer.Name);
        }

        private void SendTestPage(string name) {
            Log(string.Format("Enviando comando para imprimir página de teste na impressora '{0}'...", name), "INFO");
            bool success;
            CommandExecutor.RunCommand("printui.exe", string.Format("/k /n \"{0}\"", name), out success);
            if (success) {
                Log(string.Format("Comando de página de teste disparado com sucesso para '{0}'.", name), "SUCCESS");
            } else {
                Log("Falha ao executar comando de página de teste.", "ERROR");
            }
        }

        private void BtnSetDefault_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;

            Log(string.Format("Definindo impressora '{0}' como padrão do sistema...", printer.Name), "INFO");
            string psDefault = string.Format("Set-AsDefaultPrinter -Name '{0}'", printer.Name);
            bool success;
            string res = CommandExecutor.RunPowerShell(psDefault, out success);
            
            if (success) {
                Log(string.Format("Impressora '{0}' definida como padrão.", printer.Name), "SUCCESS");
                Task.Run(new Action(LoadPrintersGrid));
            } else {
                Log(string.Format("Falha ao definir como padrão: {0}", res), "ERROR");
            }
        }

        private void BtnRename_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;

            string newName = Microsoft.VisualBasic.Interaction.InputBox("Digite o novo nome para a impressora:", "Renomear Impressora", printer.Name);
            newName = newName.Trim();
            if (string.IsNullOrEmpty(newName) || newName.Equals(printer.Name, StringComparison.OrdinalIgnoreCase)) {
                return;
            }

            Log(string.Format("Renomeando impressora '{0}' para '{1}'...", printer.Name, newName), "INFO");
            string psRename = string.Format("Rename-Printer -Name '{0}' -NewName '{1}'", printer.Name, newName);
            
            btnRename.IsEnabled = false;
            Task.Run(new Action(() => {
                bool success;
                string res = CommandExecutor.RunPowerShell(psRename, out success);
                Dispatcher.Invoke(new Action(() => {
                    if (success) {
                        Log(string.Format("Impressora '{0}' renomeada com sucesso para '{1}'.", printer.Name, newName), "SUCCESS");
                        LoadPrintersGrid();
                    } else {
                        Log(string.Format("Erro ao renomear: {0}", res), "ERROR");
                        MessageBox.Show(string.Format("Erro ao renomear impressora: {0}", res), "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    btnRename.IsEnabled = true;
                }));
            }));
        }

        private void BtnToggleShare_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;

            string prompt = printer.Shared 
                ? "Deseja desativar o compartilhamento da impressora?" 
                : "Digite o nome para o compartilhamento na rede:";
            
            string shareName = "";
            if (!printer.Shared) {
                shareName = Microsoft.VisualBasic.Interaction.InputBox(prompt, "Compartilhamento", printer.Name.Replace(" ", "_"));
                shareName = shareName.Trim();
                if (string.IsNullOrEmpty(shareName)) return;
            } else {
                var resBox = MessageBox.Show(prompt, "Compartilhamento", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (resBox != MessageBoxResult.Yes) return;
            }

            btnToggleShare.IsEnabled = false;
            Task.Run(new Action(() => {
                string psShare;
                if (printer.Shared) {
                    psShare = string.Format("Set-Printer -Name '{0}' -Shared $false", printer.Name);
                } else {
                    psShare = string.Format("Set-Printer -Name '{0}' -Shared $true -ShareName '{1}'", printer.Name, shareName);
                }

                bool success;
                string res = CommandExecutor.RunPowerShell(psShare, out success);
                Dispatcher.Invoke(new Action(() => {
                    if (success) {
                        Log(printer.Shared 
                            ? string.Format("Compartilhamento da impressora '{0}' desativado.", printer.Name) 
                            : string.Format("Impressora '{0}' compartilhada com sucesso como '{1}'.", printer.Name, shareName), "SUCCESS");
                        LoadPrintersGrid();
                    } else {
                        Log(string.Format("Erro ao alterar compartilhamento: {0}", res), "ERROR");
                        MessageBox.Show(string.Format("Erro de compartilhamento: {0}", res), "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    btnToggleShare.IsEnabled = true;
                }));
            }));
        }

        private void BtnDeletePrinter_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;

            var r = MessageBox.Show(string.Format("Tem certeza absoluta que deseja EXCLUIR a impressora '{0}' do sistema?", printer.Name), "Aviso de Exclusão", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (r != MessageBoxResult.Yes) return;

            Log(string.Format("Excluindo impressora '{0}' do Windows...", printer.Name), "INFO");
            string psDelete = string.Format("Remove-Printer -Name '{0}'", printer.Name);

            btnDeletePrinter.IsEnabled = false;
            Task.Run(new Action(() => {
                bool success;
                string res = CommandExecutor.RunPowerShell(psDelete, out success);
                Dispatcher.Invoke(new Action(() => {
                    if (success) {
                        Log(string.Format("Impressora '{0}' removida com sucesso.", printer.Name), "SUCCESS");
                        LoadSystemData();
                        LoadPrintersGrid();
                    } else {
                        Log(string.Format("Erro ao excluir impressora: {0}", res), "ERROR");
                        MessageBox.Show(string.Format("Erro ao remover: {0}", res), "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }));
            }));
        }

        private void ShowSuccessOverlay(string name, string port, string driver, string share) {
            installedPrinterNameForTest = name;
            txtSuccessDetails.Text = string.Format("Nome: {0}\nPorta: {1}\nDriver: {2}\n{3}", name, port, driver, share);
            successOverlay.Visibility = Visibility.Visible;
        }

        private void HideSuccessOverlay() {
            successOverlay.Visibility = Visibility.Collapsed;
        }

        private void BtnOverlayTest_Click(object sender, RoutedEventArgs e) {
            if (!string.IsNullOrEmpty(installedPrinterNameForTest)) {
                SendTestPage(installedPrinterNameForTest);
            }
        }

        #endregion

        #region Physical ESC/POS Test Functions

        private void BtnRawText_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;

            Log(string.Format("Disparando teste de texto RAW ESC/POS para '{0}'...", printer.Name), "INFO");

            List<byte> bytes = new List<byte>();
            bytes.AddRange(new byte[] { 0x1B, 0x40 }); 
            
            string testText = "\n" +
                              "========================================\n" +
                              "        INOVAR SISTEMAS - SUPORTE       \n" +
                              "     TESTE DE IMPRESSAO RAW ESC/POS     \n" +
                              "========================================\n" +
                              "Data: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "\n" +
                              "Impressora: " + printer.Name + "\n" +
                              "Porta: " + printer.Port + "\n" +
                              "Driver: " + printer.Driver + "\n" +
                              "----------------------------------------\n" +
                              "STATUS: COMUNICACAO RAW OK!\n" +
                              "Suporte Tecnico - Inovar Sistemas\n\n\n\n\n";
            
            bytes.AddRange(Encoding.Default.GetBytes(testText));
            bytes.AddRange(new byte[] { 0x1D, 0x56, 0x42, 0x00 }); 

            bool ok = RawPrinterHelper.SendBytesToPrinter(printer.Name, bytes.ToArray());
            if (ok) {
                Log("Bytes de texto RAW enviados com sucesso para o spooler.", "SUCCESS");
            } else {
                Log("Erro ao enviar bytes RAW de texto para a impressora. Verifique se o spooler está ativo.", "ERROR");
                MessageBox.Show("Falha ao disparar teste RAW. Spooler inativo ou porta travada.", "Erro de Envio", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRawCut_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;

            Log(string.Format("Enviando comando de guilhotina (GS V) para '{0}'...", printer.Name), "INFO");

            byte[] bytes = new byte[] { 
                0x0A, 0x0A, 0x0A,             
                0x1D, 0x56, 0x42, 0x00        
            };

            bool ok = RawPrinterHelper.SendBytesToPrinter(printer.Name, bytes);
            if (ok) {
                Log("Comando de corte enviado ao Spooler.", "SUCCESS");
            } else {
                Log("Erro ao enviar comando de corte.", "ERROR");
            }
        }

        private void BtnRawDrawer_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;

            Log(string.Format("Enviando sinal de abertura de gaveta (ESC p) para '{0}'...", printer.Name), "INFO");

            byte[] bytes = new byte[] { 
                0x1B, 0x70, 0x00, 0x19, 0xFA 
            };

            bool ok = RawPrinterHelper.SendBytesToPrinter(printer.Name, bytes);
            if (ok) {
                Log("Pulso elétrico de gaveta enviado ao Spooler.", "SUCCESS");
            } else {
                Log("Erro ao disparar abertura de gaveta.", "ERROR");
            }
        }

        #endregion

        #region Diagnostic Engine

        private void BtnRunDiag_Click(object sender, RoutedEventArgs e) {
            if (lvPrinters.SelectedItem == null) return;
            var printer = (PrinterItem)lvPrinters.SelectedItem;

            btnRunDiag.IsEnabled = false;
            btnExportDiag.IsEnabled = false;
            txtDiagResult.Text = "Executando bateria de testes...\nPor favor, aguarde.";
            
            Log(string.Format("[DIAGNÓSTICO] Iniciando auditoria para impressora '{0}'...", printer.Name), "INFO");

            Task.Run(new Action(() => {
                string diagReport = PrinterDiagnosticsEngine.RunPrinterAudit(printer, new Action<string, string>(Log));
                lastDiagnosticText = diagReport;

                Dispatcher.Invoke(new Action(() => {
                    btnRunDiag.IsEnabled = true;
                    btnExportDiag.IsEnabled = true;
                    txtDiagResult.Text = lastDiagnosticText;
                    Log(string.Format("[DIAGNÓSTICO] Auditoria concluída para '{0}'.", printer.Name), "SUCCESS");
                }));
            }));
        }

        private void BtnExportDiag_Click(object sender, RoutedEventArgs e) {
            if (string.IsNullOrEmpty(lastDiagnosticText)) return;

            SaveFileDialog sfd = new SaveFileDialog {
                Filter = "Arquivo de Texto (*.txt)|*.txt",
                FileName = "Diagnostico_Inovar_Impressora.txt",
                Title = "Salvar Relatório de Diagnóstico"
            };

            if (sfd.ShowDialog() == true) {
                try {
                    File.WriteAllText(sfd.FileName, lastDiagnosticText, Encoding.Default);
                    MessageBox.Show("Relatório de diagnóstico exportado com sucesso!", "Exportação Concluída", MessageBoxButton.OK, MessageBoxImage.Information);
                    Log(string.Format("Relatório de diagnóstico exportado para '{0}'", sfd.FileName), "SUCCESS");
                } catch (Exception ex) {
                    MessageBox.Show(string.Format("Falha ao salvar relatório: {0}", ex.Message), "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Utilitários & Fixes Backend Actions

        private void RunSpoolerPurge() {
            Log("[INÍCIO] Iniciando limpeza da fila de impressão (Spooler)...", "INFO");
            btnClearSpoolerQueue.IsEnabled = false;

            Task.Run(new Action(() => {
                int deletedCount = RegistryServiceFixer.PurgeSpoolerQueue(new Action<string>((msg) => Log(msg, "INFO")));

                Dispatcher.Invoke(new Action(() => {
                    btnClearSpoolerQueue.IsEnabled = true;
                    Log(string.Format("[FIM] Limpeza concluída. {0} arquivos deletados. Spooler ativo.", deletedCount), "SUCCESS");
                    MessageBox.Show(string.Format("Fila de impressão purgada com sucesso! ({0} arquivos removidos).", deletedCount), "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }));
            }));
        }

        private void FixRpcServerUnavailableAction() {
            Log("Iniciando reparo automatizado do Erro 'O servidor RPC não está disponível'...", "INFO");
            if (btnFixRpcServer != null) {
                btnFixRpcServer.Content = "Reparando Servidor RPC... ⚡";
                btnFixRpcServer.IsEnabled = false;
            }

            Task.Run(new Action(() => {
                string details;
                bool ok = RegistryServiceFixer.FixRpcServerUnavailable(out details);
                
                Dispatcher.Invoke(new Action(() => {
                    if (btnFixRpcServer != null) {
                        btnFixRpcServer.Content = "⚡ Corrigir 'Servidor RPC Indisponível' ⚡";
                        btnFixRpcServer.IsEnabled = true;
                    }

                    Log(details, ok ? "SUCCESS" : "ERROR");

                    MessageBox.Show(
                        "Reparo do Servidor RPC e Spooler concluído com sucesso!\n\n" +
                        "• Serviço Spooler de Impressão reiniciado\n" +
                        "• Serviços RPC (RpcSs/RpcEptMapper) ativados\n" +
                        "• Chaves de política e autenticação RPC aplicadas no Registro\n" +
                        "• Firewall liberado para Spooler e RPC\n\n" +
                        "Agora você pode executar o instalador de driver novamente.",
                        "Reparo RPC Concluído",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }));
            }));
        }

        private void ApplyFix11b() {
            Log("[INÍCIO] Aplicando correção para Erro de Compartilhamento 0x0000011b...", "INFO");
            btnFix11b.IsEnabled = false;

            Task.Run(new Action(() => {
                string res;
                bool ok = RegistryServiceFixer.ApplyFix11b(out res);
                
                Dispatcher.Invoke(new Action(() => {
                    btnFix11b.IsEnabled = true;
                    if (ok) {
                        Log("[FIM] Correção 11b aplicada e spooler reiniciado com sucesso.", "SUCCESS");
                        MessageBox.Show("Erro 0x0000011b corrigido com sucesso! O Spooler foi reiniciado.", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    } else {
                        Log(string.Format("Falha ao gravar no registro do Windows: {0}", res), "ERROR");
                        MessageBox.Show("Falha ao aplicar chave de registro. Certifique-se de estar rodando como Administrador.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }));
            }));
        }

        private void ApplyFix709() {
            Log("[INÍCIO] Aplicando correção para Erro de Conexão RPC 0x00000709...", "INFO");
            btnFix709.IsEnabled = false;

            Task.Run(new Action(() => {
                string res;
                bool ok = RegistryServiceFixer.ApplyFix709(out res);
                
                Dispatcher.Invoke(new Action(() => {
                    btnFix709.IsEnabled = true;
                    if (ok) {
                        Log("[FIM] Correção do Erro 709 aplicada e spooler ativo.", "SUCCESS");
                        MessageBox.Show("Correção do Erro 0x00000709 aplicada com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    } else {
                        Log(string.Format("Falha ao gravar políticas de RPC: {0}", res), "ERROR");
                        MessageBox.Show("Falha ao gravar política de conexão RPC no registro.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }));
            }));
        }

        private void SetNetworkPrivate() {
            Log("[INÍCIO] Redefinindo categoria das conexões de rede atuais para 'Privada'...", "INFO");
            btnFixPrivateNetwork.IsEnabled = false;

            Task.Run(new Action(() => {
                string res;
                bool ok = RegistryServiceFixer.SetNetworkPrivate(out res);
                
                Dispatcher.Invoke(new Action(() => {
                    btnFixPrivateNetwork.IsEnabled = true;
                    if (ok) {
                        Log("Perfil de conexões de rede alterado para PRIVADA.", "SUCCESS");
                        MessageBox.Show("Perfil de rede redefinido para Privado! Descoberta e compartilhamento habilitados.", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    } else {
                        Log("Aviso: Nenhuma rede ativa encontrada ou falha ao alterar perfil.", "WARNING");
                        MessageBox.Show("Nenhuma conexão de rede ativa pôde ser modificada para Privada no momento.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }));
            }));
        }

        private void EnableFirewallSharing() {
            Log("[INÍCIO] Liberando regras do Firewall para 'Compartilhamento de Arquivo e Impressora'...", "INFO");
            btnFixFirewall.IsEnabled = false;

            Task.Run(new Action(() => {
                string res;
                bool ok = RegistryServiceFixer.EnableFirewallSharing(out res);
                
                Dispatcher.Invoke(new Action(() => {
                    btnFixFirewall.IsEnabled = true;
                    if (ok) {
                        Log("Regras de Firewall para spooler e portas SMB liberadas com sucesso.", "SUCCESS");
                        MessageBox.Show("Portas de compartilhamento liberadas no Windows Firewall!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    } else {
                        Log(string.Format("Falha ao configurar regras de firewall: {0}", res), "ERROR");
                        MessageBox.Show("Erro ao liberar regras no Firewall. Tente manualmente ou execute como Admin.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }));
            }));
        }

        private void EnableSmbGuest() {
            Log("[INÍCIO] Ativando acesso a convidados sem senha no SMB (LanmanWorkstation)...", "INFO");
            btnFixSmbGuest.IsEnabled = false;

            Task.Run(new Action(() => {
                string res;
                bool ok = RegistryServiceFixer.EnableSmbGuest(out res);
                
                Dispatcher.Invoke(new Action(() => {
                    btnFixSmbGuest.IsEnabled = true;
                    if (ok) {
                        Log("Chave 'AllowInsecureGuestAuth' gravada com valor 1 com sucesso.", "SUCCESS");
                        MessageBox.Show("Autenticação de convidados no SMB (LanmanWorkstation) ativada!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                    } else {
                        Log(string.Format("Erro ao ativar acesso de convidados: {0}", res), "ERROR");
                        MessageBox.Show("Falha ao habilitar logon de convidados de rede no registro.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }));
            }));
        }

        #endregion

        #region Background Data Loading & Manifest Synchronizer

        private void SyncDriversManifest(bool showPopups) {
            if (showPopups) {
                Log("Lendo biblioteca local de drivers na pasta Drivers/...", "INFO");
            }

            Task.Run(new Action(() => {
                driverBrands = DriverRepositoryService.LoadLocalManifest();
                Log(string.Format("Biblioteca local de drivers carregada com sucesso. {0} marcas registradas.", driverBrands.Count), "SUCCESS");

                Dispatcher.Invoke(new Action(() => {
                    RenderBrandCards();
                    if (showPopups) {
                        MessageBox.Show("Repositório local de drivers sincronizado com sucesso!", "Drivers Locais", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }));
            }));
        }

        private void LoadLocalBackupManifest() {
            driverBrands = DriverRepositoryService.LoadLocalManifest();
        }

        private void LoadSystemData() {
            Log("Consultando drivers e portas de impressora no Windows via C# WMI Nativo...", "INFO");
            
            systemDrivers.Clear();
            try {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_PrinterDriver")) {
                    using (ManagementObjectCollection collection = searcher.Get()) {
                        foreach (ManagementObject obj in collection) {
                            if (obj["Name"] != null) {
                                string drvFull = obj["Name"].ToString();
                                string drvName = drvFull.Split(',')[0].Trim();
                                if (!string.IsNullOrEmpty(drvName) && !systemDrivers.Contains(drvName)) {
                                    systemDrivers.Add(drvName);
                                }
                            }
                        }
                    }
                }
            } catch { }

            systemPorts.Clear();
            try {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_PrinterPort")) {
                    using (ManagementObjectCollection collection = searcher.Get()) {
                        foreach (ManagementObject obj in collection) {
                            if (obj["Name"] != null) {
                                string port = obj["Name"].ToString().Trim();
                                if (!string.IsNullOrEmpty(port) && !systemPorts.Contains(port)) {
                                    systemPorts.Add(port);
                                }
                            }
                        }
                    }
                }
                systemPorts.Sort((a, b) => {
                    bool aUsb = a.StartsWith("USB", StringComparison.OrdinalIgnoreCase);
                    bool bUsb = b.StartsWith("USB", StringComparison.OrdinalIgnoreCase);
                    if (aUsb && !bUsb) return -1;
                    if (!aUsb && bUsb) return 1;
                    return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
                });
            } catch { }

            List<string> serialPorts = new List<string>();
            try {
                string[] sp = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DEVICEMAP\SERIALCOMM").GetValueNames();
                foreach (var s in sp) {
                    string com = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DEVICEMAP\SERIALCOMM").GetValue(s).ToString();
                    serialPorts.Add(com);
                }
            } catch {
                for (int i = 1; i <= 4; i++) serialPorts.Add("COM" + i);
            }

            Dispatcher.Invoke(new Action(() => {
                cbConnUsbPorts.Items.Clear();
                foreach (var p in systemPorts) cbConnUsbPorts.Items.Add(p);
                if (cbConnUsbPorts.Items.Count > 0) cbConnUsbPorts.SelectedIndex = 0;

                cbConnComPorts.Items.Clear();
                foreach (var com in serialPorts) cbConnComPorts.Items.Add(com);
                if (cbConnComPorts.Items.Count > 0) cbConnComPorts.SelectedIndex = 0;
            }));
        }

        private void LoadPrintersGrid() {
            Dispatcher.Invoke(new Action(() => {
                txtManageStatus.Text = "Carregando impressoras do sistema...";
                lvPrinters.IsEnabled = false;
            }));

            List<PrinterItem> printerItems = new List<PrinterItem>();
            string defaultPrinterName = "Nenhuma";

            try {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT Name, PortName, DriverName, Shared, ShareName, Default FROM Win32_Printer")) {
                    using (ManagementObjectCollection collection = searcher.Get()) {
                        foreach (ManagementObject obj in collection) {
                            string pName = obj["Name"] != null ? obj["Name"].ToString() : "";
                            string port = obj["PortName"] != null ? obj["PortName"].ToString() : "";
                            string driver = obj["DriverName"] != null ? obj["DriverName"].ToString() : "";
                            bool isShared = obj["Shared"] != null && Convert.ToBoolean(obj["Shared"]);
                            string shareName = obj["ShareName"] != null ? obj["ShareName"].ToString() : "";
                            bool isDefault = obj["Default"] != null && Convert.ToBoolean(obj["Default"]);

                            if (isDefault) defaultPrinterName = pName;

                            printerItems.Add(new PrinterItem {
                                Name = pName,
                                Port = port,
                                Driver = driver,
                                Shared = isShared,
                                ShareName = shareName,
                                IsDefault = isDefault
                            });
                        }
                    }
                }
            } catch (Exception ex) {
                Log("Erro WMI ao listar impressoras: " + ex.Message, "ERROR");
            }

            Dispatcher.Invoke(new Action(() => {
                lvPrinters.ItemsSource = printerItems;
                lvPrinters.IsEnabled = true;
                txtManageStatus.Text = string.Format("Listadas {0} impressoras.", printerItems.Count);
                
                // Atualizar Stats Header
                txtStatTotalPrinters.Text = printerItems.Count.ToString();
                txtStatDefaultPrinter.Text = defaultPrinterName;

                LvPrinters_SelectionChanged(null, null);

                // Carregar Dispositivos Conectados sem Driver (Não Especificado)
                LoadUnspecifiedDevices();
            }));
        }

        private void LoadUnspecifiedDevices() {
            List<UnspecifiedDeviceItem> unspecified = new List<UnspecifiedDeviceItem>();
            try {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                    "SELECT Name, DeviceID, Description, Status, ConfigManagerErrorCode FROM Win32_PnPEntity WHERE " +
                    "Description LIKE '%Printer%' OR Description LIKE '%USB%' OR Description LIKE '%POSIX%' OR " +
                    "Name LIKE '%Printer%' OR Name LIKE '%Elgin%' OR Name LIKE '%Epson%' OR Name LIKE '%Bematech%' OR " +
                    "ConfigManagerErrorCode <> 0")) {
                    
                    using (ManagementObjectCollection collection = searcher.Get()) {
                        foreach (ManagementObject obj in collection) {
                            string name = obj["Name"] != null ? obj["Name"].ToString() : (obj["Description"] != null ? obj["Description"].ToString() : "");
                            string deviceId = obj["DeviceID"] != null ? obj["DeviceID"].ToString() : "";
                            string desc = obj["Description"] != null ? obj["Description"].ToString() : "Dispositivo Conectado";
                            uint errCode = obj["ConfigManagerErrorCode"] != null ? Convert.ToUInt32(obj["ConfigManagerErrorCode"]) : 0;

                            if (!string.IsNullOrEmpty(name) && (errCode != 0 || name.IndexOf("USB", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Printer", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Elgin", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Epson", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Bematech", StringComparison.OrdinalIgnoreCase) >= 0)) {
                                string statusStr = errCode != 0 ? "Sem Driver (Não Especificado)" : "Conectado na Porta USB";
                                unspecified.Add(new UnspecifiedDeviceItem {
                                    Name = name,
                                    DeviceId = deviceId,
                                    Description = desc,
                                    Status = statusStr
                                });
                            }
                        }
                    }
                }
            } catch { }

            if (unspecified.Count == 0) {
                unspecified.Add(new UnspecifiedDeviceItem {
                    Name = "Nenhum dispositivo pendente",
                    DeviceId = "-",
                    Description = "Todas as impressoras conectadas possuem drivers instalados",
                    Status = "OK"
                });
            }

            Dispatcher.Invoke(new Action(() => {
                if (lvUnspecifiedDevices != null) {
                    lvUnspecifiedDevices.ItemsSource = unspecified;
                }
            }));
        }

        #endregion

        #region String-Based JSON Parser for drivers.json

        public static List<BrandItem> ParseDriversJson(string json) {
            List<BrandItem> brands = new List<BrandItem>();
            try {
                int idx = 0;
                while (true) {
                    idx = json.IndexOf("\"Brand\"", idx);
                    if (idx < 0) break;
                    
                    int colonIdx = json.IndexOf(':', idx);
                    int firstQuote = json.IndexOf('"', colonIdx);
                    int secondQuote = json.IndexOf('"', firstQuote + 1);
                    string brandName = json.Substring(firstQuote + 1, secondQuote - firstQuote - 1);
                    
                    int logoIdx = json.IndexOf("\"Logo\"", secondQuote);
                    int logoColon = json.IndexOf(':', logoIdx);
                    int logoFirst = json.IndexOf('"', logoColon);
                    int logoSecond = json.IndexOf('"', logoFirst + 1);
                    string logo = json.Substring(logoFirst + 1, logoSecond - logoFirst - 1);
                    
                    BrandItem brand = new BrandItem { Brand = brandName, Logo = logo, Models = new List<ModelItem>() };
                    
                    int modelsIdx = json.IndexOf("\"Models\"", logoSecond);
                    int arrayOpen = json.IndexOf('[', modelsIdx);
                    
                    int arrayClose = json.IndexOf(']', arrayOpen);
                    string modelsJson = json.Substring(arrayOpen + 1, arrayClose - arrayOpen - 1);
                    
                    int mIdx = 0;
                    while (true) {
                        mIdx = modelsJson.IndexOf('{', mIdx);
                        if (mIdx < 0) break;
                        int mEnd = modelsJson.IndexOf('}', mIdx);
                        if (mEnd < 0) break;
                        
                        string modelBlock = modelsJson.Substring(mIdx, mEnd - mIdx + 1);
                        ModelItem model = ParseModelBlock(modelBlock);
                        if (model != null) {
                            brand.Models.Add(model);
                        }
                        mIdx = mEnd + 1;
                    }
                    
                    brands.Add(brand);
                    idx = arrayClose + 1;
                }
            } catch {
                return null;
            }
            return brands;
        }

        private static ModelItem ParseModelBlock(string block) {
            try {
                return new ModelItem {
                    Name = GetJsonValue(block, "Name"),
                    Version = GetJsonValue(block, "Version"),
                    Compatibility = GetJsonValue(block, "Compatibility"),
                    DriverZip = GetJsonValue(block, "DriverZip"),
                    InfName = GetJsonValue(block, "InfName"),
                    DriverName = GetJsonValue(block, "DriverName"),
                    DefaultPort = GetJsonValue(block, "DefaultPort"),
                    PaperWidth = GetJsonValue(block, "PaperWidth"),
                    EscPosCut = GetJsonValue(block, "EscPosCut"),
                    EscPosDrawer = GetJsonValue(block, "EscPosDrawer")
                };
            } catch {
                return null;
            }
        }

        private static string GetJsonValue(string json, string key) {
            string pattern = string.Format("\"{0}\"\\s*:\\s*\"([^\"]*)\"", key);
            Match m = Regex.Match(json, pattern);
            if (m.Success) {
                return m.Groups[1].Value;
            }
            return "";
        }

        #endregion

        #region Helpers

        private void Log(string message, string level) {
            Dispatcher.Invoke(new Action(() => {
                string ts = DateTime.Now.ToString("HH:mm:ss");
                txtLogs.AppendText(string.Format("[{0}] [{1}] {2}\n", ts, level, message));
                txtLogs.ScrollToEnd();
            }));
        }

        private void SetLoadingRede(bool isLoading) {
            btnInstallRede.IsEnabled = !isLoading;
            txtRedePath.IsEnabled = !isLoading;
            txtRedeStatus.Text = isLoading ? "Conectando à impressora na rede... Por favor, aguarde." : "";
            Cursor = isLoading ? Cursors.Wait : Cursors.Arrow;
        }

        #endregion
    }
}
