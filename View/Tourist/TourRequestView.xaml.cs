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

            var requestRepo = new TourRequestRepository(); 
            RequestsDataGrid.ItemsSource = requestRepo.GetAll(); 
            LoadRequests();
        }


        private readonly TourRequestRepository _requestRepo = new TourRequestRepository();

        private void LoadRequests()
        {
            var requests = _requestRepo.GetAll(); 
            RequestsDataGrid.ItemsSource = requests;
        }

        private void CreateNew_Click(object sender, RoutedEventArgs e)
        {
            var createPage = new CreateTourRequestView();
            createPage.ShowDialog();

            RequestsDataGrid.ItemsSource = null;
            RequestsDataGrid.ItemsSource = _requestRepo.GetAll(); 
        }

    }
}
