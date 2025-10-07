using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class ImageGalleryViewModel : BaseViewModel
    {
        public ObservableCollection<string> AvailableImages { get; set; } = new();

        public ICommand SelectImageCommand { get; }

        private readonly Action<string> _onImageSelected;

        public ImageGalleryViewModel(Action<string> onImageSelected)
        {
            _onImageSelected = onImageSelected ?? throw new ArgumentNullException(nameof(onImageSelected));

            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "Guest");

            if (Directory.Exists(imagesFolder))
            {
                foreach (var file in Directory.GetFiles(imagesFolder, "*.jpg"))
                {
                    string relativePath = $"pack://siteoforigin:,,,/Resources/Images/Guest/{Path.GetFileName(file)}";
                    AvailableImages.Add(relativePath);
                }
            }

            SelectImageCommand = new RelayCommand<string>(path => _onImageSelected(path));
        }
    }
}
