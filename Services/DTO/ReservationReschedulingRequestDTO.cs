using BookingApp.Domain.Models;
using System;
using System.ComponentModel;

namespace BookingApp.Services.DTO
{
    public class ReservationReschedulingRequestDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public AccommodationReservationDTO Reservation { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool GuestNotified { get; set; }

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
        private DateTime oldStartDate;
        public DateTime OldStartDate
        {
            get => oldStartDate;
            set { oldStartDate = value; OnPropertyChanged(nameof(OldStartDate)); }
        }

        private DateTime oldEndDate;
        public DateTime OldEndDate
        {
            get => oldEndDate;
            set { oldEndDate = value; OnPropertyChanged(nameof(OldEndDate)); }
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

        public ReservationReschedulingRequestDTO() { }

        public ReservationReschedulingRequestDTO(ReservationReschedulingRequest request)
        {
            Id = request.Id;
            ReservationId = request.ReservationId;
            NewStartDate = request.NewStartDate;
            NewEndDate = request.NewEndDate;
            OldStartDate = request.OldStartDate;
            OldEndDate = request.OldEndDate;
            Status = request.Status;
            OwnerComment = request.OwnerComment;
            GuestNotified = request.GuestNotified;
            CreatedAt = request.CreatedAt;

            if (request.Reservation != null)
            {
                Reservation = new AccommodationReservationDTO(request.Reservation);
            }
        }

        public ReservationReschedulingRequest ToModel()
        {
            var model = new ReservationReschedulingRequest
            {
                Id = this.Id,
                ReservationId = this.ReservationId,
                OldStartDate = this.OldStartDate,
                OldEndDate = this.OldEndDate,
                NewStartDate = this.NewStartDate,
                NewEndDate = this.NewEndDate,
                Status = this.Status,
                OwnerComment = this.OwnerComment,
                GuestNotified = this.GuestNotified,
                CreatedAt = this.CreatedAt,
                Reservation = this.Reservation?.ToReservation()
            };

            return model;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        }
    }
}
