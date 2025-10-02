using BookingApp.Services;
using BookingApp.Services.DTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Owner
{
    public class ForumDetailViewModel : INotifyPropertyChanged
    {
        private readonly ForumService _forumService;
        private readonly int _forumId;
        private readonly int _ownerId;
        private readonly string _ownerUsername;

        public ForumDetailsDTO Forum { get; private set; }
        public ObservableCollection<ForumCommentDTO> Comments { get; } = new();

        private string _newCommentText = "";
        public string NewCommentText
        {
            get => _newCommentText;
            set { _newCommentText = value; OnPropertyChanged(); }
        }

        private bool _canComment;
        public bool CanComment
        {
            get => _canComment;
            set { _canComment = value; OnPropertyChanged(); }
        }
        public bool IsVeryUseful => Forum?.IsVeryUseful ?? false;

        public bool CannotComment => !CanComment;

        public ICommand AddCommentCommand { get; }
        public ICommand ReportCommentCommand { get; }
        public ICommand CloseCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public ForumDetailViewModel(
            ForumService forumService,
            int forumId,
            int ownerId,
            string ownerUsername,
            Action onClose)
        {
            _forumService = forumService;
            _forumId = forumId;
            _ownerId = ownerId;
            _ownerUsername = ownerUsername;

            Load();

            AddCommentCommand = new RelayCommand(_ => AddComment());
            ReportCommentCommand = new RelayCommand(arg => ReportComment(arg as ForumCommentDTO));
            CloseCommand = new RelayCommand(_ => onClose?.Invoke());
        }

        private void Load()
        {
            Comments.Clear();

            Forum = _forumService.GetForumDetails(_forumId, _ownerId);
            if (Forum == null) return;

            foreach (var c in Forum.Comments)
                Comments.Add(c);

            CanComment = !Forum.IsClosed &&
                         _forumService.OwnerHasAccommodation(_ownerId, Forum.LocationId);

            OnPropertyChanged(nameof(Forum));
            OnPropertyChanged(nameof(CannotComment));
            OnPropertyChanged(nameof(IsVeryUseful));
        }

        private void AddComment()
        {
            if (string.IsNullOrWhiteSpace(NewCommentText))
            {
                MessageBox.Show("You must enter a comment.", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _forumService.AddComment(
                _forumId,
                _ownerId,
                _ownerUsername,
                isOwner: true,
                hasVisitedLocation: false,
                text: NewCommentText.Trim()
            );

            MessageBox.Show("Your comment has been added.", "Information",
                MessageBoxButton.OK, MessageBoxImage.Information);

            NewCommentText = "";
            Load();
        }

        private void ReportComment(ForumCommentDTO comment)
        {
            if (comment == null) return;

            try
            {
                _forumService.ReportGuestComment(_ownerId, _forumId, comment.Id);
                MessageBox.Show("Comment reported successfully.", "Information",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnPropertyChanged([CallerMemberName] string p = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }
}
