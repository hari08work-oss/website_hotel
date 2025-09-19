using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class HotelDetailsViewModel
    {
        public string ID_HOTEL { get; set; }
        public string NAME_HOTEL { get; set; }
        public string ID_ROOMS { get; set; }
        public DateTime? checkInDate { get; set; }
        public DateTime? checkOutDate { get; set; }
        public string MIEUTA { get; set; }
        public double? GIA_TU { get; set; }
        public string ADDRESS { get; set; }
        public List<string> ImageLinks { get; set; } // Hình ảnh khách sạn
        public List<string> RoomImageLinks { get; set; } // Hình ảnh phòng
        public List<TopHotelViewModel> RelatedHotels { get; set; } // Danh sách khách sạn cùng thành phố
        public List<RoomViewModel> Rooms { get; set; } // Danh sách phòng trong khách sạn
        public HotelViewModel Hotel { get; set; }
    }
}