using DA_LTW_DATPHONGKHACHSAN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace DA_LTW_DATPHONGKHACHSAN.Areas.Admin.Controllers
{
    public class HomeAdminController : Controller
    {
        private readonly DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();
        // GET: Admin/Home
        public ActionResult Index()
        {
            return View();
        }

        // Hiển thị thông tin cá nhân của Admin
        public ActionResult ThongTinCaNhanAdmin()
        {
            // Lấy ID người dùng từ session
            int userId = Convert.ToInt32(Session["ID_USERS"]);

            // Truy vấn thông tin người dùng từ bảng NGUOIDUNG
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == userId);

            // Kiểm tra xem người dùng có tồn tại không
            if (user == null)
            {
                // Nếu không tìm thấy, chuyển hướng đến trang cập nhật thông tin
                return RedirectToAction("CapNhatThongTinAdmin", "HomeAdmin", new { area = "Admin" });
            }

            // Trả về view với thông tin người dùng
            return View(user);
        }


        // Cập nhật thông tin người dùng (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThongTinCaNhanAdmin(NGUOIDUNG updatedUser)
        {
            // Lấy ID người dùng từ session
            int userId = Convert.ToInt32(Session["ID_USERS"]);

            // Truy vấn người dùng từ bảng NGUOIDUNG
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == userId);

            // Kiểm tra xem người dùng có tồn tại không
            if (user == null)
            {
                return RedirectToAction("CapNhatThongTinAdmin", "HomeAdmin", new { area = "Admin" });
            }

            // Cập nhật thông tin người dùng
            user.HOTEN = updatedUser.HOTEN;
            user.EMAIL = updatedUser.EMAIL;
            user.PHONE = updatedUser.PHONE;
            user.DIACHI = updatedUser.DIACHI;
            user.BIRTHDAY = updatedUser.BIRTHDAY;

            // Lưu thay đổi vào cơ sở dữ liệu
            db.SubmitChanges();

            // Hiển thị thông báo thành công
            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";

            // Chuyển hướng đến trang chủ của Admin
            return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });
        }

        // Cập nhật thông tin cá nhân nếu người dùng chưa có thông tin (GET)
        // Cập nhật thông tin cá nhân nếu người dùng chưa có thông tin (GET)
        public ActionResult CapNhatThongTinAdmin()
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


        // Cập nhật thông tin người dùng (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatThongTinAdmin(NGUOIDUNG updatedUser)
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

                // Redirect to the home page or any other page after success
                return RedirectToAction("Index", "HomeAdmin");
            }
            catch (Exception ex)
            {
                // Log the error and show a friendly message
                TempData["ErrorMessage"] = "Đã xảy ra lỗi. Vui lòng thử lại.";
                return View(updatedUser);
            }
        }


        // GET: Admin/Home/ChangePassword
        public ActionResult ChangePassword()
        {
            // Trả về view để đổi mật khẩu
            return View();
        }

        // POST: Admin/Home/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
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
        public ActionResult LogoutAdmin()
        {
            // Hủy bỏ phiên làm việc
            Session.Clear();
            FormsAuthentication.SignOut();
            return RedirectToAction("TrangChu", "Home", new { area = "" });
        }
    }
}