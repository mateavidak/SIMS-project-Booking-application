using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class GuestRatingDTO : INotifyPropertyChanged
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public int OwnerId { get; set; }
    public int AccommodationId { get; set; }
    public int ReservationId { get; set; }
    public DateTime DateRated { get; set; }
    public DateTime Deadline { get; set; }

    private int cleanliness;
    public int Cleanliness
    {
        get => cleanliness;
        set { cleanliness = value; OnPropertyChanged(nameof(Cleanliness)); }
    }

    private int ruleCompliance;
    public int RuleCompliance
    {
        get => ruleCompliance;
        set { ruleCompliance = value; OnPropertyChanged(nameof(RuleCompliance)); }
    }

    private string comment;
    public string Comment
    {
        get => comment;
        set { comment = value; OnPropertyChanged(nameof(Comment)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string prop)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

}

