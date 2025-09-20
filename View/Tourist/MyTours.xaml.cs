using System.Windows;
using BookingApp.ViewModels;

namespace BookingApp.View
{
    public partial class MyTours : Window
    {
        public MyTours()
        {
            InitializeComponent();

            var vm = new MyToursViewModel();
            DataContext = vm;
            vm.CloseAction = Close;
        }
    }
}
