using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Domain.Models;

namespace BookingApp.ViewModel.Owner
{
    public class AccommodationRegistrationViewModel : INotifyPropertyChanged
    {
        private readonly int _ownerId;
        private readonly AccommodationService _accommodationService;
        private readonly LocationService _locationService;
        private readonly ImageService _imageService;
        private readonly Action _onSaved;
        public AccommodationDTO AccommodationDto { get; set; }
        public ObservableCollection<AccommodationType> Types { get; set; }
        public ObservableCollection<Image> Images { get; set; }

        public ICommand RegisterCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand RemoveImageCommand { get; }

        public AccommodationRegistrationViewModel(int ownerId,
                                                  AccommodationService accommodationService,
                                                  LocationService locationService,
                                                  ImageService imageService,
                                                  Action onSaved = null)
        {
            _ownerId = ownerId;
            _accommodationService = accommodationService;
            _locationService = locationService;
            _imageService = imageService;
            _onSaved = onSaved;

            AccommodationDto = new AccommodationDTO
            {
                OwnerId = ownerId,
                Location = new LocationDTO()
            };

            Types = new ObservableCollection<AccommodationType>
                {
                    AccommodationType.Apartment,
                    AccommodationType.House,
                    AccommodationType.Cottage
                };
            AccommodationDto.Type = AccommodationType.Apartment;
            Images = new ObservableCollection<Image>();

            RegisterCommand = new RelayCommand(Register);
            CancelCommand = new RelayCommand(Cancel);
            AddImageCommand = new RelayCommand(AddImage);
            RemoveImageCommand = new RelayCommand(RemoveImage);
        }
        private void RemoveImage(object obj)
        {
            if (obj is Image img)
            {
                Images.Remove(img);
                AccommodationDto.Images.Remove(img);
            }
        }

        private void Register(object obj)
        {
            if (string.IsNullOrWhiteSpace(AccommodationDto.Name) ||
                string.IsNullOrWhiteSpace(AccommodationDto.Location.Country) ||
                string.IsNullOrWhiteSpace(AccommodationDto.Location.City) ||
                AccommodationDto.MaxGuests <= 0 ||
                AccommodationDto.MinReservationDays <= 0 ||
                AccommodationDto.CancellationDeadlineDays < 0)
            {
                MessageBox.Show("Please fill in all required fields correctly.", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var location = AccommodationDto.Location.ToLocation();
            _locationService.AddLocation(location);
            AccommodationDto.LocationId = location.Id;
            AccommodationDto.Images = Images.ToList();
            _accommodationService.AddAccommodation(AccommodationDto.ToAccommodation());

            MessageBox.Show("Accommodation registered successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            _onSaved?.Invoke();
            ResetForm();
        }


        private void Cancel(object obj)
        {
            MessageBox.Show("Registration canceled.", "Canceled",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            ResetForm();
        }
        private void ResetForm()
        {
            AccommodationDto = new AccommodationDTO
            {
                OwnerId = _ownerId,
                Location = new LocationDTO(),
                Type = AccommodationType.Apartment
            };
            Images.Clear();
            AccommodationDto.RefreshImages();

            OnPropertyChanged(nameof(AccommodationDto));
            OnPropertyChanged(nameof(Images));
        }
        private void AddImage(object obj)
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

                    if (!Images.Any(i => i.Id == img.Id))
                        Images.Add(img);

                    if (!AccommodationDto.Images.Any(i => i.Id == img.Id))
                        AccommodationDto.Images.Add(img);
                }
            }
            AccommodationDto.RefreshImages();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}