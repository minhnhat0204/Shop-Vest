using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shop_Vest.Models;

namespace Shop_Vest.Controllers
{
    public class QuanTriController : Controller
    {
        QuanLyCuaHangDataContext db = new QuanLyCuaHangDataContext();

        // ========== QUẢN LÝ & THỐNG KÊ ĐƠN HÀNG ==========
        // Chức năng: Xem danh sách, lọc theo trạng thái (Hoàn thành, Đã hủy, Chờ xác nhận...)
        public ActionResult ThongKeDonHang(string trangThai = "", string timKiem = "", DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            // 1. Kiểm tra quyền Admin
            if (Session["User"] == null || Session["Ten"]?.ToString().ToLower() != "admin")
            {
                TempData["ThongBao"] = "Bạn không có quyền truy cập!";
                TempData["LoaiThongBao"] = "error";
                return RedirectToAction("DangNhap", "DangNhap");
            }

            // 2. Tạo query cơ bản (Chưa thực thi query ngay để tối ưu hiệu suất)
            // Join bảng Hóa Đơn và Khách Hàng
            var query = from hd in db.HOADONs
                        join kh in db.KHACHHANGs on hd.MAKH equals kh.MAKH into khGroup
                        from kh in khGroup.DefaultIfEmpty()
                            // SỬA ĐOẠN NÀY: Dùng class vừa tạo thay vì new { ... }
                        select new DonHangViewModel
                        {
                            HoaDon = hd,
                            TenKH = kh != null ? kh.TENKH : "Khách vãng lai",
                            SdtKH = kh != null ? kh.SDT : "N/A",
                            NgayBan = hd.NGAYBAN
                        };
            // ... các đoạn code lọc (Where) giữ nguyên ...
            // 3. Áp dụng các bộ lọc (Filter)

            // Lọc theo trạng thái (Vd: Xem đơn 'Hoàn Thành', 'Đã Hủy', 'Chờ Xác Nhận')
            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(x => x.HoaDon.TRANGTHAI == trangThai);
            }

            // Lọc theo từ khóa (Mã HĐ, Tên KH, SĐT)
            if (!string.IsNullOrEmpty(timKiem))
            {
                // Lưu ý: .ToString() trong LINQ to SQL có thể gây lỗi tùy phiên bản, 
                // tốt nhất là tìm kiếm chuỗi hoặc convert mã đơn hàng ở client nếu cần.
                query = query.Where(x =>
                    x.TenKH.Contains(timKiem) ||
                    x.SdtKH.Contains(timKiem)
                );
            }

            // Lọc theo ngày
            if (tuNgay.HasValue)
            {
                query = query.Where(x => x.NgayBan >= tuNgay.Value);
            }
            if (denNgay.HasValue)
            {
                // Mẹo: Lấy đến cuối ngày của ngày được chọn (23:59:59)
                var endOfDay = denNgay.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(x => x.NgayBan <= endOfDay);
            }

            // 4. Sắp xếp giảm dần theo ngày bán
            query = query.OrderByDescending(x => x.NgayBan);

            // 5. Thống kê số liệu (Tính toán TRƯỚC khi filter hoặc SAU khi filter tùy nhu cầu)
            // Ở đây mình tính trên TOÀN BỘ dữ liệu gốc để dashboard luôn hiện tổng quan đúng
            var allOrders = db.HOADONs.ToList();
            ViewBag.TongDonHang = allOrders.Count;
            ViewBag.TongDoanhThu = allOrders
                                            .Where(h => h.TRANGTHAI == "Hoàn Thành")
                                            .Sum(h => h.THANHTOAN.GetValueOrDefault(0));
            ViewBag.ChoXacNhan = allOrders.Count(h => h.TRANGTHAI == "Chờ Xác Nhận");
            ViewBag.ChoThanhToan = allOrders.Count(h => h.TRANGTHAI == "Chờ Thanh Toán");
            ViewBag.DaHuy = allOrders.Count(h => h.TRANGTHAI == "Đã Hủy");

            // Truyền lại giá trị filter để View hiển thị lại
            ViewBag.TrangThaiFilter = trangThai;
            ViewBag.TimKiemFilter = timKiem;
            ViewBag.TuNgayFilter = tuNgay;
            ViewBag.DenNgayFilter = denNgay;

            // 6. Thực thi query và trả về View
            var result = query.ToList();
            return View(result);
        }

        // ========== CẬP NHẬT TRẠNG THÁI (LOGIC QUAN TRỌNG) ==========
        [HttpPost]
        public JsonResult CapNhatTrangThai(int maHD, string trangThai)
        {
            try
            {
                // Kiểm tra quyền Admin
                if (Session["User"] == null || Session["Ten"]?.ToString().ToLower() != "admin")
                {
                    return Json(new { success = false, message = "Bạn không có quyền thực hiện thao tác này!" });
                }

                var hoaDon = db.HOADONs.FirstOrDefault(h => h.MAHD == maHD);
                if (hoaDon == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng!" });
                }

                string trangThaiHienTai = hoaDon.TRANGTHAI;

                // --- LOGIC XỬ LÝ TRẠNG THÁI ---

                // 1. Nếu đơn hàng đã kết thúc (Hoàn Thành hoặc Đã Hủy) -> KHÔNG cho sửa nữa
                if (trangThaiHienTai == "Hoàn Thành" || trangThaiHienTai == "Đã Hủy")
                {
                    return Json(new { success = false, message = "Đơn hàng đã kết thúc (" + trangThaiHienTai + "), không thể thay đổi trạng thái!" });
                }

                // 2. Nếu đơn đang "Chờ Xác Nhận"
                if (trangThaiHienTai == "Chờ Xác Nhận")
                {
                    // Chỉ cho phép chuyển sang "Hoàn Thành" hoặc "Đã Hủy"
                    if (trangThai != "Hoàn Thành" && trangThai != "Đã Hủy")
                    {
                        return Json(new { success = false, message = "Đơn chờ xác nhận chỉ có thể duyệt thành 'Hoàn Thành' hoặc 'Đã Hủy'!" });
                    }
                }

                // 3. Cập nhật trạng thái
                hoaDon.TRANGTHAI = trangThai;
                db.SubmitChanges();

                return Json(new { success = true, message = "Cập nhật trạng thái thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        // ========== XEM CHI TIẾT ĐƠN HÀNG ==========
        public ActionResult ChiTietDonHang(int maHD)
        {
            if (Session["User"] == null || Session["Ten"]?.ToString().ToLower() != "admin")
            {
                return RedirectToAction("DangNhap", "DangNhap");
            }

            var hoaDon = db.HOADONs.FirstOrDefault(h => h.MAHD == maHD);
            if (hoaDon == null)
            {
                TempData["ThongBao"] = "Không tìm thấy đơn hàng!";
                TempData["LoaiThongBao"] = "error";
                return RedirectToAction("ThongKeDonHang");
            }

            // Lấy chi tiết sản phẩm trong đơn
            var chiTiet = (from ct in db.CHITIETHOADONs
                           join sp in db.SANPHAMs on ct.MASP equals sp.MASP
                           where ct.MAHD == maHD
                           select new
                           {
                               TenSP = sp.TENSP,
                               AnhSP = sp.HINHANH,
                               SoLuong = ct.SOLUONG,
                               DonGia = ct.GIASP,
                               ThanhTien = ct.TONGTIEN,
                           }).ToList();

            ViewBag.ChiTiet = chiTiet;
            return View(hoaDon);
        }
    }
}