using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class BaiDangModel
    {
        public int ID_BAIDANG { get; set; }  // ID bài đăng
        public int ID_NGDUNG { get; set; }  // ID người dùng
        public string ID_HOTEL { get; set; }  // Mã khách sạn
        public string HINHANHHOTEL { get; set; }  // Hình ảnh khách sạn
        public string ID_ROOMS { get; set; }  // Mã phòng
        public string HINHANHROOM { get; set; }  // Hình ảnh phòng
        public string DIACHI { get; set; }  // Địa chỉ
        public string TENTHANHPHO { get; set; }  // Tên thành phố
        public float GIA { get; set; }  // Giá
        public string MOTA { get; set; }  // Mô tả

        // Các thuộc tính liên kết (Chắc chắn sẽ có các bảng khác như `HOTEL`, `ROOMS`)
        // Bạn có thể thêm các thuộc tính này nếu cần để quản lý thông tin chi tiết của khách sạn và phòng.
        public Hotel Hotel { get; set; }  // Thông tin về khách sạn
        public Room Room { get; set; }    // Thông tin về phòng
    }
}