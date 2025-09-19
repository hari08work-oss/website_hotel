using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DA_LTW_DATPHONGKHACHSAN.Models;
namespace DA_LTW_DATPHONGKHACHSAN.Controllers
{
    public class DangNhapController : Controller
    {

        private readonly DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();

        // GET: DN
        public ActionResult Index()
        {
            return RedirectToAction("DangNhap");
        }

        public ActionResult Login()
        {
            // Kiểm tra nếu có referrer URL để quay lại sau khi đăng nhập
            string returnUrl = Request.QueryString["returnUrl"];
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public ActionResult Login(ACCOUNT model, string returnUrl)
        {
            // Kiểm tra tài khoản với tên đăng nhập và mật khẩu trong cơ sở dữ liệu
            var account = db.ACCOUNTs.FirstOrDefault(a => a.USERNAME == model.USERNAME && a.PASS == model.PASS);

            if (account == null)
            {
                ViewBag.ErrorMessage = "Sai tên đăng nhập hoặc mật khẩu.";
                return View();
            }
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);  // Quay lại phòng đang đặt
            }

            // Lưu thông tin vào Session sau khi đăng nhập thành công
            Session["ID_USERS"] = account.ID_USERS;
            Session["USERNAME"] = account.USERNAME;
            Session["ROLE"] = account.ROLE; // Có thể thêm vai trò để phân quyền

            // Chuyển hướng đến trang chủ sau khi đăng nhập thành công
            return RedirectToAction("Index", "Home");
        }

        private ACCOUNT ValidateUser(string username, string password)
        {
            // Kiểm tra thông tin đăng nhập
            return db.ACCOUNTs.FirstOrDefault(u => u.USERNAME == username && u.PASS == password);
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string username, string password, string email)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem tài khoản đã tồn tại chưa
                var existingUser = db.ACCOUNTs.FirstOrDefault(a => a.USERNAME == username);
                if (existingUser != null)
                {
                    ViewBag.ErrorMessage = "Tài khoản đã tồn tại.";
                    return View();
                }

                // Tạo tài khoản mới
                var newAccount = new ACCOUNT
                {
                    USERNAME = username,
                    PASS = password, // Bạn có thể mã hóa mật khẩu trước khi lưu
                    EMAIL = email,
                    ROLE = "User" // Mặc định là User
                };

                db.ACCOUNTs.InsertOnSubmit(newAccount);
                db.SubmitChanges();

                // Tạo thông tin cá nhân cho người dùng
                var newUser = new NGUOIDUNG
                {
                    ID_USERS = newAccount.ID_USERS // Tạo mối quan hệ với tài khoản
                };

                db.NGUOIDUNGs.InsertOnSubmit(newUser);
                db.SubmitChanges();

                // Chuyển hướng đến trang cập nhật thông tin cá nhân
                return RedirectToAction("CapNhatThongTin", "User");
            }

            return View();
        }



        public ActionResult Logout()
        {
            // Hủy bỏ phiên làm việc
            Session.Clear();
            FormsAuthentication.SignOut();
            return RedirectToAction("TrangChu", "Home", new {area=""});
        }
    }
}
