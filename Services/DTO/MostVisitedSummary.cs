using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public sealed record MostVisitedSummary(
        Tour Tour,
        int? AttendedCount,
        ObservableCollection<TourStartTime> StartTimes
    );
}
