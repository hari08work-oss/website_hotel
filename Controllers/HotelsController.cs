using DA_LTW_DATPHONGKHACHSAN.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer.Symbols;

namespace DA_LTW_DATPHONGKHACHSAN.Controllers
{
    public class HotelsController : Controller
    {
        private readonly DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();
        // GET: Hotels
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult TimKiem(int? cityId, DateTime? checkInDate, DateTime? checkOutDate)
        {
            ViewBag.ActivePage = "TimKiem";

            // Khởi tạo truy vấn tìm kiếm khách sạn
            var hotels = db.HOTELs.AsQueryable();

            // Điều kiện tìm kiếm theo mã thành phố
            if (cityId.HasValue)
            {
                Console.WriteLine($"Tìm kiếm theo thành phố với ID: {cityId}");
                hotels = hotels.Where(h => h.MATHANHPHO == cityId);
            }
            else
            {
                Console.WriteLine("Không có cityId, hiển thị tất cả khách sạn.");
            }

            // Kiểm tra nếu có ngày nhận phòng và ngày trả phòng
            if (checkInDate.HasValue && checkOutDate.HasValue)
            {
                if (checkInDate >= checkOutDate)
                {
                    TempData["ErrorMessage"] = "Ngày trả phòng phải sau ngày nhận phòng.";
                    return View();
                }

                hotels = hotels.Where(h => h.ROOMs.Any(r =>
                    r.TRANGTHAI == "available" &&
                    r.CHECKIN <= checkInDate &&
                    r.CHECKOUT >= checkOutDate));
            }

            // Lưu kết quả tìm kiếm vào ViewBag
            var hotelList = hotels.ToList();
            if (!hotelList.Any())
            {
                TempData["ErrorMessage"] = "Không tìm thấy khách sạn nào phù hợp.";
            }

            ViewBag.Hotels = hotelList;

            // Nếu là yêu cầu AJAX, trả về Partial View
            if (Request.IsAjaxRequest())
            {
                return PartialView("_HotelSearchResults", ViewBag.Hotels);
            }

            // Trả về View chính nếu không phải AJAX
            return View();
        }


        // Xuất kết quả tìm kiếm phòng theo từ khóa và thành phố
        public ActionResult XuatTimKiem(string keyword, DateTime? checkInDate, DateTime? checkOutDate, int? guestCount)
        {

            // Khởi tạo truy vấn tìm kiếm khách sạn
            var hotels = db.HOTELs.AsQueryable();

            // Kiểm tra nếu có từ khóa và tìm thành phố dựa trên từ khóa (keyword)
            if (!string.IsNullOrEmpty(keyword))
            {
                // Tìm kiếm mã thành phố dựa trên tên thành phố (keyword)
                var city = db.THANHPHOs.FirstOrDefault(c => c.TENTHANHPHO.Contains(keyword)); // Tìm thành phố có tên chứa keyword

                if (city != null)
                {
                    Console.WriteLine($"Tìm thấy thành phố: {city.TENTHANHPHO} với mã thành phố: {city.MATHANHPHO}");

                    // Lọc khách sạn theo mã thành phố (cityId)
                    hotels = hotels.Where(h => h.MATHANHPHO == city.MATHANHPHO); // Tìm kiếm khách sạn theo mã thành phố
                }
                else
                {
                    // Nếu không tìm thấy thành phố, có thể thông báo lỗi hoặc thực hiện hành động khác
                    TempData["ErrorMessage"] = "Không tìm thấy thành phố phù hợp với từ khóa.";
                    return View();
                }
            }

            //// Tìm kiếm theo ngày nhận phòng và ngày trả phòng (phòng có sẵn)
            //if (checkInDate.HasValue && checkOutDate.HasValue)
            //{
            //    hotels = hotels.Where(h => h.ROOMs.Any(r =>
            //        r.TRANGTHAI == "available" &&
            //        r.CHECKIN <= checkInDate &&
            //        r.CHECKOUT >= checkOutDate));
            //}

            //// Tìm kiếm theo số lượng khách
            //if (guestCount.HasValue && guestCount > 0)
            //{
            //    hotels = hotels.Where(h => h.ROOMs.Any(r => r.SOLUONGNGUOI >= guestCount));
            //}

            // Map kết quả tìm kiếm sang ViewModel
            // Map kết quả tìm kiếm sang ViewModel
            var hotelList = hotels.Select(h => new HotelViewModel
            {
                ID_HOTEL = h.ID_HOTEL,
                NAME_HOTEL = h.NAME_HOTEL,
                ADDRESS = h.ADDRESS,
                MIEUTA = h.MIEUTA,
                RoomPrice = db.ROOMs.Where(r => r.ID_HOTEL == h.ID_HOTEL).Min(r => (double?)r.GIA) ?? 0,
                ImageLinks = db.HINHANH_HOTELs
                    .Where(img => img.ID_HOTEL == h.ID_HOTEL)
                    .Select(img => "~/Content/img/" + img.LINK)
                    .ToList()
            }).ToList();

            // Kiểm tra nếu không tìm thấy khách sạn nào
            if (!hotelList.Any())
            {
                TempData["ErrorMessage"] = "Không tìm thấy khách sạn nào phù hợp.";
            }

            var viewModel = new HotelSearchViewModel
            {
                Hotels = hotelList,
                CheckInDate = checkInDate,
                CheckOutDate = checkOutDate,
                GuestCount = guestCount
            };
            return View(viewModel);
        }





