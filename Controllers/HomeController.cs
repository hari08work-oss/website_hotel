using DA_LTW_DATPHONGKHACHSAN.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
namespace DA_LTW_DATPHONGKHACHSAN.Controllers
{
    public class HomeController : Controller
    {
        private readonly DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();
        // GET: Home
        public ActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userName = User.Identity.Name;

                var userInfo = GetUserInfo(userName);
                if (userInfo != null)
                {
                    // Nếu tìm thấy người dùng, gán thông tin vào ViewBag
                    ViewBag.UserName = userInfo.Name;
                    ViewBag.Email = userInfo.Email;
                    ViewBag.Phone = userInfo.Phone;
                }
                else
                {
                    // Nếu không tìm thấy, có thể chuyển hướng tới trang đăng nhập hoặc thông báo lỗi
                    ViewBag.Error = "Thông tin người dùng không hợp lệ.";
                }

                // Thêm phần lấy danh sách khách sạn nổi bật
                ViewBag.TopHotels = GetTopHotels();

                return View("TrangChu");
            }
            else
            {
                // Thêm phần lấy danh sách khách sạn nổi bật cho người dùng chưa đăng nhập
                ViewBag.TopHotels = GetTopHotels();

                return View("TrangChu");
            }
        }
        public ActionResult TrangChu()
        {
            ViewBag.ActivePage = "TrangChu";

            // Lấy danh sách khách sạn và thành phố
            var hotels = db.HOTELs.ToList();
            var cities = db.THANHPHOs.ToList();

            ViewBag.Hotels = hotels;
            ViewBag.Cities = cities;
            // Thêm phần lấy danh sách khách sạn nổi bật
            ViewBag.TopHotels = GetTopHotels();
            return View();
        }
        private List<TopHotelViewModel> GetTopHotels()
        {
            var topHotels = new List<TopHotelViewModel>();

            // Lấy danh sách khách sạn có xếp hạng cao
            var hotels = db.HOTELs
                .Where(h => h.XEPHANG >= 4)
                .Take(3)
                .ToList();

            foreach (var hotel in hotels)
            {
                // Lấy hình ảnh đầu tiên
                var hotelImage = db.HINHANH_HOTELs
                    .FirstOrDefault(img => img.ID_HOTEL == hotel.ID_HOTEL);

                // Lấy giá phòng thấp nhất
                var minRoomPrice = db.ROOMs
                    .Where(r => r.ID_HOTEL == hotel.ID_HOTEL)
                    .Min(r => r.GIA) ?? 0;

                // Tạo đối tượng TopHotelViewModel
                topHotels.Add(new TopHotelViewModel
                {
                    ID_HOTEL = hotel.ID_HOTEL,
                    NAME_HOTEL = hotel.NAME_HOTEL,
                    ImageLink = "~/Content/img/" + Path.GetFileName(hotelImage?.LINK ?? "default-hotel.jpg"),
                    RoomPrice = minRoomPrice,
                    MIEUTA = hotel.MIEUTA
                });
            }

            return topHotels;
        }
        private UserInfo GetUserInfo(string userName)
        {
            // Lấy thông tin tài khoản từ bảng ACCOUNTs
            var accountInfo = db.ACCOUNTs.FirstOrDefault(u => u.USERNAME == userName);

            if (accountInfo != null)
            {
                // Lấy thông tin người dùng từ bảng NGUOIDUNGs
                var nguoiDungInfo = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == accountInfo.ID_USERS);

                if (nguoiDungInfo != null)
                {
                    // Ánh xạ thông tin từ nguoiDungInfo sang UserInfo
                    UserInfo userInfo = new UserInfo
                    {
                        Name = nguoiDungInfo.HOTEN,
                        Email = nguoiDungInfo.EMAIL,
                        Phone = nguoiDungInfo.PHONE

                    };

                    return userInfo;
                }
            }

            return null;
        }


        // Giới thiệu này không biết là giới thiệu về gì 
        // Trang giới thiệu - hiển thị khách sạn nổi bật (5 sao)
        public ActionResult GioiThieu()
        {
            ViewBag.ActivePage = "GioiThieu";
            return View();
        }
        //liên hệ này không biết là liên hệ gì 
        // Liên hệ - xử lý phản hồi người dùng và thêm phản hồi vào cơ sở dữ liệu
        // GET: LienHe - This will render the contact form
        public ActionResult LienHe()
        {
            return View();
        }// POST: LienHe - This will handle the contact form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LienHePost(string name, string email, string phone, string message)
        {
            // Server-side validation
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                ViewBag.ErrorMessage = "Vui lòng điền đầy đủ thông tin.";
                return View("LienHe");
            }

            // Here you can add logic to save the message, or send an email
            // For example, you might log the message or call a service to handle it

            // Indicate success to the user
            ViewBag.SuccessMessage = "Tin nhắn của bạn đã được gửi thành công!";
            return View("LienHe");
        }
        public JsonResult GetCitySuggestions(string query)
        {
            // bảng THANHPHO
            var cities = db.THANHPHOs.Where(c => c.TENTHANHPHO.Contains(query)).Select(c => c.TENTHANHPHO).Distinct().ToList();

            return Json(cities, JsonRequestBehavior.AllowGet);

        }

    }
}