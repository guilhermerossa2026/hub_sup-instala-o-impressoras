using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PrinterInstallerHubSetup {
    public class Program {
        [STAThread]
        public static void Main() {
            Application app = new Application();
            SetupWindow window = new SetupWindow();
            app.Run(window);
        }
    }

    public class SetupWindow : Window {
        private Grid mainContainer;
        private Image logoImage;
        private TextBlock txtTitle;
        private TextBlock txtSubtitle;
        private TextBlock txtStatus;
        private ProgressBar progressBar;
        private Button btnAction;
        private Button btnClose;
        private bool isInstalling = false;
        private bool isCompleted = false;

        public SetupWindow() {
            this.Title = "Instalador - Hub de Impressoras Inovar";
            this.Width = 620;
            this.Height = 440;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.Background = Brushes.Transparent;
            this.ResizeMode = ResizeMode.NoResize;

            InitializeUI();
        }

        private void InitializeUI() {
            // Main Outer Card (Glassmorphism Dark Theme)
            Border outerBorder = new Border {
                CornerRadius = new CornerRadius(16),
                Background = new SolidColorBrush(Color.FromRgb(15, 17, 23)), // Dark Navy #0F1117
                BorderBrush = new SolidColorBrush(Color.FromRgb(148, 0, 9)),  // Inovar Red #940009
                BorderThickness = new Thickness(1.5),
                Effect = new System.Windows.Media.Effects.DropShadowEffect {
                    Color = Color.FromRgb(0, 0, 0),
                    BlurRadius = 25,
                    ShadowDepth = 6,
                    Opacity = 0.6
                }
            };
            this.Content = outerBorder;

            mainContainer = new Grid();
            mainContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });  // Title Bar
            mainContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(140) }); // Logo & Header
            mainContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Main Content
            mainContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(70) });  // Footer Actions

            outerBorder.Child = mainContainer;

            // 1. Custom Title Bar
            Grid titleBar = new Grid { Background = Brushes.Transparent };
            titleBar.MouseLeftButtonDown += (s, e) => { if (e.LeftButton == MouseButtonState.Pressed) this.DragMove(); };

            TextBlock txtBarTitle = new TextBlock {
                Text = "INOVAR SISTEMAS — ASSISTENTE DE INSTALAÇÃO",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(140, 150, 175)),
                Margin = new Thickness(20, 12, 0, 0)
            };
            titleBar.Children.Add(txtBarTitle);

            btnClose = new Button {
                Content = "✕",
                Width = 32,
                Height = 32,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0),
                Background = Brushes.Transparent,
                Foreground = new SolidColorBrush(Color.FromRgb(180, 185, 200)),
                BorderThickness = new Thickness(0),
                FontSize = 14,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();
            titleBar.Children.Add(btnClose);

            mainContainer.Children.Add(titleBar);
            Grid.SetRow(titleBar, 0);

            // 2. Logo & Header Area
            StackPanel headerPanel = new StackPanel {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            logoImage = new Image {
                Width = 72,
                Height = 72,
                Margin = new Thickness(0, 0, 0, 10)
            };
            LoadEmbeddedLogo();

            txtTitle = new TextBlock {
                Text = "Central de Impressoras Inovar",
                FontSize = 22,
                FontWeight = FontWeights.ExtraBold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            txtSubtitle = new TextBlock {
                Text = "Implantação e Gerenciamento de Impressoras Térmicas e de Rede",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(160, 170, 195)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 0)
            };

            headerPanel.Children.Add(logoImage);
            headerPanel.Children.Add(txtTitle);
            headerPanel.Children.Add(txtSubtitle);

            mainContainer.Children.Add(headerPanel);
            Grid.SetRow(headerPanel, 1);

            // 3. Body Content / Progress Area
            StackPanel bodyPanel = new StackPanel {
                Margin = new Thickness(40, 10, 40, 10),
                VerticalAlignment = VerticalAlignment.Center
            };

            txtStatus = new TextBlock {
                Text = "Clique em 'Instalar Agora' para iniciar a implantação na máquina do cliente.",
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(210, 215, 230)),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15)
            };

            progressBar = new ProgressBar {
                Height = 10,
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Background = new SolidColorBrush(Color.FromRgb(25, 30, 42)),
                Foreground = new SolidColorBrush(Color.FromRgb(148, 0, 9)),
                BorderThickness = new Thickness(0),
                Visibility = Visibility.Collapsed
            };

            bodyPanel.Children.Add(txtStatus);
            bodyPanel.Children.Add(progressBar);

            mainContainer.Children.Add(bodyPanel);
            Grid.SetRow(bodyPanel, 2);

            // 4. Footer Action Buttons
            Border footerBorder = new Border {
                BorderBrush = new SolidColorBrush(Color.FromRgb(30, 35, 48)),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(25, 12, 25, 12)
            };

            Grid footerGrid = new Grid();

            btnAction = new Button {
                Content = "🚀 INSTALAR AGORA",
                Height = 44,
                Padding = new Thickness(30, 0, 30, 0),
                HorizontalAlignment = HorizontalAlignment.Center,
                Background = new SolidColorBrush(Color.FromRgb(148, 0, 9)), // Crimson Red #940009
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 13,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0)
            };

            // Rounded corners on button via Style template
            Style btnStyle = new Style(typeof(Button));
            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            borderFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));

            FrameworkElementFactory contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            contentFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            borderFactory.AppendChild(contentFactory);
            template.VisualTree = borderFactory;
            btnStyle.Setters.Add(new Setter(Button.TemplateProperty, template));
            btnAction.Style = btnStyle;

            btnAction.Click += BtnAction_Click;
            footerGrid.Children.Add(btnAction);

            footerBorder.Child = footerGrid;
            mainContainer.Children.Add(footerBorder);
            Grid.SetRow(footerBorder, 3);
        }

        private void LoadEmbeddedLogo() {
            try {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream("Logo.png")) {
                    if (stream != null) {
                        BitmapImage bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.StreamSource = stream;
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.EndInit();
                        logoImage.Source = bmp;
                    }
                }
            } catch { }
        }

        private async void BtnAction_Click(object sender, RoutedEventArgs e) {
            if (isCompleted) {
                // Executar o app instalado e fechar o instalador
                string exePath = @"C:\Inovar\PrinterInstallerHub\PrinterInstallerHub.exe";
                if (File.Exists(exePath)) {
                    System.Diagnostics.Process.Start(exePath);
                }
                this.Close();
                return;
            }

            if (isInstalling) return;

            isInstalling = true;
            btnAction.IsEnabled = false;
            btnAction.Content = "INSTALANDO...";
            progressBar.Visibility = Visibility.Visible;

            await Task.Run(() => PerformInstallation());
        }

        private void PerformInstallation() {
            try {
                UpdateProgress(10, "Criando diretório de instalação C:\\Inovar\\PrinterInstallerHub...");
                string targetDir = @"C:\Inovar\PrinterInstallerHub";
                if (!Directory.Exists(targetDir)) {
                    Directory.CreateDirectory(targetDir);
                }

                UpdateProgress(30, "Extraindo arquivos da Central de Impressoras e Drivers...");
                Assembly asm = Assembly.GetExecutingAssembly();
                string zipPath = Path.Combine(Path.GetTempPath(), "inovar_payload_" + Guid.NewGuid().ToString("N") + ".zip");

                using (Stream resStream = asm.GetManifestResourceStream("InstallerPayload.zip")) {
                    if (resStream != null) {
                        using (FileStream fs = new FileStream(zipPath, FileMode.Create, FileAccess.Write)) {
                            resStream.CopyTo(fs);
                        }
                    } else {
                        throw new Exception("Recurso de instalação não encontrado no executável.");
                    }
                }

                UpdateProgress(60, "Descompactando arquivos e configurando drivers...");
                // Extrair zip para targetDir
                using (var archive = System.IO.Compression.ZipFile.OpenRead(zipPath)) {
                    foreach (var entry in archive.Entries) {
                        string fullPath = Path.Combine(targetDir, entry.FullName);
                        if (string.IsNullOrEmpty(entry.Name)) {
                            Directory.CreateDirectory(fullPath);
                        } else {
                            string dir = Path.GetDirectoryName(fullPath);
                            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                            entry.ExtractToFile(fullPath, true);
                        }
                    }
                }

                // Salvar o icone app_icon.ico no diretório de destino
                string icoPath = Path.Combine(targetDir, "app_icon.ico");
                using (Stream icoStream = asm.GetManifestResourceStream("AppIcon.ico")) {
                    if (icoStream != null) {
                        using (FileStream fs = new FileStream(icoPath, FileMode.Create, FileAccess.Write)) {
                            icoStream.CopyTo(fs);
                        }
                    }
                }

                UpdateProgress(85, "Criando atalhos no Menu Iniciar e Área de Trabalho com o ícone oficial...");
                CreateShortcuts(targetDir, icoPath);

                // Limpar temporário
                try { File.Delete(zipPath); } catch { }

                UpdateProgress(100, "Instalação concluída com sucesso!");

                Dispatcher.Invoke(new Action(() => {
                    isInstalling = false;
                    isCompleted = true;
                    txtTitle.Text = "Instalação Concluída!";
                    txtStatus.Text = "O Hub de Impressoras Inovar foi instalado com sucesso em C:\\Inovar\\PrinterInstallerHub.\nUm atalho com o ícone oficial foi criado na sua Área de Trabalho.";
                    btnAction.IsEnabled = true;
                    btnAction.Content = "✨ ABRIR HUB DE IMPRESSORAS";
                    btnAction.Background = new SolidColorBrush(Color.FromRgb(0, 168, 107)); // Emerald Green
                }));

            } catch (Exception ex) {
                Dispatcher.Invoke(new Action(() => {
                    isInstalling = false;
                    txtStatus.Text = "Ocorreu um erro durante a instalação:\n" + ex.Message;
                    btnAction.IsEnabled = true;
                    btnAction.Content = "TENTAR NOVAMENTE";
                }));
            }
        }

        private void UpdateProgress(int percent, string message) {
            Dispatcher.Invoke(new Action(() => {
                progressBar.Value = percent;
                txtStatus.Text = message;
            }));
            System.Threading.Thread.Sleep(300);
        }

        private void CreateShortcuts(string targetDir, string icoPath) {
            try {
                string exePath = Path.Combine(targetDir, "PrinterInstallerHub.exe");

                // Atalho na Área de Trabalho
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string desktopLnk = Path.Combine(desktopPath, "Hub de Impressoras Inovar.lnk");
                CreateShortcutFile(desktopLnk, exePath, targetDir, icoPath);

                // Atalho no Menu Iniciar
                string startMenuPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs", "Inovar Sistemas");
                if (!Directory.Exists(startMenuPath)) Directory.CreateDirectory(startMenuPath);
                string startLnk = Path.Combine(startMenuPath, "Hub de Impressoras Inovar.lnk");
                CreateShortcutFile(startLnk, exePath, targetDir, icoPath);

                // Atalho do Desinstalador no Menu Iniciar
                string uninstallerExe = Path.Combine(targetDir, "Desinstalador_PrinterInstallerHub.exe");
                if (File.Exists(uninstallerExe)) {
                    string uninstallerLnk = Path.Combine(startMenuPath, "Desinstalar Hub de Impressoras Inovar.lnk");
                    CreateShortcutFile(uninstallerLnk, uninstallerExe, targetDir, icoPath);
                }

                // Adicionar na Inicialização do Windows (Startup folder)
                string startupFolder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                string startupLnk = Path.Combine(startupFolder, "Hub de Impressoras Inovar.lnk");
                CreateShortcutFile(startupLnk, exePath, targetDir, icoPath);

            } catch { }
        }

        private void CreateShortcutFile(string lnkPath, string targetExe, string workDir, string iconPath) {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(shellType);
            dynamic shortcut = shell.CreateShortcut(lnkPath);
            shortcut.TargetPath = targetExe;
            shortcut.WorkingDirectory = workDir;
            shortcut.Description = "Hub de Instalação e Gerenciamento de Impressoras - Inovar Sistemas";
            if (File.Exists(iconPath)) {
                shortcut.IconLocation = iconPath + ",0";
            }
            shortcut.Save();
        }
    }
}
