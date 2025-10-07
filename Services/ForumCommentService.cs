using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class ForumCommentService
    {
        private readonly IForumCommentRepository _repository;

        public ForumCommentService(IForumCommentRepository repository)
        {
            _repository = repository;
        }

        public List<ForumComment> GetByForum(int forumId)
        {
            return _repository.GetByForumId(forumId);
        }

        public void AddComment(int forumId, string author, string text, bool isGuestVisited, bool isOwnerOnLocation)
        {
            var comment = new ForumComment
            {
                ForumId = forumId,
                Author = author,
                Text = text,
                IsGuestVisited = isGuestVisited,
                IsOwnerOnLocation = isOwnerOnLocation
            };

            _repository.Save(comment);
        }

        public bool IsVeryUseful(int forumId)
        {
            var comments = GetByForum(forumId);
            var guestCount = comments.Count(c => c.IsGuestVisited);
            var ownerCount = comments.Count(c => c.IsOwnerOnLocation);

            return guestCount >= 20 && ownerCount >= 10;
        }
    }
}
