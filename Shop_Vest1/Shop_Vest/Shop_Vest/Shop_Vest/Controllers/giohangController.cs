using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shop_Vest.Models;

namespace Shop_Vest.Controllers
{
    public class giohangController : Controller
    {
        // Khai báo kết nối cơ sở dữ liệu
        QuanLyCuaHangDataContext db = new QuanLyCuaHangDataContext();

        // =========================================================================
        // 1. ACTION HIỂN THỊ GIỎ HÀNG 
        // =========================================================================
        public ActionResult Viewdanhsachgiohang()
        {
            danhsachgiohang danhsachgiohang = (danhsachgiohang)Session["danhsachgiohang"];

            if ((danhsachgiohang == null || danhsachgiohang.list.Count == 0) && TempData["CartBackup"] != null)
            {
                danhsachgiohang = (danhsachgiohang)TempData["CartBackup"];
                Session["danhsachgiohang"] = danhsachgiohang;
                TempData["ThongBao"] = "Giỏ hàng đã được khôi phục.";
                TempData["LoaiThongBao"] = "success";
            }
            else if (danhsachgiohang == null)
            {
                danhsachgiohang = new danhsachgiohang();
            }

            return View(danhsachgiohang);
        }

        // =========================================================================
        // 2. ACTION GỌI VIEW XÁC NHẬN THANH TOÁN (ACTION GET)
        // =========================================================================
        public ActionResult Checkout()
        {
            var taiKhoan = (Shop_Vest.Models.DANGNHAP)Session["User"];
            if (taiKhoan == null)
            {
                TempData["ReturnUrl"] = Url.Action("Checkout", "giohang");
                return RedirectToAction("DangNhap", "DangNhap");
            }

            var khachHangDN = db.DANGNHAPs.FirstOrDefault(d => d.EMAIL == taiKhoan.EMAIL);
            var khachHang = db.KHACHHANGs.FirstOrDefault(k => k.EMAIL == taiKhoan.EMAIL);
            ViewBag.KhachHangInfo = khachHang;

            danhsachgiohang cart = (danhsachgiohang)Session["danhsachgiohang"];

            if (cart == null || cart.list.Count == 0)
            {
                TempData["ThongBao"] = "Giỏ hàng rỗng, không thể thanh toán.";
                TempData["LoaiThongBao"] = "warning";
                return RedirectToAction("Viewdanhsachgiohang", "giohang");
            }
            TempData["CartBackup"] = cart;
            TempData.Keep("CartBackup");

            return View("PaymentConfirm", cart);
        }

