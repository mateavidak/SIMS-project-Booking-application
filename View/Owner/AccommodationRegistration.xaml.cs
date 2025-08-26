using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Services;
using BookingApp.Services.DTO;

namespace BookingApp.View.Owner
{
    public partial class AccommodationRegistration : Window
    {
        public AccommodationDTO AccommodationDto { get; }
        private readonly int _ownerId;
        private readonly AccommodationService _accommodationService;
        private readonly LocationService _locationService;
        private readonly ImageService _imageService;

        public AccommodationRegistration(int ownerId,
                                         AccommodationService accommodationService,
                                         LocationService locationService,
                                         ImageService imageService)
        {
            InitializeComponent();
            DataContext = this;

            _ownerId = ownerId;
            _accommodationService = accommodationService;
            _locationService = locationService;
            _imageService = imageService;

            AccommodationDto = new AccommodationDTO
            {
                OwnerId = ownerId,
                Location = new LocationDTO()
            };

            TextboxValidation();
            ValidateForm();
        }

        private void TextboxValidation()
        {
            textName.TextChanged += AnyTextChanged;
            textCity.TextChanged += AnyTextChanged;
            textCountry.TextChanged += AnyTextChanged;
            textMaxGuests.TextChanged += AnyTextChanged;
            textMinDays.TextChanged += AnyTextChanged;
            textCancellationDays.TextChanged += AnyTextChanged;
            cmbType.SelectionChanged += (_, __) => ValidateForm();
        }

        private void AnyTextChanged(object s, RoutedEventArgs e) => ValidateForm();
        private void ValidateForm() => btnAdd.IsEnabled = AccommodationDto.IsValid;

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!AccommodationDto.IsValid)
            {
                MessageBox.Show("Some fields are invalid!", "Validation",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var location = AccommodationDto.Location.ToLocation();
            _locationService.AddLocation(location);
            AccommodationDto.LocationId = location.Id;

            _accommodationService.AddAccommodation(AccommodationDto.ToAccommodation());

            DialogResult = true;
        }

        private void AddImage_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                Multiselect = true
            };

            if (dlg.ShowDialog() == true)
            {
                foreach (var src in dlg.FileNames)
                {
                    var img = _imageService.AddImageFromFile(_ownerId, src);
                    if (AccommodationDto.Images.All(i => i.Id != img.Id))
                        AccommodationDto.Images.Add(img);
                }
                imagesListBox.Items.Refresh();
            }
        }

        private void DeleteImage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Domain.Models.Image img)
            {
                AccommodationDto.Images.Remove(img);
                imagesListBox.Items.Refresh();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to cancel registration?",
                "Cancel registration",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}


