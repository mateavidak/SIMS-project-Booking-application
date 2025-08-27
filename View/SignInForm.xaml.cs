using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.View.Guest;
using BookingApp.View.Guide;
using BookingApp.View.Owner;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for SignInForm.xaml
    /// </summary>
    public partial class SignInForm : Window
    {

        private readonly UserRepository _repository;

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                if (value != _username)
                {
                    _username = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public SignInForm()
        {
            InitializeComponent();
            DataContext = this;
            _repository = new UserRepository();
        }

        private void SignIn(object sender, RoutedEventArgs e)
        {
            User user = _repository.GetByUsername(Username);
            if (user != null)
            {
                if (user.Password == txtPassword.Password)
                {
                    if (user.Type == UserType.Owner)
                    {
                        App.CurrentUser = user;
                        MainWindow ownerMainWindow = new MainWindow(user);
                        ownerMainWindow.Show();
                        Close();
                    }
                    else if (user.Type == UserType.Guest)
                    {
                        App.CurrentUser = user;
                        IAccommodationRepository repo = new AccommodationRepository();
                        var service = new AccommodationService(repo);
                        AccommodationOverview accommodationOverview = new AccommodationOverview(user, service);
                        accommodationOverview.Show();
                    }
                    else if (user.Type == UserType.Guide)
                    {
                        App.CurrentUser = user;
                        //GuideMainWindow guideMain = new GuideMainWindow(user);
                        MainWindowGuide guideMain=new MainWindowGuide(user);
                        guideMain.Show();
                        Close();
                    }
                    else if (user.Type == UserType.Tourist)
                    {
                        App.CurrentUser = user;
                        TourSearchView tourSearch = new TourSearchView(user);
                        tourSearch.Show();
                        Close();
                    }
                    else
                    {
                        App.CurrentUser = user;
                        CommentsOverview commentsOverview = new CommentsOverview(user);
                        commentsOverview.Show();
                        Close();
                    }
                }  
            }
            else
            {
                MessageBox.Show("Wrong username!");
            }
            
        }

        private void SignUpView(object sender, RoutedEventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.Show();
            Close();
        }
    }
}
