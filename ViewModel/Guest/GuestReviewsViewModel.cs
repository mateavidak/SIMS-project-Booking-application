using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using System.Diagnostics;

namespace BookingApp.View.Guest
{
    public class GuestReviewsViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly GuestReviewsService _guestReviewService;
        private readonly Page _page;
        public User CurrentUser => _currentUser;
        public ObservableCollection<GuestReviewsDTO> Reviews { get; set; } = new();

        private Visibility _infoVisibility = Visibility.Collapsed;
        public Visibility InfoVisibility
        {
            get => _infoVisibility;
            set { _infoVisibility = value; OnPropertyChanged(); }
        }

        private double _averageRating;
        public double AverageRating
        {
            get => _averageRating;
            set { _averageRating = value; OnPropertyChanged(); }
        }

        private int _totalReviews;
        public int TotalReviews
        {
            get => _totalReviews;
            set { _totalReviews = value; OnPropertyChanged(); }
        }

        public ICommand GenerateReportCommand { get; }
        public ICommand OpenDrawerCommand { get; }

        public GuestReviewsViewModel(User user, GuestReviewsService service, Page page)
        {
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _guestReviewService = service ?? throw new ArgumentNullException(nameof(service));
            _page = page ?? throw new ArgumentNullException(nameof(page));

            GenerateReportCommand = new RelayCommand<object?>(_ => GenerateReport());



            OpenDrawerCommand = new RelayCommand<object?>(_ =>
            {
                var window = Application.Current.MainWindow as MobileAppWindow;
                if (window != null)
                    window.OpenDrawer();
            });

            LoadGuestReviews();
        }

        private void LoadGuestReviews()
        {
            var displayList = _guestReviewService.GetGuestReviews(_currentUser);

            Reviews.Clear();

            if (displayList.Count > 0)
            {
                foreach (var review in displayList)
                    Reviews.Add(review);

                AverageRating = Reviews.Average(r => (r.Cleanliness + r.RuleCompliance) / 2.0);
                TotalReviews = Reviews.Count;

                InfoVisibility = Visibility.Collapsed;
            }
            else
            {
                AverageRating = 0;
                TotalReviews = 0;
                InfoVisibility = Visibility.Visible;
            }
        }

        private void GenerateReport()
        {
            var document = new Document();
            document.Info.Title = "Guest Ratings Report";
            document.Info.Author = "BookingApp";

            document.Styles["Normal"].Font.Name = "Arial";
            document.Styles["Normal"].Font.Size = 20;
            document.Styles["Normal"].Font.Color = Color.FromRgb(30, 144, 255);
            ;


            var section = document.AddSection();

            var title = section.AddParagraph("Report on average guest ratings");
            title.Format.Font.Name = "Arial";
            title.Format.Font.Size = 24;
            title.Format.Font.Bold = true;
            title.Format.SpaceAfter = "1cm";
            title.Format.Alignment = ParagraphAlignment.Center;

            var guestInfo = section.AddParagraph($"Guest: {_currentUser.Username}");
            guestInfo.Format.Font.Name = "Arial";
            guestInfo.Format.SpaceAfter = "0.5cm";

            var total = section.AddParagraph($"Total number of reviews: {TotalReviews}");
            total.Format.Font.Name = "Arial";
            total.Format.SpaceAfter = "0.5cm";

            var avg = section.AddParagraph($"Overall average rating: {AverageRating:F2}");
            avg.Format.Font.Name = "Arial";
            avg.Format.SpaceAfter = "1cm";

            var table = section.AddTable();
            table.Borders.Width = 0.75;

            table.AddColumn("8cm");
            table.AddColumn("8cm");

            var headerRow = table.AddRow();
            headerRow.Shading.Color = Colors.LightGray;
            headerRow.Cells[0].AddParagraph("Category").Format.Font.Name = "Arial";
            headerRow.Cells[1].AddParagraph("Average rating").Format.Font.Name = "Arial";

            if (Reviews.Count > 0)
            {
                double avgClean = Reviews.Average(r => r.Cleanliness);
                double avgRules = Reviews.Average(r => r.RuleCompliance);

                var row1 = table.AddRow();
                row1.Cells[0].AddParagraph("Cleanliness").Format.Font.Name = "Arial";
                row1.Cells[1].AddParagraph($"{avgClean:F2}").Format.Font.Name = "Arial";

                var row2 = table.AddRow();
                row2.Cells[0].AddParagraph("Rules compliance").Format.Font.Name = "Arial";
                row2.Cells[1].AddParagraph($"{avgRules:F2}").Format.Font.Name = "Arial";
            }
            else
            {
                var row = table.AddRow();
                row.Cells[0].MergeRight = 1;
                row.Cells[0].AddParagraph("No reviews available.").Format.Font.Name = "Arial";
            }

            var renderer = new PdfDocumentRenderer(true) { Document = document };
            renderer.RenderDocument();

            string filename = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                $"Report_{_currentUser.Username}_{DateTime.Now:yyyyMMddHHmmss}.pdf");

            renderer.PdfDocument.Save(filename);

            var pdfPage = new PdfViewerPage(filename);
            _page.NavigationService?.Navigate(pdfPage);
        }


    }
}
