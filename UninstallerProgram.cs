using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PrinterInstallerHubUninstaller {
    public class Program {
        [STAThread]
        public static void Main() {
            Application app = new Application();
            UninstallWindow window = new UninstallWindow();
            app.Run(window);
        }
    }

    public class UninstallWindow : Window {
        private Grid mainContainer;
        private Image logoImage;
        private TextBlock txtTitle;
        private TextBlock txtSubtitle;
        private TextBlock txtStatus;
        private ProgressBar progressBar;
        private Button btnUninstall;
        private Button btnCancel;
        private Button btnClose;
        private bool isUninstalling = false;
        private bool isCompleted = false;

        public UninstallWindow() {
            this.Title = "Desinstalador - Hub de Impressoras Inovar";
            this.Width = 600;
            this.Height = 420;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.Background = Brushes.Transparent;
            this.ResizeMode = ResizeMode.NoResize;

            InitializeUI();
        }

        private void InitializeUI() {
            Border outerBorder = new Border {
                CornerRadius = new CornerRadius(16),
                Background = new SolidColorBrush(Color.FromRgb(15, 17, 23)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(148, 0, 9)),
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
            mainContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });
            mainContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(130) });
            mainContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            mainContainer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(70) });

            outerBorder.Child = mainContainer;

            // 1. Title Bar
            Grid titleBar = new Grid { Background = Brushes.Transparent };
            titleBar.MouseLeftButtonDown += (s, e) => { if (e.LeftButton == MouseButtonState.Pressed) this.DragMove(); };

            TextBlock txtBarTitle = new TextBlock {
                Text = "INOVAR SISTEMAS — ASSISTENTE DE DESINSTALAÇÃO",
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

            // 2. Header / Logo
            StackPanel headerPanel = new StackPanel {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            logoImage = new Image {
                Width = 64,
                Height = 64,
                Margin = new Thickness(0, 0, 0, 10)
            };
            LoadEmbeddedLogo();

            txtTitle = new TextBlock {
                Text = "Desinstalar Hub de Impressoras",
                FontSize = 20,
                FontWeight = FontWeights.ExtraBold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            txtSubtitle = new TextBlock {
                Text = "Remoção de componentes e atalhos do sistema",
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

            // 3. Body Content
            StackPanel bodyPanel = new StackPanel {
                Margin = new Thickness(35, 10, 35, 10),
                VerticalAlignment = VerticalAlignment.Center
            };

            txtStatus = new TextBlock {
                Text = "Tem certeza que deseja remover o Hub de Impressoras Inovar e todos os seus atalhos desta máquina?",
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(210, 215, 230)),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15)
            };

            progressBar = new ProgressBar {
                Height = 8,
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

            // 4. Footer
            Border footerBorder = new Border {
                BorderBrush = new SolidColorBrush(Color.FromRgb(30, 35, 48)),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(25, 12, 25, 12)
            };

            StackPanel footerPanel = new StackPanel {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            btnUninstall = new Button {
                Content = "🗑️ DESINSTALAR AGORA",
                Height = 42,
                Padding = new Thickness(25, 0, 25, 0),
                Margin = new Thickness(0, 0, 15, 0),
                Background = new SolidColorBrush(Color.FromRgb(148, 0, 9)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 12,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0)
            };

            btnCancel = new Button {
                Content = "CANCELAR",
                Height = 42,
                Padding = new Thickness(25, 0, 25, 0),
                Background = new SolidColorBrush(Color.FromRgb(40, 45, 60)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold,
                FontSize = 12,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0)
            };

            // CornerRadius via templates
            btnUninstall.Style = CreateButtonStyle(Color.FromRgb(148, 0, 9));
            btnCancel.Style = CreateButtonStyle(Color.FromRgb(40, 45, 60));

            btnUninstall.Click += BtnUninstall_Click;
            btnCancel.Click += (s, e) => this.Close();

            footerPanel.Children.Add(btnUninstall);
            footerPanel.Children.Add(btnCancel);

            footerBorder.Child = footerPanel;
            mainContainer.Children.Add(footerBorder);
            Grid.SetRow(footerBorder, 3);
        }

        private Style CreateButtonStyle(Color bgColor) {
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
            return btnStyle;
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

        private async void BtnUninstall_Click(object sender, RoutedEventArgs e) {
            if (isCompleted) {
                this.Close();
                return;
            }

            if (isUninstalling) return;

            isUninstalling = true;
            btnUninstall.IsEnabled = false;
            btnCancel.IsEnabled = false;
            btnUninstall.Content = "DESINSTALANDO...";
            progressBar.Visibility = Visibility.Visible;

            await Task.Run(() => PerformUninstallation());
        }

        private void PerformUninstallation() {
            try {
                UpdateProgress(20, "Encerrando processos ativos do aplicativo...");
                foreach (var proc in Process.GetProcessesByName("PrinterInstallerHub")) {
                    try { proc.Kill(); } catch { }
                }

                UpdateProgress(50, "Removendo atalhos do Menu Iniciar, Área de Trabalho e Inicialização...");
                
                // Remover atalho Área de Trabalho
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string desktopLnk = Path.Combine(desktopPath, "Hub de Impressoras Inovar.lnk");
                if (File.Exists(desktopLnk)) File.Delete(desktopLnk);

                // Remover Menu Iniciar
                string startMenuPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs", "Inovar Sistemas");
                if (Directory.Exists(startMenuPath)) Directory.Delete(startMenuPath, true);

                // Remover Startup
                string startupFolder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                string startupLnk = Path.Combine(startupFolder, "Hub de Impressoras Inovar.lnk");
                if (File.Exists(startupLnk)) File.Delete(startupLnk);

                UpdateProgress(80, "Removendo diretório de instalação C:\\Inovar\\PrinterInstallerHub...");

                string targetDir = @"C:\Inovar\PrinterInstallerHub";
                string currentExePath = Process.GetCurrentProcess().MainModule.FileName;

                // Agendar deleção da pasta após sair do desinstalador
                string batCmd = string.Format("/c ping 127.0.0.1 -n 2 > nul & rmdir /s /q \"{0}\"", targetDir);
                ProcessStartInfo psi = new ProcessStartInfo {
                    FileName = "cmd.exe",
                    Arguments = batCmd,
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                Process.Start(psi);

                UpdateProgress(100, "Desinstalação concluída com sucesso!");

                Dispatcher.Invoke(new Action(() => {
                    isUninstalling = false;
                    isCompleted = true;
                    txtTitle.Text = "Desinstalação Concluída!";
                    txtStatus.Text = "O Hub de Impressoras Inovar e todos os seus atalhos foram removidos da máquina com sucesso.";
                    btnUninstall.Visibility = Visibility.Collapsed;
                    btnCancel.Content = "FECHAR";
                    btnCancel.IsEnabled = true;
                    btnCancel.Background = new SolidColorBrush(Color.FromRgb(0, 168, 107)); // Emerald Green
                    btnCancel.Style = CreateButtonStyle(Color.FromRgb(0, 168, 107));
                }));

            } catch (Exception ex) {
                Dispatcher.Invoke(new Action(() => {
                    isUninstalling = false;
                    txtStatus.Text = "Erro ao desinstalar:\n" + ex.Message;
                    btnCancel.IsEnabled = true;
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
    }
}
