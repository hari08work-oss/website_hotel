using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class RoomViewModel
    {
        public string ID_ROOMS { get; set; }
        public string ROOM_TYPE { get; set; }  // Tên loại phòng
        public string MIEUTA { get; set; }  // Mô tả phòng
        public double? GIA { get; set; }  // Giá phòng
        public int? SOLUONGNGUOI { get; set; }  // Số người tối đa
        public string TRANGTHAI { get; set; }  // Trạng thái phòng
        public List<string> RoomImageLinks { get; set; }  // Hình ảnh phòng
    }
}