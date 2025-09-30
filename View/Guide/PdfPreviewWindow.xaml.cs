using System;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using BookingApp.Services;

namespace BookingApp.View.Guide
{
    public partial class PdfPreviewWindow : Window
    {
        private readonly string _pdfPath;

        public PdfPreviewWindow(string pdfPath)
        {
            _pdfPath = pdfPath ?? throw new ArgumentNullException(nameof(pdfPath));
            InitializeComponent();
            Owner = Application.Current.Windows.OfType<MainWindowGuide>().FirstOrDefault();
            GuideThemeService.ApplyFromOwner(this);
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var brush = TryFindResource("Guide.BackgroundBrush") as SolidColorBrush;
            if (brush != null) Background = brush;
            try
            {
                var uri = new Uri(_pdfPath, UriKind.Absolute);
                Browser.DefaultBackgroundColor = ToDrawingColor(brush?.Color ?? Colors.White);
                Browser.Source = uri;
            }
            catch
            {
                Close();
            }
        }

        private static System.Drawing.Color ToDrawingColor(System.Windows.Media.Color c)
        {
            return System.Drawing.Color.FromArgb(c.A, c.R, c.G, c.B);
        }
    }
}