        public JsonResult GetCitySuggestions(string query)
        {
            // Kiểm tra nếu truy vấn rỗng hoặc null
            if (string.IsNullOrEmpty(query))
            {
                return Json(new List<object>(), JsonRequestBehavior.AllowGet);
            }

            // Truy vấn danh sách thành phố theo từ khóa
            var cities = db.THANHPHOs
                .Where(c => c.TENTHANHPHO.Contains(query)) // Tìm kiếm theo tên thành phố
                .Select(c => new
                {
                    MATHANHPHO = c.MATHANHPHO,   // Mã thành phố
                    TENTHANHPHO = c.TENTHANHPHO // Tên thành phố
                })
                .Take(10) // Giới hạn số lượng gợi ý trả về để tối ưu hóa
                .ToList();

            return Json(cities, JsonRequestBehavior.AllowGet);
        }




        public ActionResult Details(string id)
        {
            // Lấy thông tin khách sạn
            var hotel = db.HOTELs.FirstOrDefault(h => h.ID_HOTEL == id);
            if (hotel == null)
            {
                return HttpNotFound();
            }

            // Lấy thông tin phòng của khách sạn
            var rooms = db.ROOMs.Where(r => r.ID_HOTEL == id).ToList();

            // Tạo ViewModel cho khách sạn
            var hotelViewModel = new HotelViewModel
            {
                ID_HOTEL = hotel.ID_HOTEL,
                NAME_HOTEL = hotel.NAME_HOTEL,
                ADDRESS = hotel.ADDRESS,
                MIEUTA = hotel.MIEUTA,
                ImageLinks = db.HINHANH_HOTELs
                    .Where(img => img.ID_HOTEL == hotel.ID_HOTEL)
                    .Select(img => img.LINK) 
                    .ToList()
            };

            // Tạo danh sách các phòng
            var roomViewModels = rooms.Select(r => new RoomViewModel
            {
                ID_ROOMS = r.ID_ROOMS,
                ROOM_TYPE = r.ID_LOAIPHONG,  
                MIEUTA = r.MIEUTA,
                GIA = r.GIA,
                SOLUONGNGUOI = r.SOLUONGNGUOI,
                TRANGTHAI = r.TRANGTHAI,
                RoomImageLinks = db.HINHANH_PHONGs
                    .Where(img => img.ID_ROOMS == r.ID_ROOMS)
                    .Select(img => img.LINK)  
                    .ToList()
            }).ToList();

            // Tạo thông tin khách sạn liên quan cùng thành phố
            var relatedHotels = db.HOTELs
                        .Where(h => h.MATHANHPHO == hotel.MATHANHPHO)
                        .Select(h => new TopHotelViewModel
                        {
                            ID_HOTEL = h.ID_HOTEL,
                            NAME_HOTEL = h.NAME_HOTEL,
                            // Lấy đường dẫn hình ảnh của khách sạn
                            ImageLink = db.HINHANH_HOTELs.Where(img => img.ID_HOTEL == h.ID_HOTEL).Select(img => img.LINK).FirstOrDefault(),
                            RoomPrice = db.ROOMs.Where(r => r.ID_HOTEL == h.ID_HOTEL).Average(r => r.GIA)
                        })
                        .Take(5) // Lấy 5 khách sạn liên quan
                        .ToList();

            // Tạo ViewModel tổng hợp
            var model = new HotelDetailsViewModel
            {
                Hotel = hotelViewModel,
                Rooms = roomViewModels,
                RelatedHotels = relatedHotels
            };

            return View(model);
        }



