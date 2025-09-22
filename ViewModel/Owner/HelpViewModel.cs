using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using BookingApp.ViewModel.Guide;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.ViewModel.Owner
{
    public class HelpViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<string> _helpItems;
        public ObservableCollection<string> HelpItems
        {
            get => _helpItems;
            set { _helpItems = value; OnPropertyChanged(); }
        }

        public ICommand CloseCommand { get; }

        private readonly System.Action _onClose;

        public HelpViewModel(System.Action onClose)
        {
            _onClose = onClose;

            HelpItems = new ObservableCollection<string>
            {
                "🏠 My accommodations – View and manage your own registered accommodations.",
                "➕ Register accommodation – Add a new accommodation with details, images, and settings.",
                "⭐ Guest rating – Rate guests after their stay based on cleanliness and rule compliance.",
                "💬 Guest reviews – See ratings and comments left by guests about your accommodations.",
                "📅 Reservation rescheduling – Review and respond to guest requests for reservation changes.",
                "📊 Accommodation statistics – Track statistics such as number of reservations, cancellations, and busiest periods.",
                "💡 Suggestions – Get system suggestions for new accommodations or removals based on popularity.",
                "📝 Forums – Participate in community discussions and share experiences with other owners.",
                "💭 Comments – Review and respond to comments related to your accommodations."
            };

            CloseCommand = new RelayCommand(_ => _onClose?.Invoke());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}