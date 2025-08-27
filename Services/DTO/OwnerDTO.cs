using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class OwnerDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int id;

        public int Id
        {
            get => id;
            set { if (id != value) { id = value; OnPropertyChanged(nameof(Id)); } }
        }

        public List<Accommodation> Accommodations { get; set; } = new();

        public OwnerDTO() { }

        public OwnerDTO(Owner owner)
        {
            Id = owner.Id;
        }

        public Owner ToOwner() => new(Id);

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
