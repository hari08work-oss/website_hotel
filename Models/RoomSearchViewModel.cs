using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class RoomSearchViewModel
    {
        public IEnumerable<DA_LTW_DATPHONGKHACHSAN.Models.ROOM> Rooms { get; set; }
        public string Keyword { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public int? GuestCount { get; set; }
    }
}