using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.ViewModel.Guide;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Services;
using BookingApp.Services.DTO;

namespace BookingApp.ViewModel.Owner
{
    public class ForumDetailViewModel : INotifyPropertyChanged
    {
        private readonly ForumService _forumService;
        private readonly int _currentUserId;
        private readonly bool _currentUserIsOwner;
        private readonly string _currentUsername;

        public ForumDTO Forum { get; private set; }
        public ObservableCollection<ForumCommentDTO> Comments { get; } = new();

        private string _newCommentText;
        public string NewCommentText { get => _newCommentText; set { _newCommentText = value; OnPropertyChanged(); } }

        public ICommand AddCommentCommand { get; }
        public ICommand ReportCommentCommand { get; }
        public ICommand CloseCommand { get; }

        public ForumDetailViewModel(
            ForumService forumService,
            int forumId,
            int currentUserId,
            bool isOwner,
            string currentUsername,
            Action onClose)
        {
            _forumService = forumService;
            _currentUserId = currentUserId;
            _currentUserIsOwner = isOwner;
            _currentUsername = currentUsername;

            Forum = _forumService.OpenForumAndNotifyOwners(forumId);
            Reload();

            AddCommentCommand = new RelayCommand(_ =>
            {
                if (string.IsNullOrWhiteSpace(NewCommentText)) return;

                bool hasVisited = !_currentUserIsOwner;
                _forumService.AddComment(Forum.Id, _currentUserId, _currentUsername, _currentUserIsOwner, hasVisited, NewCommentText);
                NewCommentText = "";
                Reload();
            });

            ReportCommentCommand = new RelayCommand(arg =>
            {
                if (arg is ForumCommentDTO c)
                {
                    try
                    {
                        _forumService.ReportGuestComment(_currentUserId, Forum.Id, c.Id);
                        Reload();
                    }
                    catch (InvalidOperationException ex)
                    {
                        System.Windows.MessageBox.Show(ex.Message, "Report not allowed",
                            System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    }
                }
            }, _ => _currentUserIsOwner);

            CloseCommand = new RelayCommand(_ => onClose?.Invoke());
        }

        private void Reload()
        {
            Comments.Clear();
            var details = _forumService.GetDetails(Forum.Id);

            Forum = details.forum;
            foreach (var c in details.comments)
                Comments.Add(c);

            OnPropertyChanged(nameof(Forum));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string p = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }
}
