using DA_LTW_DATPHONGKHACHSAN.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DA_LTW_DATPHONGKHACHSAN.Controllers
{
    public class PayController : Controller
    {
        DatPhongKhachSanDataContext db = new DatPhongKhachSanDataContext();
        public ActionResult Index(string id)
        {
            // lấy về thông tin khách sạn và phòng , người đăng nhập để hiển thị ra form theo id khách sạn
            var hotels = db.HOTELs
               .FirstOrDefault(h => h.ID_HOTEL == id);
            var r = db.ROOMs
            .FirstOrDefault(h => h.ID_HOTEL == id);


            Hotel hotel = new Hotel
            {
                ID_HOTEL = hotels.ID_HOTEL,
                NAME_HOTEL = hotels.NAME_HOTEL,
            };

            Room room = new Room
            {
                ID_HOTEL = hotels.ID_HOTEL,
                ID_ROOMS = r.ID_ROOMS,
                GIA = r.GIA,

            };
            var user = Convert.ToInt32(Session["ID_NGDUNG"]);

            // chưa đăng nhập thì trở về ĐN
            if (user == null)
            {
                return RedirectToAction("Login", "DangNhap");
            }
            var nguoidung = db.NGUOIDUNGs.FirstOrDefault(x => x.ID_NGDUNG == user);

            var model = new PaymentViewModel
            {
                CustomerName = nguoidung.HOTEN,
                Email = nguoidung.EMAIL,
                Phone = nguoidung.PHONE,
                /* Products = new List<Product>
                 {
                     new Product { Name = "" },
                     new Product { Name = " "}
                 }*/
                hotel = hotel,
                ROOM = room
            };
            ThemVaoGio(id);

            return View(model);
        }
        public ActionResult Invoice(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return HttpNotFound();
            }

            var invoice = db.HOADONs.FirstOrDefault(i => i.MAHD == id);
            if (invoice == null)
            {
                return HttpNotFound();
            }

            var booking = db.BOOKINGs.FirstOrDefault(b => b.ID_BOOKING == invoice.ID_BOOKING);
            var room = db.ROOMs.FirstOrDefault(r => r.ID_ROOMS == booking.ID_ROOMS);
            var hotel = db.HOTELs.FirstOrDefault(h => h.ID_HOTEL == booking.ID_HOTEL);
            var user = db.NGUOIDUNGs.FirstOrDefault(u => u.ID_USERS == booking.ID_NGDUNG);

            var model = new Invoice
            {
                MAHD = invoice.MAHD,
                CheckInDate = invoice.CHECK_IN_DATE,
                CheckOutDate = invoice.CHECK_OUT_DATE,
                Status = invoice.TRANGTHAI,
                HotelName = hotel.NAME_HOTEL,
                RoomNumber = room.ID_ROOMS,
                CustomerName = user.HOTEN,
                TotalAmount = room.GIA,
                Email = user.EMAIL,
                Phone = user.PHONE

            };

            return View(model);
        }

        [HttpPost]
        public ActionResult GenerateInvoice(PaymentViewModel model)
        {
            var user = Convert.ToInt32(Session["ID_NGDUNG"]);
            if (user == null)
            {
                return RedirectToAction("Login", "DangNhap");
            }
            var payment = GetGioHang();
            if (ModelState.IsValid)
            {
                DateTime dateTime = DateTime.Now;

                var nguoidung = db.NGUOIDUNGs.FirstOrDefault(x => x.ID_NGDUNG == user);
                var hotel = db.HOTELs.FirstOrDefault(h => h.ID_HOTEL == payment.hotel.ID_HOTEL);
                var room = db.ROOMs.FirstOrDefault(h => h.ID_HOTEL == payment.hotel.ID_HOTEL);


                if (hotel == null)
                {
                    ModelState.AddModelError("", "Không tìm thấy khách sạn.");
                    return View("Index", model);
                }

                // Tạo booking và hóa đơn
                string bookingId = dateTime.Minute.ToString() + dateTime.Second.ToString();
                var booking = new BOOKING
                {
                    ID_BOOKING = bookingId,
                    CHECK_IN_DATE = DateTime.Now,
                    CHECK_OUT_DATE = DateTime.Now,
                    TRANGTHAI = "Đã thanh toán",
                    ID_HOTEL = hotel.ID_HOTEL,
                    ID_NGDUNG = nguoidung.ID_NGDUNG,
                    ID_ROOMS = room.ID_ROOMS,
                };

                var invoice = new HOADON
                {
                    MAHD = dateTime.Second.ToString(),
                    ID_BOOKING = bookingId,
                    CHECK_IN_DATE = DateTime.Now,
                    CHECK_OUT_DATE = DateTime.Now,
                    TRANGTHAI = "Đã thanh toán",

                };

                // Thêm booking và hóa đơn vào cơ sở dữ liệu
                db.BOOKINGs.InsertOnSubmit(booking);
                db.HOADONs.InsertOnSubmit(invoice);
                db.SubmitChanges();

                TempData["SuccessMessage"] = "Thanh toán thành công!";
                return RedirectToAction("Invoice", "Payment", new { id = invoice.MAHD });
            }

            return View("Index", model);
        }
        public PaymentViewModel GetGioHang()
        {
            var session = Session["payment"] as string;
            if (session == null)
            {
                return new PaymentViewModel();
            }
            return JsonConvert.DeserializeObject<PaymentViewModel>(session);
        }
        private void SaveGioHang(PaymentViewModel payment)
        {
            Session["payment"] = JsonConvert.SerializeObject(payment);
        }

        public ActionResult ThemVaoGio(string SanPhamID)
        {
            /* var userData = Session["user"] as string;
             if (userData == null)
             {

                 return RedirectToAction("Index", "Login"); 
             }*/
            var hotels = db.HOTELs
           .FirstOrDefault(h => h.ID_HOTEL == SanPhamID);
            var r = db.ROOMs
            .FirstOrDefault(h => h.ID_HOTEL == SanPhamID);


            Hotel hotel = new Hotel
            {
                ID_HOTEL = hotels.ID_HOTEL,
                NAME_HOTEL = hotels.NAME_HOTEL,
            };

            Room room = new Room
            {
                ID_HOTEL = hotels.ID_HOTEL,
                ID_ROOMS = r.ID_ROOMS

            };
            var newItem = new PaymentViewModel()
            {
                CustomerName = " ",
                Email = "",
                Phone = " ",
                /* Products = new List<Product>
                 {
                     new Product { Name = "" },
                     new Product { Name = " "}
                 }*/
                hotel = hotel,
                ROOM = room,
            };


            SaveGioHang(newItem);

            return Redirect(Request.Headers["Referer"].ToString());
        }   
    }
}