        // =========================================================================
        // 3. ACTION XỬ LÝ THANH TOÁN (ACTION POST)
        // =========================================================================
        [HttpPost]
        public ActionResult PaymentConfirm(FormCollection f)
        {
            // 1. Kiểm tra đăng nhập
            var taiKhoan = (Shop_Vest.Models.DANGNHAP)Session["User"];
            if (taiKhoan == null)
            {
                return RedirectToAction("DangNhap", "DangNhap");
            }

            // 2. Kiểm tra giỏ hàng
            danhsachgiohang cart = (danhsachgiohang)Session["danhsachgiohang"];

            if (cart == null || cart.list.Count == 0)
            {
                TempData["ThongBao"] = "Lỗi: Không có sản phẩm nào trong giỏ hàng để thanh toán.";
                TempData["LoaiThongBao"] = "error";
                return RedirectToAction("Viewdanhsachgiohang", "giohang");
            }

            // 3. Lấy thông tin khách hàng từ DB
            var khachHang = db.KHACHHANGs.FirstOrDefault(k => k.EMAIL == taiKhoan.EMAIL);
            if (khachHang == null)
            {
                TempData["ThongBao"] = "Lỗi: Không tìm thấy thông tin khách hàng.";
                TempData["LoaiThongBao"] = "error";
                return RedirectToAction("Viewdanhsachgiohang", "giohang");
            }

            // 4. Lấy thông tin từ form
            string address = f["Address"];
            string provinceText = f["ProvinceText"];
            string districtText = f["DistrictText"];
            string wardText = f["WardText"];
            string note = f["Note"];
            string deliveryTime = f["DeliveryTime"];

            // Thông tin thanh toán
            string paymentMethod = f["PaymentMethod"]; // "bank" hoặc "cod"
            string bankName = f["BankName"];
            string accountNumber = f["AccountNumber"];
            string accountHolder = f["AccountHolder"];

            // 5. Tạo địa chỉ đầy đủ (kèm thông tin thanh toán và ghi chú)
            string fullAddress = $"{address}, {wardText}, {districtText}, {provinceText}";

            // Thêm thông tin thanh toán vào địa chỉ (vì không có cột riêng)
            if (paymentMethod == "bank")
            {
                fullAddress += $" | PT: Chuyển khoản - {bankName} - STK: {accountNumber} - {accountHolder}";
            }
            else
            {
                fullAddress += " | PT: COD";
            }

            if (!string.IsNullOrEmpty(deliveryTime))
            {
                fullAddress += $" | Thời gian nhận: {deliveryTime}";
            }

            if (!string.IsNullOrEmpty(note))
            {
                fullAddress += $" | Ghi chú: {note}";
            }

            // 6. Tính toán tổng tiền
            const decimal phiVanChuyen = 30000;
            decimal tongTienHang = (decimal)cart.tongThanhTien();
            decimal tongThanhToan = tongTienHang + phiVanChuyen;

            try
            {
                // 7. Tạo Hóa Đơn cho từng sản phẩm trong giỏ hàng
                List<int> danhSachMaHD = new List<int>();

                foreach (var item in cart.list)
                {
                    HOADON hoaDon = new HOADON
                    {
                        MAKH = khachHang.MAKH,
                        MASP = item.masp,
                        NGAYBAN = DateTime.Now,
                        THANHTOAN = item.thanhtien + (phiVanChuyen / cart.list.Count), // Chia đều phí ship
                        TRANGTHAI = paymentMethod == "bank" ? "Chờ Thanh Toán" : "Chờ Xác Nhận",
                        DIACHI = fullAddress
                    };

                    db.HOADONs.InsertOnSubmit(hoaDon);
                    db.SubmitChanges();

                    danhSachMaHD.Add(hoaDon.MAHD);

                    // 8. Lưu Chi Tiết Hóa Đơn
                    CHITIETHOADON chiTiet = new CHITIETHOADON
                    {
                        MAHD = hoaDon.MAHD,
                        MAKH = khachHang.MAKH,
                        MASP = item.masp,
                        GIASP = item.gia,
                        SOLUONG = item.soluong,
                        TONGTIEN = item.thanhtien
                    };

                    db.CHITIETHOADONs.InsertOnSubmit(chiTiet);
                }

                db.SubmitChanges();

                // 9. Xóa giỏ hàng
                Session["danhsachgiohang"] = null;

                // 10. Thông báo thành công
                string danhSachMa = string.Join(", ", danhSachMaHD.Select(m => "#" + m));

                if (paymentMethod == "bank")
                {
                    TempData["ThongBao"] = $"Đặt hàng thành công! Vui lòng chuyển khoản {tongThanhToan:N0}đ vào {bankName}. Mã đơn hàng: {danhSachMa}";
                }
                else
                {
                    TempData["ThongBao"] = $"Đặt hàng thành công! Vui lòng chuẩn bị {tongThanhToan:N0}đ khi nhận hàng. Mã đơn hàng: {danhSachMa}";
                }
                TempData["LoaiThongBao"] = "success";

                // Chuyển đến trang thành công với mã đơn hàng đầu tiên
                return RedirectToAction("DatHangThanhCong", "giohang", new { maHd = danhSachMaHD.First() });
            }
            catch (Exception ex)
            {
                TempData["ThongBao"] = "Lỗi khi tạo đơn hàng: " + ex.Message;
                TempData["LoaiThongBao"] = "error";
                return RedirectToAction("Checkout", "giohang");
            }
        }

