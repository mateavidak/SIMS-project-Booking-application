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
                "🏠 My accommodations – Access a complete overview of all your registered accommodations. From this section, you can easily view and keep track of your active listings. It serves as the central place for managing everything related to your properties.",
                "➕ Register accommodation – Add new accommodations to the system by filling in detailed information such as name, location and capacity. You can also upload images. This ensures your listing is visible to guests and ready for reservations.",
                "⭐ Guest rating – After each guest’s stay, you have the option to evaluate their stay by providing ratings for cleanliness and rule compliance. This helps maintain a high standard of hospitality and ensures accountability among guests.",
                "💬 Guest reviews – View all feedback and ratings that guests have left for your accommodations. Each review includes comments, star ratings, and optionally attached images. In addition to reading through individual reviews, you can also access graphical summaries (pie charts) that display the overall distribution of ratings, making it easier to analyze trends in guest satisfaction.",
                "📅 Reservation rescheduling – Review and respond to guest requests for changing reservation dates. The system shows pending requests and allows you to either accept or decline them based on availability and your own preferences. This ensures flexibility while keeping your calendar organized.",
                "📊 Accommodation statistics – Analyze key performance metrics for your accommodations over time. You can view statistics by year or month, including the number of reservations, cancellations, and reschedulings. Graphical representations (column charts) help you quickly identify the busiest periods and occupancy trends, giving you insights for better decision-making.",
                "💡 Suggestions – The system generates personalized recommendations for you, based on reservation trends and popularity of locations. Suggestions may include opportunities to open a new accommodation where demand is high or remove a property that has low activity. Visual charts are also available to highlight which accommodations attract the most reservations, helping you optimize your offerings.",
                "📝 Forums – Participate in community discussions with other property owners. This feature strengthens collaboration and knowledge sharing among owners within the platform."
            };

            CloseCommand = new RelayCommand(_ => _onClose?.Invoke());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}