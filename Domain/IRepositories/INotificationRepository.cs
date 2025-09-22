using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface INotificationRepository
    {
        void Save(Notification notification);
        IEnumerable<Notification> GetAll();
        void Update(Notification notification);
    }
}
