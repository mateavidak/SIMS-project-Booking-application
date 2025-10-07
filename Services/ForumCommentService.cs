using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class ForumCommentService
    {
        private readonly IForumCommentRepository _commentRepo;
        private readonly IForumRepository _forumRepo;
        private readonly IAccommodationRepository _accRepo;

        public ForumCommentService(
            IForumCommentRepository commentRepo,
            IForumRepository forumRepo,
            IAccommodationRepository accRepo)
        {
            _commentRepo = commentRepo;
            _forumRepo = forumRepo;
            _accRepo = accRepo;
        }

        public ForumCommentDTO? AddComment(int forumId, int userId, string username, bool isOwner, bool hasVisitedLocation, string text)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return null;
            if (forum.IsClosed) return null;

            if (isOwner && !_accRepo.HasAccommodation(userId, forum.LocationId))
                return null;

            var added = _commentRepo.Add(new ForumComment
            {
                ForumId = forumId,
                UserId = userId,
                Username = username,
                IsOwner = isOwner,
                HasVisitedLocation = hasVisitedLocation,
                Text = text,
                CreatedAt = DateTime.Now,
                ReportedBy = new HashSet<int>()
            });

            RecalculateVeryUseful(forumId);

            return MapCommentToDto(added, userId);
        }

        public void ReportGuestComment(int reporterOwnerId, int forumId, int commentId)
        {
            var forum = _forumRepo.GetById(forumId);
            if (forum == null) return;

            if (!_accRepo.HasAccommodation(reporterOwnerId, forum.LocationId))
                return;

            var comments = _commentRepo.GetByForumId(forumId);
            var target = comments.FirstOrDefault(c => c.Id == commentId);
            if (target == null) return;

            if (target.IsOwner || target.HasVisitedLocation) return;

            if (target.ReportedBy.Contains(reporterOwnerId)) return;

            target.ReportedBy.Add(reporterOwnerId);
            target.ReportsCount++;

            _commentRepo.Update(target);
        }

        private void RecalculateVeryUseful(int forumId)
        {
            var f = _forumRepo.GetById(forumId);
            if (f == null) return;

            var comments = _commentRepo.GetByForumId(forumId);
            var owners = comments.Count(c => c.IsOwner);
            var guestsValid = comments.Count(c => !c.IsOwner && c.HasVisitedLocation);

            var flag = owners >= 10 && guestsValid >= 20;
            if (flag != f.IsVeryUseful)
            {
                f.IsVeryUseful = flag;
                _forumRepo.Update(f);
            }
        }

        private ForumCommentDTO MapCommentToDto(ForumComment c, int currentOwnerId)
        {
            var forum = _forumRepo.GetById(c.ForumId);
            bool ownerHasAccommodation = currentOwnerId > 0 && forum != null &&
                                         _accRepo.HasAccommodation(currentOwnerId, forum.LocationId);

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

        public List<ForumComment> GetByForum(int forumId)
        {
            return _commentRepo.GetByForumId(forumId);
        }
    }
}