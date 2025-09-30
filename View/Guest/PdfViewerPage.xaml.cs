using Microsoft.Web.WebView2.Core;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class PdfViewerPage : Page
    {
        public PdfViewerPage(string pdfPath)
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                await PdfWebView.EnsureCoreWebView2Async();
                PdfWebView.CoreWebView2.Navigate(new Uri(pdfPath).AbsoluteUri);
            };
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
