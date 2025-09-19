using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for SignUpForm.xaml
    /// </summary>
    public partial class SignUpForm : Window
    {
        public SignUpForm()
        {
            InitializeComponent();
            DataContext = this;
            _repository = new UserRepository();
        }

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

        private void SignUp(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            var userType = GetSelectedUserType();
            if (userType == null)
            {
                MessageBox.Show("You need to check a user type button.");
                return;
            }

            if (UserExists(Username))
            {
                MessageBox.Show("Username already exists!");
                return;
            }

            CreateUser(Username, confirmPassword.Password, userType.Value);
            NavigateToSignIn();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(txtPassword.Password) ||
                string.IsNullOrWhiteSpace(confirmPassword.Password))
            {
                MessageBox.Show("You need to fill in each box");
                return false;
            }

            if (txtPassword.Password != confirmPassword.Password)
            {
                MessageBox.Show("Passwords do not match!");
                return false;
            }

            return true;
        }

        private UserType? GetSelectedUserType()
        {
            if (OwnerRadioButton.IsChecked == true) return UserType.Owner;
            if (GuideRadioButton.IsChecked == true) return UserType.Guide;
            if (GuestRadioButton.IsChecked == true) return UserType.Guest;
            if (TouristRadioButton.IsChecked == true) return UserType.Tourist;
            return null;
        }

        private bool UserExists(string username)
        {
            return _repository.GetByUsername(username) != null;
        }

        private void CreateUser(string username, string password, UserType userType)
        {
            var newUser = new User
            {
                Username = username,
                Password = password,
                Type = userType
            };
            _repository.Add(newUser);
        }

        private void NavigateToSignIn()
        {
            var signInForm = new SignInForm();
            signInForm.Show();
            Close();
        }

        public void Cancel(object sender, EventArgs e)
        {
            SignInForm signInForm = new SignInForm();
            signInForm.Show();
            Close();
        }
    }
}
