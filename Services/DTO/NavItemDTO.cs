using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FontAwesome.WPF;

namespace BookingApp.Services.DTO
{
    public class NavItemDto
    {
        public string Key { get; init; }
        public string TitleKey { get; init; }
        public string GroupKey { get; init; }
        public FontAwesomeIcon Icon { get; init; }
    }
}
