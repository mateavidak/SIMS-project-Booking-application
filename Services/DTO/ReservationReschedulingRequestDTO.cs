using System;
using System.ComponentModel;

public class ReservationReschedulingRequestDTO : INotifyPropertyChanged
{
    public int Id { get; set; }
    public int ReservationId { get; set; }

    private string guestUsername;
    public string GuestUsername
    {
        get => guestUsername;
        set { guestUsername = value; OnPropertyChanged(nameof(GuestUsername)); }
    }

    private string accommodationName;
    public string AccommodationName
    {
        get => accommodationName;
        set { accommodationName = value; OnPropertyChanged(nameof(AccommodationName)); }
    }

    private DateTime startDate;
    public DateTime StartDate
    {
        get => startDate;
        set { startDate = value; OnPropertyChanged(nameof(StartDate)); }
    }

    private DateTime endDate;
    public DateTime EndDate
    {
        get => endDate;
        set { endDate = value; OnPropertyChanged(nameof(EndDate)); }
    }

    private DateTime newStartDate;
    public DateTime NewStartDate
    {
        get => newStartDate;
        set { newStartDate = value; OnPropertyChanged(nameof(NewStartDate)); }
    }

    private DateTime newEndDate;
    public DateTime NewEndDate
    {
        get => newEndDate;
        set { newEndDate = value; OnPropertyChanged(nameof(NewEndDate)); }
    }

    private string status;
    public string Status
    {
        get => status;
        set { status = value; OnPropertyChanged(nameof(Status)); }
    }

    private bool availability;
    public bool Availability
    {
        get => availability;
        set { availability = value; OnPropertyChanged(nameof(Availability)); }
    }

    private string ownerComment;
    public string OwnerComment
    {
        get => ownerComment;
        set { ownerComment = value; OnPropertyChanged(nameof(OwnerComment)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string prop)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
