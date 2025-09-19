using DA_LTW_DATPHONGKHACHSAN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DA_LTW_DATPHONGKHACHSAN.Controllers
{
    public class UserController : Controller
    {
        private readonly DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();

        // GET: User - Trang chủ mặc định
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult TimKiem(string keyword, int? cityId, DateTime? checkInDate, DateTime? checkOutDate)
        {
            ViewBag.ActivePage = "TimKiem";

            // Khởi tạo truy vấn tìm kiếm
            var rooms = db.ROOMs.AsQueryable();

            // Điều kiện tìm kiếm theo từ khóa
            if (!string.IsNullOrEmpty(keyword))
            {
                rooms = rooms.Where(r => r.HOTEL.NAME_HOTEL.Contains(keyword) ||
                                         r.LOAIPHONG.TEN_LOAIPHONG.Contains(keyword));
            }

            // Điều kiện tìm kiếm theo thành phố
            if (cityId.HasValue)
            {
                rooms = rooms.Where(r => r.HOTEL.MATHANHPHO == cityId);
            }

            // Điều kiện tìm kiếm theo ngày nhận phòng và trả phòng
            if (checkInDate.HasValue && checkOutDate.HasValue)
            {
                rooms = rooms.Where(r => r.CHECKIN <= checkInDate.Value &&
                                         r.CHECKOUT >= checkOutDate.Value);
            }

            // Chuyển đổi kết quả thành danh sách và lưu vào ViewBag
            ViewBag.Rooms = rooms.ToList();


            if (Request.IsAjaxRequest())
            {
                return PartialView("_RoomSearchResults", ViewBag.Rooms);
            }


            return View();
        }
        
        public ActionResult ThongTinCaNhan()
        {

            // Get the user ID from session
            int userId = Convert.ToInt32(Session["ID_USERS"]);

            // Retrieve the user details from the database
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == userId);

            // If user details are not found, redirect to the page where they can enter their details
            if (user == null)
            {
                // Redirect to a page where the user can fill in their details
                return RedirectToAction("CapNhatThongTin", "User");
            }
            if (Session["BookingUrl"] != null)
            {
                string bookingUrl = Session["BookingUrl"].ToString();
                return Redirect(bookingUrl);  // Quay lại trang cũ
            }
            else
            {
                // Nếu không có URL lưu trong session, có thể chuyển hướng về trang mặc định
                return RedirectToAction("Index", "Home");
            }
            return View(user);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThongTinCaNhan(NGUOIDUNG updatedUser)
        {

            int userId = Convert.ToInt32(Session["ID_USERS"]);

            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == userId);


            if (user == null)
            {
                return RedirectToAction("CapNhatThongTin", "User");
            }


            user.HOTEN = updatedUser.HOTEN;
            user.EMAIL = updatedUser.EMAIL;
            user.PHONE = updatedUser.PHONE;
            user.DIACHI = updatedUser.DIACHI;
            user.BIRTHDAY = updatedUser.BIRTHDAY;


            db.SubmitChanges();


            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";

            if (Session["BookingUrl"] != null)
            {
                string bookingUrl = Session["BookingUrl"].ToString();
                return Redirect(bookingUrl);  // Quay lại trang cũ
            }
            else
            {
                // Nếu không có URL lưu trong session, có thể chuyển hướng về trang mặc định
                return RedirectToAction("Index", "Home");
            }

        }
        
        public ActionResult CapNhatThongTin()
        {
            // Check if the session is set for user ID
            if (Session["ID_USERS"] == null)
            {
                return RedirectToAction("Login", "DangNhap");
            }

            int userId = Convert.ToInt32(Session["ID_USERS"]);
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == userId);
            if (user == null)
            {
                return View(user);
            }
            return View();
            
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatThongTin(NGUOIDUNG updatedUser)
        {
            try
            {
                // Ensure the user is logged in
                if (Session["ID_USERS"] == null)
                {
                    return RedirectToAction("Login", "DangNhap"); // Redirect to login if not authenticated
                }

                if (!ModelState.IsValid)
                {
                    return View(updatedUser);
                }

                int userId = Convert.ToInt32(Session["ID_USERS"]);
                var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == userId);

                // If the user does not exist, create a new record for them
                if (user == null)
                {
                    user = new NGUOIDUNG
                    {
                        ID_USERS = userId, // Link to the account
                        HOTEN = updatedUser.HOTEN,
                        EMAIL = updatedUser.EMAIL,
                        PHONE = updatedUser.PHONE,
                        DIACHI = updatedUser.DIACHI,
                        BIRTHDAY = updatedUser.BIRTHDAY
                    };

                    db.NGUOIDUNGs.InsertOnSubmit(user); // Insert the new user record
                    db.SubmitChanges();

                    TempData["SuccessMessage"] = "Thông tin đã được tạo mới thành công!";
                }
                else
                {
                    // If the user exists, update their information
                    user.HOTEN = updatedUser.HOTEN;
                    user.EMAIL = updatedUser.EMAIL;
                    user.PHONE = updatedUser.PHONE;
                    user.DIACHI = updatedUser.DIACHI;
                    user.BIRTHDAY = updatedUser.BIRTHDAY;

                    db.SubmitChanges();

                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                }
                if (Session["BookingUrl"] != null)
                {
                    string bookingUrl = Session["BookingUrl"].ToString();
                    return Redirect(bookingUrl);  // Quay lại trang cũ
                }
                else
                {
                    // Nếu không có URL lưu trong session, có thể chuyển hướng về trang mặc định
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                // Log the error and show a friendly message
                TempData["ErrorMessage"] = "Đã xảy ra lỗi. Vui lòng thử lại.";
                return View(updatedUser);
            }
        }
        
        public ActionResult thayDoimatKhau()
        {
            // Trả về view để đổi mật khẩu
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult thayDoimatKhau(string currentPassword, string newPassword, string confirmPassword)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Lấy ID người dùng từ session
            int userId = Convert.ToInt32(Session["ID_USERS"]);
            var account = db.ACCOUNTs.FirstOrDefault(a => a.ID_USERS == userId);

            // Kiểm tra xem tài khoản có tồn tại không
            if (account == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng.";
                return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });
            }

            // Kiểm tra mật khẩu hiện tại có đúng không
            if (account.PASS != currentPassword)
            {
                TempData["ErrorMessage"] = "Mật khẩu hiện tại không đúng.";
                return View();
            }

            // Kiểm tra mật khẩu mới và xác nhận mật khẩu mới có khớp không
            if (newPassword != confirmPassword)
            {
                TempData["ErrorMessage"] = "Mật khẩu mới và xác nhận mật khẩu không khớp.";
                return View();
            }

            // Cập nhật mật khẩu mới
            account.PASS = newPassword;

            // Lưu thay đổi vào cơ sở dữ liệu
            db.SubmitChanges();

            TempData["SuccessMessage"] = "Cập nhật mật khẩu thành công!";
            return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });
        }

        public ActionResult donDat()
        {
            // Kiểm tra nếu người dùng chưa đăng nhập
            var userId = Convert.ToInt32(Session["ID_USERS"]);
            if (userId == null)
            {
                return RedirectToAction("Login", "DangNhap");
            }

            // Lấy danh sách đơn đặt của người dùng hiện tại
            var donDatList = db.DONDATs
                .Where(dd => dd.ID_NGDUNG == userId)
                .Select(dd => new DonDatViewModel
                {
                    ID_BOOKING = dd.ID_BOOKING,
                    CHECK_IN_DATE = dd.CHECK_IN_DATE,
                    CHECK_OUT_DATE = dd.CHECK_OUT_DATE,
                    TONGCONGGIA = dd.TONGCONGGIA,
                    ID_LOAIPHONG = dd.ID_LOAIPHONG,
                    ID_ROOMS = dd.ID_ROOMS,
                    ID_HOTEL = dd.ID_HOTEL
                })
                .ToList();

            // Truyền dữ liệu vào View
            return View(donDatList);
        }
        [HttpPost]
        public ActionResult CancelDonDat(string idBooking)
        {
            // Kiểm tra nếu người dùng chưa đăng nhập
            var userId = Session["ID_USERS"];
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để hủy đơn đặt phòng.";
                return RedirectToAction("Login", "DangNhap");
            }

            // Kiểm tra quyền sở hữu đơn đặt phòng
            var donDat = db.DONDATs.FirstOrDefault(dd => dd.ID_BOOKING == idBooking && dd.ID_NGDUNG == Convert.ToInt32(userId));
            if (donDat == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn đặt phòng hoặc bạn không có quyền hủy.";
                return RedirectToAction("donDat");
            }

            try
            {
                // Xóa đơn đặt phòng
                db.DONDATs.DeleteOnSubmit(donDat);

                // Xóa booking liên quan nếu cần
                var booking = db.BOOKINGs.FirstOrDefault(b => b.ID_BOOKING == idBooking);
                if (booking != null)
                {
                    db.BOOKINGs.DeleteOnSubmit(booking);
                }

                db.SubmitChanges();
                TempData["SuccessMessage"] = "Đơn đặt phòng đã được hủy thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi hủy đơn đặt phòng: " + ex.Message;
            }

            return RedirectToAction("donDat");
        }

    }
} 