        public ActionResult RoomDetails(string idHotel, string idRoom, DateTime? checkInDate, DateTime? checkOutDate)
        {
            // Lấy thông tin khách sạn và phòng từ database
            var room = db.ROOMs.FirstOrDefault(r => r.ID_ROOMS == idRoom && r.ID_HOTEL == idHotel);
            var hotel = db.HOTELs.FirstOrDefault(h => h.ID_HOTEL == idHotel);

            if (room == null || hotel == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng hoặc khách sạn.";
                return RedirectToAction("Index", "Home");
            }

            // Lấy hình ảnh phòng từ database
            var roomImages = db.HINHANH_PHONGs
                .Where(img => img.ID_ROOMS == idRoom && img.ID_HOTEL == idHotel)
                .Select(img => img.LINK)
                .ToList();

            // Tạo view model và gán dữ liệu
            var model = new RoomDetailsViewModel
            {
                ID_HOTEL = hotel.ID_HOTEL,
                ID_ROOMS = room.ID_ROOMS,
                ROOM_TYPE = room.ID_LOAIPHONG,  // Loại phòng
                MIEUTA = room.MIEUTA,
                GIA = room.GIA,
                SOLUONGNGUOI = room.SOLUONGNGUOI,
                TRANGTHAI = room.TRANGTHAI,
                CheckInDate = checkInDate,
                CheckOutDate = checkOutDate,
                RoomImageLinks = roomImages // Thêm danh sách hình ảnh phòng
            };

            // Trả về view với dữ liệu đã chuẩn bị
            return View(model);
        }



        public ActionResult BookingInput(string idHotel, string idRoom, DateTime? checkInDate, DateTime? checkOutDate)
        {
            var userId = Session["ID_USERS"];
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để tiếp tục đặt phòng.";
                return RedirectToAction("Login", "DangNhap");
            }

            // Lấy thông tin người dùng từ cơ sở dữ liệu
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == Convert.ToInt32(userId));
            if (user == null || string.IsNullOrEmpty(user.HOTEN) || string.IsNullOrEmpty(user.DIACHI) || user.BIRTHDAY == null || string.IsNullOrEmpty(user.EMAIL) || string.IsNullOrEmpty(user.PHONE))
            {
                TempData["ErrorMessage"] = "Bạn cần cập nhật thông tin cá nhân trước khi đặt phòng.";
                return RedirectToAction("CapNhatThongTin", "User");
            }

            // Kiểm tra thông tin phòng và khách sạn
            var room = db.ROOMs.FirstOrDefault(r => r.ID_ROOMS == idRoom && r.ID_HOTEL == idHotel);
            var hotel = db.HOTELs.FirstOrDefault(h => h.ID_HOTEL == idHotel);

            if (room == null || hotel == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng hoặc khách sạn.";
                return RedirectToAction("Index", "Home");
            }

            // Gán giá trị vào BookingInputViewModel
            var model = new BookingInputViewModel
            {
                ID_HOTEL = hotel.ID_HOTEL,
                ID_ROOMS = room.ID_ROOMS,
                ROOM_TYPE = room.ID_LOAIPHONG,
                MIEUTA = room.MIEUTA,
                GIA = room.GIA,
                SOLUONGNGUOI = room.SOLUONGNGUOI,
                TRANGTHAI = room.TRANGTHAI,
                NAME_HOTEL = hotel.NAME_HOTEL,
                CheckInDate = checkInDate,
                CheckOutDate = checkOutDate,
                HoTen = user.HOTEN,
                DiaChi = user.DIACHI,
                BirthDay = user.BIRTHDAY,
                Email = user.EMAIL,
                Phone = user.PHONE
            };

