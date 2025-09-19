using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class Room
    {
        public string ID_ROOMS { get; set; }
        public string ID_HOTEL { get; set; }
        public string ID_LOAIPHONG { get; set; }
        public string ID_DICHVU { get; set; }
        public DateTime? CHECKIN { get; set; }
        public DateTime? CHECKOUT { get; set; }
        public double? GIA { get; set; }
        public string MIEUTA { get; set; }
        public string TRANGTHAI
        {
            get; set;
        }
    }
}