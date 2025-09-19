using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class BookingInputViewModel
    {
        // Thông tin về khách sạn
        public string ID_HOTEL { get; set; } // Mã khách sạn
        public string NAME_HOTEL { get; set; } // Tên khách sạn (nếu cần hiển thị)

        // Thông tin về phòng
        public string ID_ROOMS { get; set; } // Mã phòng
        public string ROOM_TYPE { get; set; } // Loại phòng
        public string MIEUTA { get; set; } // Mô tả phòng
        public double? GIA { get; set; } // Giá phòng
        public int? SOLUONGNGUOI { get; set; } // Số lượng người tối đa
        public string TRANGTHAI { get; set; } // Trạng thái phòng

        // Ngày nhận và trả phòng
        public DateTime? CheckInDate { get; set; } // Ngày nhận phòng
        public DateTime? CheckOutDate { get; set; } // Ngày trả phòng

        // Thông tin cá nhân người đặt phòng
        public string HoTen { get; set; } // Họ tên người đặt
        public string DiaChi { get; set; } // Địa chỉ người đặt
        public DateTime? BirthDay { get; set; } // Ngày sinh người đặt
        public string Email { get; set; } // Email người đặt
        public string Phone { get; set; } // Số điện thoại người đặt
    }
}