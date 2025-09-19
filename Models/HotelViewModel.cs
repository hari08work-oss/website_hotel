using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class HotelViewModel
    {
        public string ID_HOTEL { get; set; } // Mã khách sạn
        public string NAME_HOTEL { get; set; } // Tên khách sạn
        public string ADDRESS { get; set; } // Địa chỉ
        public string MIEUTA { get; set; } // Mô tả khách sạn
        public double? RoomPrice { get; set; } // Giá phòng thấp nhất
        public int? MATHANHPHO { get; set; }
        public BaiDangViewModel BaiDang { get; set; }  // Thông tin bài đăng
        public string TENTHANHPHO { get; set; } // Tên thành phố
        public string CONTACT { get; set; } // Thông tin liên hệ khách sạn
        public int XEPHANG { get; set; } // Xếp hạng khách sạn
        public List<string> ImageLinks { get; set; } // Danh sách đường dẫn ảnh khách sạn

        public static implicit operator HotelViewModel(HOTEL v)
        {
            throw new NotImplementedException();
        }
    }

}