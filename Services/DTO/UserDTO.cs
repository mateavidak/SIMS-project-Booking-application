using BookingApp.Domain.Models;
using System;
using System.ComponentModel;

public class UserDTO : INotifyPropertyChanged
{
    public int Id { get; set; }

    private string username;
    public string Username
    {
        get => username;
        set { username = value; OnPropertyChanged(nameof(Username)); }
    }

    private string type;
    public string Type
    {
        get => type;
        set { type = value; OnPropertyChanged(nameof(Type)); }
    }
    public UserDTO(User user)
    {
        Id = user.Id;
        Username = user.Username;
        Type = user.Type.ToString();
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string prop)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
