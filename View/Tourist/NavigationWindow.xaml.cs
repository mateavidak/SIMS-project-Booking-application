using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.View.Tourist
{
    public partial class NavigationWindow : Window
    {
        private readonly NavigationWindowTouristViewModel _viewModel;

        public NavigationWindow(User currentUser)
        {
            InitializeComponent();
            _viewModel = new NavigationWindowTouristViewModel(currentUser);
            DataContext = _viewModel;
        }

        // Keyboard shortcuts support
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.H && Keyboard.Modifiers == ModifierKeys.Control)
            {
                _viewModel.HomeCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Key.R && Keyboard.Modifiers == ModifierKeys.Control)
            {
                _viewModel.ReservationsCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Key.Q && Keyboard.Modifiers == ModifierKeys.Control)
            {
                _viewModel.RequestsCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control)
            {
                _viewModel.NotificationsCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Key.W && Keyboard.Modifiers == ModifierKeys.Control)
            {
                _viewModel.WizardCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Key.F1)
            {
                _viewModel.HelpCommand.Execute(null);
                e.Handled = true;
            }

            base.OnKeyDown(e);
        }
    }
}