using BookingApp.Repositories;
using BookingApp.View.Tourist;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class TourRequestView : Window
    {
        public TourRequestView()
        {
            InitializeComponent();
            RequestsDataGrid.ItemsSource = TourRequestRepository.GetRequestsForCurrentUser();
            LoadRequests();
        }

        private void LoadRequests()
        {
            var requests = TourRequestRepository.GetRequestsForCurrentUser();
            RequestsDataGrid.ItemsSource = requests;
        }

        private void CreateNew_Click(object sender, RoutedEventArgs e)
        {
            CreateTourRequestView createPage = new CreateTourRequestView();
            createPage.ShowDialog();

            // osveži listu nakon dodavanja novog zahteva
            RequestsDataGrid.ItemsSource = null;
            RequestsDataGrid.ItemsSource = TourRequestRepository.GetRequestsForCurrentUser();
        }
    }
}
