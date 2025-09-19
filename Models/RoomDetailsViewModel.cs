using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class RoomDetailsViewModel
    {
        public string ID_HOTEL { get; set; }
        public string ID_ROOMS { get; set; }
        public string ROOM_TYPE { get; set; }
        public string MIEUTA { get; set; }
        public double? GIA { get; set; }
        public int? SOLUONGNGUOI { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string TRANGTHAI { get; set; }
        public List<string> RoomImageLinks { get; set; }
    }
}