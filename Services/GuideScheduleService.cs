using System;
using System.Linq;
using BookingApp.Repositories;

namespace BookingApp.Services
{
    public class GuideScheduleService
    {
        public bool IsGuideFree(int guideId, DateTime proposedStart, double proposedDurationHours = 0)
        {
            var tourRepo = new TourRepository();
            var tours = tourRepo.GetAll() ?? Enumerable.Empty<BookingApp.Domain.Models.Tour>();

            var proposedEnd = proposedStart.AddHours(Math.Max(0, proposedDurationHours));

            foreach (var t in tours.Where(t => t != null && t.GuideId == guideId))
            {
                var starts = t.TourStartTimes ?? Enumerable.Empty<BookingApp.Domain.Models.TourStartTime>();
                var existingDuration = TimeSpan.FromHours(Math.Max(0, t.DurationHours));

                foreach (var st in starts)
                {
                    if (st == null) continue;
                    var existingStart = st.DateStart;
                    var existingEnd = existingStart + existingDuration;

                    if (Overlaps(existingStart, existingEnd, proposedStart, proposedEnd))
                        return false;
                }
            }

            return true;
        }

        private static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
        {
            var aHasDuration = aEnd > aStart;
            var bHasDuration = bEnd > bStart;

            if (!aHasDuration && !bHasDuration)
                return aStart != bStart;

            if (!aHasDuration && bHasDuration)
                return bStart <= aStart && aStart < bEnd;

            if (aHasDuration && !bHasDuration)
                return aStart <= bStart && bStart < aEnd;

            return aStart < bEnd && bStart < aEnd;
        }
    }
}
