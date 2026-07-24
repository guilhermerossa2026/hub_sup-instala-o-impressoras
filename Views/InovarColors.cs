using System.Windows.Media;

namespace PrinterInstallerHub.Views {
    // Configurações de cores da Inovar Sistemas (Alinhadas com suportehub.vectorops.com.br)
    public static class InovarColors {
        public static readonly SolidColorBrush Background = new SolidColorBrush(Color.FromRgb(13, 14, 17)); // #0D0E11 (Dark Matte Slate)
        public static readonly SolidColorBrush CardBackground = new SolidColorBrush(Color.FromRgb(23, 25, 29)); // #17191D (Cards bg-white/5 sutil)
        public static readonly SolidColorBrush CardHoverBackground = new SolidColorBrush(Color.FromRgb(32, 35, 42)); // #20232A (Cards hover)
        public static readonly SolidColorBrush PrimaryRed = new SolidColorBrush(Color.FromRgb(148, 0, 9)); // #940009 (Inovar Crimson Red)
        public static readonly SolidColorBrush SecondaryBlue = new SolidColorBrush(Color.FromRgb(16, 77, 115)); // #104D73 (Deep Blue Suporte Hub)
        public static readonly SolidColorBrush SuccessGreen = new SolidColorBrush(Color.FromRgb(0, 148, 91)); // #00945B (Emerald Green)
        public static readonly SolidColorBrush TextWhite = new SolidColorBrush(Colors.White);
        public static readonly SolidColorBrush TextMuted = new SolidColorBrush(Color.FromRgb(148, 163, 184)); // #94A3B8 (Slate Muted text)
        public static readonly SolidColorBrush BorderColor = new SolidColorBrush(Color.FromRgb(38, 41, 48)); // #262930 (Borda sutil)
        public static readonly SolidColorBrush InputBg = new SolidColorBrush(Color.FromRgb(9, 10, 12)); // #090A0C (Input escurecido)
    }
}
