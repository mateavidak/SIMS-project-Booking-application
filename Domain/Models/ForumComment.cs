using System;

namespace BookingApp.Domain.Models
{
    public class ForumComment
    {
        public string Author { get; set; } = "";   
        public string Text { get; set; } = "";     
        public bool IsGuestVisited { get; set; }  
        public bool IsOwnerOnLocation { get; set; } 

        public string ToCSV()
        {
            return $"{Author}~{Text}~{IsGuestVisited}~{IsOwnerOnLocation}";
        }

        public static ForumComment FromCSV(string line)
        {
            var parts = line.Split('~'); 
            return new ForumComment
            {
                Author = parts.Length > 0 ? parts[0] : "",
                Text = parts.Length > 1 ? parts[1] : "",
                IsGuestVisited = parts.Length > 2 && bool.Parse(parts[2]),
                IsOwnerOnLocation = parts.Length > 3 && bool.Parse(parts[3])
            };
        }
    }
}