        // =========================================================================
        // CÁC ACTION QUẢN LÝ GIỎ HÀNG KHÁC (ĐÃ HOÀN TÁC LOGIC ĐĂNG NHẬP)
        // =========================================================================

        public ActionResult AddToCart(int id, string url, string size = "M")
        {
            danhsachgiohang danhsachgiohang = (danhsachgiohang)Session["danhsachgiohang"];
            if (danhsachgiohang == null) danhsachgiohang = new danhsachgiohang();

            int result = danhsachgiohang.Them(id);

            if (result == 1)
            {
                Session["danhsachgiohang"] = danhsachgiohang;
            }
            else
            {
                TempData["ThongBao"] = "Lỗi không thêm được sản phẩm vào giỏ hàng!";
                TempData["LoaiThongBao"] = "error";
            }
            return Redirect(url);
        }

        public ActionResult RemoveFromCart(int id)
        {
            danhsachgiohang danhsachgiohang = (danhsachgiohang)Session["danhsachgiohang"];
            if (danhsachgiohang == null) return RedirectToAction("Viewdanhsachgiohang", "giohang");
            // ... (Logic xóa và thông báo) ...
            return RedirectToAction("Viewdanhsachgiohang", "giohang");
        }

        public ActionResult UpdateSL(int id, int type)
        {
            // 1. Lấy giỏ hàng từ Session (Dùng đúng key "danhsachgiohang")
            danhsachgiohang cart = (danhsachgiohang)Session["danhsachgiohang"];

            // Nếu giỏ hàng chưa có thì tạo mới để tránh lỗi null
            if (cart == null)
            {
                cart = new danhsachgiohang();
            }

            // 2. Xử lý Tăng hoặc Giảm
            // type = 1 là Tăng (+), type = -1 là Giảm (-)
            if (type == 1)
            {
                cart.Them(id); // Gọi từ biến 'cart'
            }
            else if (type == -1)
            {
                cart.Giam(id); // Gọi từ biến 'cart'
            }

            // 3. Cập nhật lại Session
            Session["danhsachgiohang"] = cart;

            // 4. Load lại trang giỏ hàng để cập nhật lại Tổng tiền hiển thị
            return RedirectToAction("Viewdanhsachgiohang", "giohang");
        }

        [HttpPost]
        public ActionResult UpdateCartAjax(int masp, int soluongmoi)
        {
            danhsachgiohang danhsachgiohang = (danhsachgiohang)Session["danhsachgiohang"];

            if (danhsachgiohang == null)
            {
                return Json(new { success = false, message = "Giỏ hàng không tồn tại." });
            }

            int result = danhsachgiohang.CapNhatSL(masp, soluongmoi);

            if (result == 1)
            {
                // Lấy lại tổng tiền hàng và tổng thanh toán mới
                var tongThanhTienSP = danhsachgiohang.list.FirstOrDefault(x => x.masp == masp)?.thanhtien ?? 0;
                var tongToanBo = danhsachgiohang.tongThanhTien();
                const decimal phiVanChuyen = 30000;

                // Trả về dữ liệu JSON
                return Json(new
                {
                    success = true,
                    masp = masp,
                    TongThanhTienSP = tongThanhTienSP.ToString("N0"),
                    TongTienHangMoi = tongToanBo.ToString("N0"),
                    TongThanhToanMoi = (tongToanBo + phiVanChuyen).ToString("N0")
                });
            }
            else
            {
                return Json(new { success = false, message = "Cập nhật thất bại hoặc số lượng không hợp lệ." });
            }
        }
        public ActionResult DatHangThanhCong(int maHd)
        {
            QuanLyCuaHangDataContext db = new QuanLyCuaHangDataContext();
            var hoaDon = db.HOADONs.FirstOrDefault(h => h.MAHD == maHd);

            if (hoaDon == null)
            {
                return RedirectToAction("SanPham", "TrangChu");
            }

            ViewBag.HoaDon = hoaDon;
            return View();
        }

      
    }
}