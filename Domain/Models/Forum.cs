using System;
using System.Collections.Generic;

namespace BookingApp.Domain.Models
{
    public class Forum
    {
        public int Id { get; set; }
        public int LocationId { get; set; } 
        public string FirstComment { get; set; }
        public string Creator { get; set; }
        public bool IsClosed { get; set; } = false;
        public List<string> Comments { get; set; } = new();

        public string ToCSV()
        {
            string commentsSerialized = string.Join(";", Comments);
            return $"{Id}|{LocationId}|{FirstComment}|{Creator}|{commentsSerialized}|{IsClosed}";
        }

        public static Forum FromCSV(string line)
        {
            var parts = line.Split('|');

            return new Forum
            {
                Id = int.Parse(parts[0]),
                LocationId = int.Parse(parts[1]),
                FirstComment = parts[2],
                Creator = parts[3],
                Comments = parts.Length > 4 && !string.IsNullOrWhiteSpace(parts[4])
                    ? new List<string>(parts[4].Split(';', StringSplitOptions.RemoveEmptyEntries))
                    : new List<string>(),
                IsClosed = parts.Length > 5 && bool.TryParse(parts[5], out var isClosed) ? isClosed : false
            };
        }

    }

}