            return View("Booking", model);
        }

        [HttpPost]
        public ActionResult Booking(BookingInputViewModel model)
        {
            var userId = Session["ID_USERS"];
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để tiếp tục đặt phòng.";
                return RedirectToAction("Login", "DangNhap");
            }

            // Lấy thông tin người dùng từ cơ sở dữ liệu
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == Convert.ToInt32(userId));
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin người dùng.";
                return RedirectToAction("Index", "Home");
            }

            // Cập nhật thông tin người dùng từ form nhập
            if (!string.IsNullOrEmpty(model.HoTen)) user.HOTEN = model.HoTen;
            if (!string.IsNullOrEmpty(model.DiaChi)) user.DIACHI = model.DiaChi;
            if (model.BirthDay.HasValue) user.BIRTHDAY = model.BirthDay;
            if (!string.IsNullOrEmpty(model.Email)) user.EMAIL = model.Email;
            if (!string.IsNullOrEmpty(model.Phone)) user.PHONE = model.Phone;

            db.SubmitChanges(); // Cập nhật thông tin người dùng

            // Lấy thông tin phòng và khách sạn từ cơ sở dữ liệu
            var room = db.ROOMs.FirstOrDefault(r => r.ID_ROOMS == model.ID_ROOMS && r.ID_HOTEL == model.ID_HOTEL);
            var hotel = db.HOTELs.FirstOrDefault(h => h.ID_HOTEL == model.ID_HOTEL);

            if (room == null || hotel == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng hoặc khách sạn.";
                return RedirectToAction("Index", "Home");
            }

            // Tính giá phòng và tạo booking
            var totalPrice = room.GIA * (model.CheckOutDate.Value.Date - model.CheckInDate.Value.Date).Days;
            var booking = new BOOKING
            {
                ID_BOOKING = Guid.NewGuid().ToString(),
                ID_NGDUNG = Convert.ToInt32(userId),
                ID_ROOMS = model.ID_ROOMS,
                ID_LOAIPHONG = room.ID_LOAIPHONG,
                ID_HOTEL = model.ID_HOTEL,
                CHECK_IN_DATE = model.CheckInDate.Value,
                CHECK_OUT_DATE = model.CheckOutDate.Value,
                TONGCONGGIA = totalPrice,
                MIEUTA = room.MIEUTA,
                TRANGTHAI = "confirmed"
            };

            // Lưu vào bảng BOOKING
            db.BOOKINGs.InsertOnSubmit(booking);
            db.SubmitChanges();

            // Tạo thông tin đặt phòng cho bảng DONDAT
            var donDat = new DONDAT
            {
                ID_BOOKING = booking.ID_BOOKING,
                CHECK_IN_DATE = model.CheckInDate.Value,
                CHECK_OUT_DATE = model.CheckOutDate.Value,
                ID_NGDUNG = booking.ID_NGDUNG,
                ID_LOAIPHONG = room.ID_LOAIPHONG,
                ID_ROOMS = model.ID_ROOMS,
                ID_HOTEL = model.ID_HOTEL,
                TONGCONGGIA = booking.TONGCONGGIA
            };

            db.DONDATs.InsertOnSubmit(donDat);
            db.SubmitChanges();

            TempData["SuccessMessage"] = "Đặt phòng thành công!";
            return RedirectToAction("Details", "Hotels", new { id = hotel.ID_HOTEL });
        }



        //[HttpPost]
        //[Authorize]
        //public ActionResult BookingConfirmed(string roomId, DateTime? checkInDate, DateTime? checkOutDate)
        //{
        //    // Lấy thông tin phòng từ database
        //    var room = db.ROOMs.FirstOrDefault(r => r.ID_ROOMS == roomId);
        //    if (room == null || room.TRANGTHAI != "available")
        //    {
        //        TempData["ErrorMessage"] = "Phòng không khả dụng!";
        //        return RedirectToAction("Details", "Hotels", new { id = room?.ID_HOTEL });
        //    }

        //    // Cập nhật trạng thái phòng
        //    room.TRANGTHAI = "booked";
        //    db.SubmitChanges();

        //    // Tạo thông tin đặt phòng cho bảng BOOKING
        //    var booking = new BOOKING
        //    {
        //        ID_BOOKING = Guid.NewGuid().ToString(),
        //        ID_NGDUNG = Convert.ToInt32(Session["ID_USERS"]),
        //        ID_ROOMS = roomId,
        //        ID_HOTEL = room.ID_HOTEL,
        //        CHECK_IN_DATE = checkInDate,
        //        CHECK_OUT_DATE = checkOutDate,
        //        TONGCONGGIA = room.GIA * (checkOutDate - checkInDate)?.Days,
        //        TRANGTHAI = "confirmed"
        //    };

        //    db.BOOKINGs.InsertOnSubmit(booking);

        //    // Tạo thông tin đặt phòng cho bảng DONDAT
        //    var donDat = new DONDAT
        //    {
        //        ID_BOOKING = booking.ID_BOOKING,
        //        CHECK_IN_DATE = checkInDate,
        //        CHECK_OUT_DATE = checkOutDate,
        //        ID_NGDUNG = booking.ID_NGDUNG,
        //        ID_LOAIPHONG = room.ID_LOAIPHONG, // Lấy loại phòng từ bảng ROOMS
        //        ID_ROOMS = roomId,
        //        ID_HOTEL = room.ID_HOTEL,
        //        TONGCONGGIA = booking.TONGCONGGIA
        //    };

        //    db.DONDATs.InsertOnSubmit(donDat);
        //    db.SubmitChanges();

        //    TempData["SuccessMessage"] = "Đặt phòng thành công!";
        //    return RedirectToAction("Details", "Hotels", new { id = room.ID_HOTEL });
        //}


    }
}