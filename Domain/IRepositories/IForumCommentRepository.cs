using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface IForumCommentRepository
    {
        List<ForumComment> GetByForumId(int forumId);
        void Save(ForumComment comment);
        public void Update(ForumComment comment);
        ForumComment Add(ForumComment comment);
    }
}
