using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Repositories
{
    internal static class MockupData
    {
        public static List<Forum> Forums = new()
        {
            new Forum { Id = 1, LocationId = 2, Country = "Serbia", City = "Novi Sad", Title = "Novi Sad – advices and and experiences" },
            new Forum { Id = 2, LocationId = 3, Country = "Serbia", City = "Belgrade", Title = "Beograd – accommodation recommendations" }
        };

        public static Dictionary<int, List<ForumComment>> Comments = new()
        {
            [1] = new List<ForumComment>
            {
                new ForumComment { Id=1, ForumId=1, UserId=2, Username="Ana", IsOwner=false, HasVisitedLocation=true, Text="Beautiful city!", ReportsCount=0 },
                new ForumComment { Id=2, ForumId=1, UserId=1, Username="Milan", IsOwner=true, Text="Very good location.", ReportsCount=0 },
                new ForumComment { Id=3, ForumId=1, UserId=5, Username="Marko", IsOwner=false, HasVisitedLocation=false, Text="I heard it’s not that nice.", ReportsCount=0 }
            },
            [2] = new List<ForumComment>()
        };

        internal static int NextForumId = 3;
        internal static int NextCommentId = 4;
        internal static int NextNotificationId = 1;
    }
}

