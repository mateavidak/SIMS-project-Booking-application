using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public static class ForumMapperService
    {
        public static ForumDTO MapForumToDto(Forum f, List<ForumComment> comments)
        {
            var owners = comments.Count(c => c.IsOwner);
            var guestsValid = comments.Count(c => !c.IsOwner && c.HasVisitedLocation);
            var guestsInvalid = comments.Count(c => !c.IsOwner && !c.HasVisitedLocation);

            return new ForumDTO
            {
                Id = f.Id,
                LocationId = f.LocationId,
                Country = f.Country,
                City = f.City,
                Title = f.Title,
                Creator = f.Creator,

                CommentsCount = comments.Count + 1,
                IsClosed = f.IsClosed,
                IsVeryUseful = owners >= 10 && guestsValid >= 20,
                OwnerCommentsCount = owners,
                ValidGuestCommentsCount = guestsValid,
                InvalidGuestCommentsCount = guestsInvalid,

                LocationName = $"{f.City}, {f.Country}",
                FirstComment = f.Title
            };
        }

        public static ForumCommentDTO MapCommentToDto(
            ForumComment c,
            int currentOwnerId,
            Forum forum,
            IAccommodationRepository accRepo)
        {
            bool ownerHasAccommodation = currentOwnerId > 0 && forum != null &&
                                         accRepo.HasAccommodation(currentOwnerId, forum.LocationId);

            bool alreadyReported = currentOwnerId > 0 && c.ReportedBy.Contains(currentOwnerId);

            bool isInvalidGuestComment = !c.IsOwner && !c.HasVisitedLocation;

            return new ForumCommentDTO
            {
                Id = c.Id,
                ForumId = c.ForumId,
                Username = c.Username,
                IsOwner = c.IsOwner,
                HasVisitedLocation = c.HasVisitedLocation,
                Text = c.Text,
                ReportsCount = c.ReportsCount,
                CreatedAt = c.CreatedAt,

                IsReportVisible = isInvalidGuestComment,
                CanShowReportButton = isInvalidGuestComment,
                CanReportEnabled = isInvalidGuestComment && ownerHasAccommodation && !alreadyReported
            };
        }
    }
}