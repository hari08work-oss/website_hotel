using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class Hotel
    {
        public string ID_HOTEL { get; set; }
        public string NAME_HOTEL { get; set; }
        public decimal? GIA { get; set; }
        public string MIEUTA { get; set; }
        public string ADDRESS { get; set; }
        public string CONTACT { get; set; }
        public int? XEPHANG { get; set; }
        public int? MATHANHPHO { get; set; } // Mã thành phố
        public string TENTHANHPHO { get; set; }
        public string MOTA { get; set; }
        public string ImageLink { get; set; } // Lưu đường dẫn hình ảnh đầu tiên
    }
}