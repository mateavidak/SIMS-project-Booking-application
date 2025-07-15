using BookingApp.Model;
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
using System.Windows.Shapes;

namespace BookingApp.View.Guest
{
    /// <summary>
    /// Interaction logic for BookAccommodation.xaml
    /// </summary>
    public partial class BookAccommodation : Window
    {
        public BookAccommodation(Accommodation accommodation)
        {
            InitializeComponent();
        }
    }
}
