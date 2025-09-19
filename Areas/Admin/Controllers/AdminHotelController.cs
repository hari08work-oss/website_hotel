using DA_LTW_DATPHONGKHACHSAN.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace DA_LTW_DATPHONGKHACHSAN.Areas.Admin.Controllers
{
    public class AdminHotelController : Controller
    {
        private readonly DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();
        // GET: Admin/Hotel
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult DsHotels()
        {
            // Lấy danh sách khách sạn kèm theo thông tin thành phố từ bảng THANHPHO
         var hotels = db.HOTELs
        .Join(db.THANHPHOs, hotel => hotel.MATHANHPHO, city => city.MATHANHPHO,
              (hotel, city) => new Hotel
              {
                  ID_HOTEL = hotel.ID_HOTEL,
                  NAME_HOTEL = hotel.NAME_HOTEL,
                  ADDRESS = hotel.ADDRESS,
                  TENTHANHPHO = city.TENTHANHPHO, // Lấy tên thành phố
                  MIEUTA = hotel.MIEUTA,
                  CONTACT = hotel.CONTACT,
                  XEPHANG = hotel.XEPHANG,
                  MATHANHPHO = hotel.MATHANHPHO
              })
        .ToList();

    // Truyền dữ liệu vào View
    return View(hotels);
        }
        public ActionResult QuanLyPhong()
        {

            // Lấy danh sách phòng từ cơ sở dữ liệu
            var rooms = db.ROOMs.ToList();

            // Truyền danh sách phòng vào View
            return View(rooms);

        }
        public ActionResult QuanLyDatPhong()
        {

            // Lấy danh sách đặt phòng từ cơ sở dữ liệu
            var bookings = db.BOOKINGs.ToList();

            // Truyền danh sách đặt phòng vào View
            return View(bookings);

        }
        public ActionResult Details(string id)
        {
            // Lấy thông tin đơn đặt phòng theo ID
            var booking = db.BOOKINGs.FirstOrDefault(b => b.ID_BOOKING == id);

            if (booking == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin đặt phòng.";
                return RedirectToAction("QuanLyDatPhong");
            }

            // Truyền thông tin đơn đặt phòng vào View
            return View(booking);

        }

        public ActionResult Create()
        {
            // Lấy dữ liệu từ cơ sở dữ liệu
            var loaiPhongs = db.LOAIPHONGs.ToList();  // List of room types
            var dichVus = db.DICHVUs.ToList();  // List of services

            // Truyền vào ViewBag
            ViewBag.LoaiPhong = loaiPhongs;
            ViewBag.DichVu = dichVus;
            var thanhPhos = db.THANHPHOs.ToList();
            ViewBag.ThanhPhos = thanhPhos; // Danh sách thành phố
            

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BaiDangViewModel model, HttpPostedFileBase HotelImageFile, IEnumerable<HttpPostedFileBase> RoomImageFiles)
        {
            var userId = Session["ID_USERS"];
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Người dùng không tồn tại!";
                return RedirectToAction("Login", "DangNhap");
            }

            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == Convert.ToInt32(userId));
            if (user == null || string.IsNullOrEmpty(user.HOTEN) || string.IsNullOrEmpty(user.DIACHI) || user.BIRTHDAY == null || string.IsNullOrEmpty(user.EMAIL) || string.IsNullOrEmpty(user.PHONE))
            {
                TempData["ErrorMessage"] = "Bạn cần cập nhật thông tin cá nhân trước khi đăng bài.";
                return RedirectToAction("CapNhatThongTin", "User");
            }
            int selectedCityId = model.MATHANHPHO; // MATHANHPHO chứa mã thành phố đã chọn
            if (ModelState.IsValid)
            {
                try
                {
                    // Tạo khách sạn mới
                    var hotel = new HOTEL
                    {
                        ID_HOTEL = "HOTEL" + Guid.NewGuid().ToString().Substring(0, 10),
                        NAME_HOTEL = model.Hotel.NAME_HOTEL,
                        ADDRESS = model.Hotel.ADDRESS,
                        CONTACT = model.Hotel.CONTACT,
                        XEPHANG = model.Hotel.XEPHANG,
                        MATHANHPHO = model.MATHANHPHO,
                        MIEUTA = model.Hotel.MIEUTA
                    };

                    // Lưu hình ảnh khách sạn
                    if (HotelImageFile != null && HotelImageFile.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(HotelImageFile.FileName);
                        string path = Path.Combine(Server.MapPath("~/Content/img/"), fileName);
                        HotelImageFile.SaveAs(path);

                        var hotelImage = new HINHANH_HOTEL
                        {
                            ID_HOTEL = hotel.ID_HOTEL,
                            LINK = "/Content/img/" + fileName
                        };

                        hotel.HINHANH_HOTELs.Add(hotelImage);
                    }

                    db.HOTELs.InsertOnSubmit(hotel);  // Thêm khách sạn vào cơ sở dữ liệu

                    // Lưu thông tin phòng
                    foreach (var room in model.Rooms)
                    {
                        var roomView = new ROOM
                        {
                            ID_ROOMS = Guid.NewGuid().ToString().Substring(0, 10),
                            ID_HOTEL = hotel.ID_HOTEL,
                            ID_LOAIPHONG = room.ROOM_TYPE,
                            ID_DICHVU = room.ROOM_TYPE,
                            GIA = room.GIA,
                            SOLUONGNGUOI = room.SOLUONGNGUOI,
                            MIEUTA = room.MIEUTA,
                            TRANGTHAI = "available"
                        };

                        db.ROOMs.InsertOnSubmit(roomView);

                        // Lưu hình ảnh phòng
                        if (RoomImageFiles != null && RoomImageFiles.Any())
                        {
                            foreach (var roomImageFile in RoomImageFiles)
                            {
                                if (roomImageFile != null && roomImageFile.ContentLength > 0)
                                {
                                    string fileName = Path.GetFileName(roomImageFile.FileName);
                                    string path = Path.Combine(Server.MapPath("~/Content/img/room/"), fileName);
                                    roomImageFile.SaveAs(path);

                                    var roomImage = new HINHANH_PHONG
                                    {
                                        ID_ROOMS = roomView.ID_ROOMS,
                                        ID_HOTEL = hotel.ID_HOTEL,
                                        LINK = "~/Content/img/room/" + fileName
                                    };
                                    db.HINHANH_PHONGs.InsertOnSubmit(roomImage);
                                }
                            }
                        }
                    }

                    // Lưu bài đăng
                    var baiDang = new BAIDANG
                    {

                        ID_BAIDANG = Guid.NewGuid().ToString(),
                        ID_HOTEL = hotel.ID_HOTEL,
                        ID_NGDUNG = Convert.ToInt32(userId),
                        MOTA = model.BaiDang.MOTA,
                        MATHANHPHO = model.MATHANHPHO,  // Lưu mã thành phố
                        DIACHI = model.Hotel.ADDRESS,   // Lưu địa chỉ khách sạn
                        ID_ROOMS = model.Rooms.FirstOrDefault()?.ID_ROOMS
                    };

                    db.BAIDANGs.InsertOnSubmit(baiDang);

                    db.SubmitChanges();  // Lưu tất cả dữ liệu vào cơ sở dữ liệu

                    TempData["SuccessMessage"] = "Đăng bài thành công!";
                    return RedirectToAction("DsHotels", "AdminHotel");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Lỗi khi lưu dữ liệu: " + ex.Message;

                    // Truyền lại dữ liệu vào ViewBag để giữ dropdown
                    ViewBag.LoaiPhong = db.LOAIPHONGs.ToList();
                    ViewBag.DichVu = db.DICHVUs.ToList();
                    return View(model);
                }
            }

            ViewBag.LoaiPhong = db.LOAIPHONGs.ToList();
            ViewBag.DichVu = db.DICHVUs.ToList();

            TempData["ErrorMessage"] = "Dữ liệu không hợp lệ!";
            return View(model);
        }





        public ActionResult DsBaiDang()
        {
            // Lấy danh sách bài đăng kèm theo thông tin khách sạn và phòng
            var baiDangs = db.BAIDANGs
                .Join(db.HOTELs, baiDang => baiDang.ID_HOTEL, hotel => hotel.ID_HOTEL, (baiDang, hotel) => new { baiDang, hotel })
                .Join(db.THANHPHOs, combined => combined.hotel.MATHANHPHO, city => city.MATHANHPHO, (combined, city) => new { combined.baiDang, combined.hotel, city })
                .ToList();

            // Lấy thông tin phòng theo từng khách sạn
            var hotelRooms = db.ROOMs
                .GroupBy(r => r.ID_HOTEL)
                .ToDictionary(g => g.Key, g => g.Select(r => new RoomViewModel
                {
                    ID_ROOMS = r.ID_ROOMS,
                    ROOM_TYPE = r.ID_LOAIPHONG,
                    MIEUTA = r.MIEUTA,
                    GIA = r.GIA,
                    SOLUONGNGUOI = r.SOLUONGNGUOI,
                    TRANGTHAI = r.TRANGTHAI
                }).ToList());

            // Map kết quả bài đăng và khách sạn với thông tin bài đăng và các phòng
            var model = baiDangs.Select(item => new BaiDangViewModel
            {
                BaiDang = item.baiDang,  // Lấy thông tin bài đăng
                Hotel = new HotelViewModel
                {
                    ID_HOTEL = item.hotel.ID_HOTEL,
                    NAME_HOTEL = item.hotel.NAME_HOTEL,
                    ADDRESS = item.hotel.ADDRESS,
                    TENTHANHPHO = item.city.TENTHANHPHO, // Lấy tên thành phố
                    MIEUTA = item.hotel.MIEUTA,
                    CONTACT = item.hotel.CONTACT,
                    XEPHANG = (int)item.hotel.XEPHANG,
                    MATHANHPHO = item.hotel.MATHANHPHO,
                    // Đảm bảo có gán thông tin bài đăng vào Hotel
                    BaiDang = new BaiDangViewModel { BaiDang = item.baiDang }
                },
                Rooms = hotelRooms.ContainsKey(item.hotel.ID_HOTEL) ? hotelRooms[item.hotel.ID_HOTEL] : new List<RoomViewModel>()
            }).ToList();

            return View(model);
        }



        public ActionResult EditBaiDang(string idBaiDang)
        {
            // Tải thông tin bài đăng từ cơ sở dữ liệu
            var baiDang = db.BAIDANGs.FirstOrDefault(b => b.ID_BAIDANG == idBaiDang);

            if (baiDang == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy bài đăng!";
                return RedirectToAction("Index", "HomeAdmin");
            }

            // Lấy thông tin khách sạn và phòng
            var hotel = db.HOTELs.FirstOrDefault(h => h.ID_HOTEL == baiDang.ID_HOTEL);
            var rooms = db.ROOMs.Where(r => r.ID_HOTEL == baiDang.ID_HOTEL).ToList(); // Lấy tất cả các phòng của khách sạn

            if (hotel == null || rooms == null || rooms.Count == 0)
            {
                TempData["ErrorMessage"] = "Không tìm thấy khách sạn hoặc phòng!";
                return RedirectToAction("Index", "HomeAdmin");
            }

            // Lấy thông tin hình ảnh của khách sạn và phòng
            var hotelImages = db.HINHANH_HOTELs.Where(h => h.ID_HOTEL == hotel.ID_HOTEL).Select(h => h.LINK).ToList();
            var roomImages = rooms.Select(r => db.HINHANH_PHONGs.Where(ph => ph.ID_ROOMS == r.ID_ROOMS).Select(ph => ph.LINK).ToList()).ToList();

            // Tạo ViewModel và truyền vào View
            var model = new BaiDangViewModel
            {
                BaiDang = baiDang,
                Hotel = hotel,
                Rooms = rooms.Select(r => new RoomViewModel
                {
                    ID_ROOMS = r.ID_ROOMS,
                    ROOM_TYPE = r.ID_LOAIPHONG,
                    MIEUTA = r.MIEUTA,
                    GIA = r.GIA,
                    SOLUONGNGUOI = r.SOLUONGNGUOI,
                    TRANGTHAI = r.TRANGTHAI,
                    RoomImageLinks = roomImages.FirstOrDefault(imgs => imgs.Contains(r.ID_ROOMS)) // Lấy ảnh phòng tương ứng
                }).ToList(),
                MATHANHPHO = (int)hotel.MATHANHPHO,
                HotelImageLinks = hotelImages ?? new List<string>(),  // Gán giá trị mặc định nếu null
            };

            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditBaiDang(BaiDangViewModel model, HttpPostedFileBase HotelImageFile, IEnumerable<HttpPostedFileBase> RoomImageFiles)
        {
            if (ModelState.IsValid)
            {
                // Cập nhật bài đăng
                var baiDang = db.BAIDANGs.FirstOrDefault(b => b.ID_BAIDANG == model.BaiDang.ID_BAIDANG);
                if (baiDang != null)
                {
                    baiDang.MOTA = model.BaiDang.MOTA;

                    // Cập nhật thông tin khách sạn
                    var hotel = db.HOTELs.FirstOrDefault(h => h.ID_HOTEL == model.Hotel.ID_HOTEL);
                    if (hotel != null)
                    {
                        hotel.NAME_HOTEL = model.Hotel.NAME_HOTEL;
                        hotel.ADDRESS = model.Hotel.ADDRESS;
                        hotel.XEPHANG = model.Hotel.XEPHANG;
                        hotel.CONTACT = model.Hotel.CONTACT;
                    }

                    // Lưu hình ảnh khách sạn nếu có
                    if (HotelImageFile != null && HotelImageFile.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(HotelImageFile.FileName);
                        string serverPath = Server.MapPath("~/Content/img/");
                        if (!Directory.Exists(serverPath)) Directory.CreateDirectory(serverPath);
                        string hotelImagePath = Path.Combine(serverPath, fileName);
                        HotelImageFile.SaveAs(hotelImagePath);
                        hotelImagePath = "/Content/img/" + fileName;

                        // Cập nhật hoặc thêm hình ảnh khách sạn
                        var hotelImage = new HINHANH_HOTEL { ID_HOTEL = hotel.ID_HOTEL, LINK = hotelImagePath };
                        db.HINHANH_HOTELs.InsertOnSubmit(hotelImage);
                    }

                    // Cập nhật thông tin phòng
                    foreach (var room in model.Rooms)
                    {
                        var existingRoom = db.ROOMs.FirstOrDefault(r => r.ID_ROOMS == room.ID_ROOMS && r.ID_HOTEL == hotel.ID_HOTEL);
                        if (existingRoom != null)
                        {
                            existingRoom.MIEUTA = room.MIEUTA;
                            existingRoom.GIA = room.GIA;
                            existingRoom.SOLUONGNGUOI = room.SOLUONGNGUOI;
                            existingRoom.TRANGTHAI = room.TRANGTHAI;
                        }
                        else
                        {
                            // Nếu không tìm thấy phòng, tạo mới phòng
                            var newRoom = new ROOM
                            {
                                ID_ROOMS = Guid.NewGuid().ToString().Substring(0, 10),
                                ID_HOTEL = hotel.ID_HOTEL,
                                ID_LOAIPHONG = room.ROOM_TYPE,
                                GIA = room.GIA,
                                SOLUONGNGUOI = room.SOLUONGNGUOI,
                                MIEUTA = room.MIEUTA,
                                TRANGTHAI = room.TRANGTHAI
                            };
                            db.ROOMs.InsertOnSubmit(newRoom);
                        }

                        // Lưu hình ảnh phòng nếu có
                        if (RoomImageFiles != null)
                        {
                            foreach (var file in RoomImageFiles)
                            {
                                if (file != null && file.ContentLength > 0)
                                {
                                    string fileName = Path.GetFileName(file.FileName);
                                    string serverPath = Server.MapPath("~/Content/room_images/");
                                    if (!Directory.Exists(serverPath)) Directory.CreateDirectory(serverPath);
                                    string roomImagePath = Path.Combine(serverPath, fileName);
                                    file.SaveAs(roomImagePath);
                                    roomImagePath = "/Content/room_images/" + fileName;

                                    var roomImage = new HINHANH_PHONG
                                    {
                                        ID_ROOMS = room.ID_ROOMS,
                                        ID_HOTEL = hotel.ID_HOTEL,
                                        LINK = roomImagePath
                                    };
                                    db.HINHANH_PHONGs.InsertOnSubmit(roomImage);
                                }
                            }
                        }       
                    }

                    // Cập nhật bài đăng vào bảng BAIDANG
                    db.SubmitChanges();
                    TempData["SuccessMessage"] = "Cập nhật thành công!";
                    return RedirectToAction("DsBaiDang", "AdminHotel");
                }
            }

            // Trường hợp Model không hợp lệ
            ViewBag.ThanhPhos = db.THANHPHOs.ToList();
            return View(model);
        }

    }
}