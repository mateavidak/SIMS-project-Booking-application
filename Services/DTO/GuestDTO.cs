using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class GuestDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int id;
        public int Id
        {
            get 
            {
               return id; 
            }
            set
            { 
                if (id != value) 
                { 
                    id = value; 
                    OnPropertyChanged(nameof(Id)); 
                } 
            }
        }

        public GuestDTO() { }

        public GuestDTO(Guest guest)
        {
            Id = guest.Id;
        }

        public Guest ToGuest()
        {
            return new Guest(Id);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
        public string Error => null;

        public string this[string columnName] =>
            columnName == nameof(Id) && Id <= 0 ? "Id must be positive." : null;

        public bool IsValid => this[nameof(Id)] == null;
    }
}
