using DA_LTW_DATPHONGKHACHSAN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DA_LTW_DATPHONGKHACHSAN.Areas.Admin.Controllers
{
    public class DashBoardAdminController : Controller
    {

        private DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();

        // GET: Admin/Dashboard
        public ActionResult Index()
        {
            // Lấy các số liệu cần thiết
            var totalHotels = db.HOTELs.Count(); // Tổng số khách sạn
            var totalRooms = db.ROOMs.Count(); // Tổng số phòng
            var totalBookings = db.BOOKINGs.Count(); // Tổng số đặt phòng
            var totalUsers = db.NGUOIDUNGs.Count(); // Tổng số người dùng

            // Lấy các đơn đặt phòng mới nhất
            var recentBookings = db.BOOKINGs.OrderByDescending(b => b.CHECK_IN_DATE).Take(5).ToList();

            // Truyền các dữ liệu vào View
            ViewBag.TotalHotels = totalHotels;
            ViewBag.TotalRooms = totalRooms;
            ViewBag.TotalBookings = totalBookings;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.RecentBookings = recentBookings;

            return View();
        }
        public ActionResult ThongKe()
        {

            // Tổng số khách sạn
            var totalHotels = db.HOTELs.Count();

            // Tổng số phòng
            var totalRooms = db.ROOMs.Count();

            // Tổng số người dùng
            var totalUsers = db.NGUOIDUNGs.Count();

            // Tổng số đặt phòng
            var totalBookings = db.BOOKINGs.Count();

            // Tổng doanh thu
            var totalRevenue = db.BOOKINGs.Where(b => b.TRANGTHAI == "confirmed").Sum(b => b.TONGCONGGIA);

            // Tổng số đặt phòng theo tháng (Xử lý trước trong controller)
            var bookingsByMonth = db.BOOKINGs
                       .Where(b => b.CHECK_IN_DATE.HasValue) // Kiểm tra có giá trị không
                       .GroupBy(b => b.CHECK_IN_DATE.Value.Month)  // Lấy Month sau khi chắc chắn có giá trị
                       .Select(group => new
                       {
                           Month = group.Key,
                           TotalBookings = group.Count(),
                           TotalRevenue = group.Sum(b => b.TONGCONGGIA)  // Tổng doanh thu theo tháng
                       })
                       .OrderBy(b => b.Month)
                       .ToList();

            // Truyền các dữ liệu vào ViewBag
            ViewBag.TotalHotels = totalHotels;
            ViewBag.TotalRooms = totalRooms;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalBookings = totalBookings;
            ViewBag.TotalRevenue = totalRevenue;

            // Truyền các tháng, số lượng đặt phòng và doanh thu dưới dạng danh sách đơn giản
            ViewBag.Months = bookingsByMonth.Select(b => "Tháng " + b.Month).ToList();
            ViewBag.TotalBookingsList = bookingsByMonth.Select(b => b.TotalBookings).ToList();
            ViewBag.TotalRevenueList = bookingsByMonth.Select(b => b.TotalRevenue).ToList();

            return View();

        }

    }
   
}