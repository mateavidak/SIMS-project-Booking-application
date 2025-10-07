using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.IO;

namespace BookingApp.View.Owner
{
    public partial class PdfViewer : UserControl
    {
        public PdfViewer()
        {
            InitializeComponent();
            this.Loaded += PdfViewer_Loaded;
        }

        private void PdfViewer_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModel.Owner.PdfViewerViewModel vm && File.Exists(vm.PdfPath))
            {
                PdfBrowser.Navigate(new Uri(Path.GetFullPath(vm.PdfPath)));
            }
        }
    }
}