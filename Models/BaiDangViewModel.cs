using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class BaiDangViewModel
    {
        public string MOTA { get; set; }  // Mô tả bài đăng
        public BAIDANG BaiDang { get; set; }  // Thông tin bài đăng
        public HotelViewModel Hotel { get; set; }  // Thông tin khách sạn
        public List<RoomViewModel> Rooms { get; set; }  // Danh sách các phòng
        public int MATHANHPHO { get; set; }  // Mã thành phố (liên kết với khách sạn)
        public IEnumerable<string> HotelImageLinks { get; set; }  // Hình ảnh khách sạn
        public IEnumerable<string> RoomImageLinks { get; set; }   // Hình ảnh phòng
    }
}