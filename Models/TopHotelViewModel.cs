using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class TopHotelViewModel
    {
        public string ID_HOTEL { get; set; }
        public string NAME_HOTEL { get; set; }
        public string ImageLink { get; set; }
        public double? RoomPrice { get; set; }
        public string MIEUTA { get; set; }
    }
}