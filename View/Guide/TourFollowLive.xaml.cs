using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using BookingApp.Model;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for TourFollowLive.xaml
    /// </summary>
    /// 
    public partial class TourFollowLive : Window
    {
        public Tour Tour;
        public TourStartTime TourStartTime;

        public TourFollowLive(Tour tour, TourStartTime tourStartTime)
        {
            InitializeComponent();
            Tour = tour;
            TourStartTime = tourStartTime;

            DataContext = this;

        }
    }
}
