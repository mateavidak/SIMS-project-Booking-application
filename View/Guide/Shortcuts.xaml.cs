using System.Linq;
using System.Windows;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class Shortcuts : Window
    {
        public Shortcuts()
        {
            InitializeComponent();
            DataContext = new ShortcutsViewModel();
            this.Owner = Application.Current.Windows
                .OfType<MainWindowGuide>()
                .FirstOrDefault();

            GuideThemeService.ApplyFromOwner(this);
        }
    }
}
