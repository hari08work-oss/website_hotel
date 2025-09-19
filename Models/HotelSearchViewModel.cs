using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class HotelSearchViewModel
    {
        // Danh sách khách sạn được tìm kiếm
        public List<HotelViewModel> Hotels { get; set; }

        // Ngày nhận phòng
        public DateTime? CheckInDate { get; set; }

        // Ngày trả phòng
        public DateTime? CheckOutDate { get; set; }

        // Số lượng khách
        public int? GuestCount { get; set; }

        // Mã thành phố (nếu cần hiển thị lại)
        public int? CityId { get; set; }

        // Tên thành phố (nếu cần hiển thị lại)
        public string CityName { get; set; }
        // Thông báo lỗi (nếu không có kết quả)
        public string ErrorMessage { get; set; }

    }
}