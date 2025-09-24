using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class SearchForumsViewModel : BaseViewModel
    {
        private readonly ForumService _forumService;
        public ICommand GoBackCommand { get; }
        public ICommand OpenDrawerCommand { get; }

        public event Action GoBackRequested;

        public event Action DrawerRequested;
        public ObservableCollection<ForumDTO> Forums { get; set; }
        public string Query { get; }

        public SearchForumsViewModel(string query, ForumService forumService)
        {
            _forumService = forumService;
            Query = query;

            var allForums = _forumService.GetAll();

            var normalizedQuery = query?.Trim().ToLower() ?? "";

            var results = string.IsNullOrWhiteSpace(normalizedQuery)
                ? allForums
                : allForums.Where(f => !string.IsNullOrEmpty(f.LocationName) &&
                                       f.LocationName.ToLower().Contains(normalizedQuery));


            Forums = new ObservableCollection<ForumDTO>(results);
            GoBackCommand = new RelayCommand<object?>(_ => GoBackRequested?.Invoke());
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
        }
    }
}
