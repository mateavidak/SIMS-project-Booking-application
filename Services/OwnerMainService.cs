using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BookingApp.Services
{
    public class OwnerMainService
    {
        public AccommodationService _accommodationService;
        public LocationService _locationService;
        public GuestRatingService _guestRatingService;
        public GuestReviewService _guestReviewService;
        public ReservationReschedulingRequestService _reschedulingService;
        public AccommodationReservationService _reservationService;
        public ImageService _imageService;
        public NotificationService _notificationService;
        private readonly StatisticsService _statisticsService;
        private readonly ForumService _forumService;

        public OwnerMainService(
            AccommodationService accommodationService,
            LocationService locationService,
            GuestRatingService guestRatingService,
            GuestReviewService guestReviewService,
            ReservationReschedulingRequestService reschedulingService,
            AccommodationReservationService reservationService,
            ImageService imageService,
            NotificationService notificationService,
            StatisticsService statisticsService,
            ForumService forumService)
        {
            _accommodationService = accommodationService;
            _locationService = locationService;
            _guestRatingService = guestRatingService;
            _guestReviewService = guestReviewService;
            _reschedulingService = reschedulingService;
            _reservationService = reservationService;
            _imageService = imageService;
            _notificationService = notificationService;
            _statisticsService = statisticsService;
            _forumService = forumService;
        }

        public IEnumerable<AccommodationDTO> GetAccommodationsForOwner(int ownerId)
        {
            return _accommodationService.GetByOwnerId(ownerId)
                .Select(a =>
                {
                    var dto = new AccommodationDTO(a);
                    dto.Location = new LocationDTO(_locationService.GetById(a.LocationId));
                    return dto;
                })
                .ToList();
        }

        public ImageService GetImageService()
        {
            return _imageService;
        }
        public bool HasPendingRatings(int ownerId)
        {
            var pending = _guestRatingService.GetPendingRatingsForOwner(ownerId);
            return pending.Any();
        }

        public IEnumerable<GuestReservationsDTO> GetRatedReservations(int ownerId)
        {
            return _guestRatingService.GetRatedReservationsForOwner(ownerId);
        }


        public ReservationReschedulingRequestService GetReschedulingService()
        {
            return _reschedulingService;
        }

        public AccommodationReservationService GetReservationService()
        {
            return _reservationService;
        }

        public GuestReviewService GetReviewService()
        {
            return _guestReviewService;
        }

        public GuestRatingService GetRatingService()
        {
            return _guestRatingService;
        }

        public AccommodationService GetAccommodationService()
        {
            return _accommodationService;
        }

        public LocationService GetLocationService()
        {
            return _locationService;
        }
        public List<GuestReservationsDTO> GetPendingRatingsForOwner(int ownerId)
        {
            return _guestRatingService.GetPendingRatingsForOwner(ownerId);
        }
        public NotificationService GetNotificationService()
        {
            return _notificationService;
        }
        public StatisticsService GetStatisticsService()
        {
            return _statisticsService;
        }
        public ForumService GetForumService()
        {
            return _forumService;
        }
    }
}