using DA_LTW_DATPHONGKHACHSAN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DA_LTW_DATPHONGKHACHSAN.Areas.Admin.Controllers
{
    public class AccountController : Controller
    {
        private readonly DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();

        // GET: Admin/QuanLyNguoiDung
        public ActionResult QuanLyNguoiDung()
        {
            // Lấy danh sách tất cả người dùng từ cơ sở dữ liệu
            var users = db.NGUOIDUNGs.ToList();

            // Trả về view với danh sách người dùng
            return View(users);
        }
        // GET: Admin/Edit
        public ActionResult Edit(int id)
        {
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_NGDUNG == id);
            if (user == null)
            {
                return HttpNotFound();
            }

            return View(user);
        }

        // POST: Admin/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NGUOIDUNG updatedUser)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedUser);
            }

            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_NGDUNG == updatedUser.ID_NGDUNG);
            if (user == null)
            {
                return HttpNotFound();
            }

            user.HOTEN = updatedUser.HOTEN;
            user.EMAIL = updatedUser.EMAIL;
            user.PHONE = updatedUser.PHONE;
            user.DIACHI = updatedUser.DIACHI;
            user.BIRTHDAY = updatedUser.BIRTHDAY;

            db.SubmitChanges();
            TempData["SuccessMessage"] = "Cập nhật thông tin người dùng thành công!";
            return RedirectToAction("QuanLyNguoiDung");
        }

        // GET: Admin/Delete
        public ActionResult Delete(int id)
        {
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_NGDUNG == id);
            if (user == null)
            {
                return HttpNotFound();
            }

            return View(user);
        }

        // POST: Admin/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_NGDUNG == id);
            if (user != null)
            {
                db.NGUOIDUNGs.DeleteOnSubmit(user);
                db.SubmitChanges();
                TempData["SuccessMessage"] = "Xóa người dùng thành công!";
            }

            return RedirectToAction("QuanLyNguoiDung");
        }
    }
}