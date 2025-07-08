using System.Windows;
using System.Windows.Input;
using BookingApp.DTO;
using BookingApp.Repository.AccommodationRepositories;
using BookingApp.Repository;
using BookingApp.Model;
using System.Data;
using System.Xml.Linq;
using System.ComponentModel;
using System.Linq;
using System.Windows.Controls;

namespace BookingApp.View.Owner
{
    public partial class AccommodationRegistration : Window
    {
        public AccommodationDTO AccommodationDto { get; }
        private readonly int _ownerId;

        public AccommodationRegistration(int ownerId)
        {
            InitializeComponent();
            DataContext = this;

            _ownerId = ownerId;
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
        private void ValidateForm()
        {
            btnAdd.IsEnabled = AccommodationDto.IsValid;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!AccommodationDto.IsValid)
            {
                MessageBox.Show("Some fields are invalid!", "Validation",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var locRepo = new LocationRepository();
            var location = AccommodationDto.Location.ToLocation();
            locRepo.Add(location);
            AccommodationDto.LocationId = location.Id;

            var accRepo = new AccommodationRepository();
            accRepo.Add(AccommodationDto.ToAccommodation());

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
                var repo = new ImageRepository();
                foreach (var src in dlg.FileNames)
                {
                    var img = repo.AddFromFile(_ownerId, src);
                    if (AccommodationDto.Images.All(i => i.Id != img.Id))
                        AccommodationDto.Images.Add(img);
                }
                imagesListBox.Items.Refresh();
            }
        }

        private void DeleteImage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is BookingApp.Model.Image img)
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

