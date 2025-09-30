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
using System.Windows.Shapes;
using BookingApp.Domain.Models;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for ComplexTourAccept.xaml
    /// </summary>
    public partial class ComplexTourAccept : UserControl
    {
        private ComplexTourAcceptViewModel _viewModel;
        public ComplexTourAccept(User guide)
        {
            InitializeComponent();
            _viewModel = new ComplexTourAcceptViewModel(guide);
            DataContext = _viewModel;
        }
    }
}
