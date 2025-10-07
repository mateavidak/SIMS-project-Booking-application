using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.ViewModel.Guide;

namespace BookingApp.ViewModel.Owner
{
    public class DeclineCommentViewModel : INotifyPropertyChanged
    {
        private string _comment = "";
        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); }
        }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }

        private readonly Action<string> _onConfirm;
        private readonly Action _onCancel;

        public DeclineCommentViewModel(Action<string> onConfirm, Action onCancel)
        {
            _onConfirm = onConfirm;
            _onCancel = onCancel;

            ConfirmCommand = new RelayCommand(_ => _onConfirm?.Invoke(Comment));
            CancelCommand = new RelayCommand(_ => _onCancel?.Invoke());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
