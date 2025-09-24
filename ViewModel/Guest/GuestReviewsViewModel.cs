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
            document.Info.Title = "Izveštaj o ocenama gosta";
            document.Info.Author = "BookingApp";

            document.Styles["Normal"].Font.Name = "Arial";
            document.Styles["Normal"].Font.Size = 12;

            var section = document.AddSection();

            var title = section.AddParagraph("Izveštaj o prosečnim ocenama");
            title.Format.Font.Name = "Arial";
            title.Format.Font.Size = 18;
            title.Format.Font.Bold = true;
            title.Format.SpaceAfter = "1cm";
            title.Format.Alignment = ParagraphAlignment.Center;

            var guestInfo = section.AddParagraph($"Gost: {_currentUser.Username}");
            guestInfo.Format.Font.Name = "Arial";
            guestInfo.Format.SpaceAfter = "0.5cm";

            var total = section.AddParagraph($"Ukupan broj ocena: {TotalReviews}");
            total.Format.Font.Name = "Arial";
            total.Format.SpaceAfter = "0.5cm";

            var avg = section.AddParagraph($"Prosečna ukupna ocena: {AverageRating:F2}");
            avg.Format.Font.Name = "Arial";
            avg.Format.SpaceAfter = "1cm";

            var table = section.AddTable();
            table.Borders.Width = 0.75;

            table.AddColumn("6cm");
            table.AddColumn("3cm");

            var headerRow = table.AddRow();
            headerRow.Shading.Color = Colors.LightGray;
            headerRow.Cells[0].AddParagraph("Kategorija").Format.Font.Name = "Arial";
            headerRow.Cells[1].AddParagraph("Prosečna ocena").Format.Font.Name = "Arial";

            if (Reviews.Count > 0)
            {
                double avgClean = Reviews.Average(r => r.Cleanliness);
                double avgRules = Reviews.Average(r => r.RuleCompliance);

                var row1 = table.AddRow();
                row1.Cells[0].AddParagraph("Čistoća").Format.Font.Name = "Arial";
                row1.Cells[1].AddParagraph($"{avgClean:F2}").Format.Font.Name = "Arial";

                var row2 = table.AddRow();
                row2.Cells[0].AddParagraph("Poštovanje pravila").Format.Font.Name = "Arial";
                row2.Cells[1].AddParagraph($"{avgRules:F2}").Format.Font.Name = "Arial";
            }
            else
            {
                var row = table.AddRow();
                row.Cells[0].MergeRight = 1;
                row.Cells[0].AddParagraph("Nema dostupnih ocena.").Format.Font.Name = "Arial";
            }

            var renderer = new PdfDocumentRenderer(true) { Document = document };
            renderer.RenderDocument();

            string filename = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                $"Izvestaj_{_currentUser.Username}_{DateTime.Now:yyyyMMddHHmmss}.pdf");

            renderer.PdfDocument.Save(filename);

            Process.Start(new ProcessStartInfo(filename) { UseShellExecute = true });
        }



    }
}
