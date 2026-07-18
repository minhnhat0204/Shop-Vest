using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shop_Vest.Models;

namespace Shop_Vest.Controllers
{
    public class ThongKeController : Controller
    {
        // GET: ThongKe
        QuanLyCuaHangDataContext db = new QuanLyCuaHangDataContext();
        public ActionResult ThongKe()
        {
            // 1. QUAN TRỌNG: Kiểm tra quyền Admin
            // Nếu chưa đăng nhập hoặc không phải admin thì đá về trang đăng nhập ngay
            if (Session["User"] == null || Session["Ten"]?.ToString().ToLower() != "admin")
            {
                return RedirectToAction("DangNhap", "DangNhap");
            }

            // 2. Tạo truy vấn (Query) nhưng chưa lấy dữ liệu về ngay
            // Việc này giúp tính toán SUM và COUNT trực tiếp dưới Database nhanh hơn nhiều
            var query = db.HOADONs.Where(n => n.TRANGTHAI == "Hoàn Thành");

            // 3. Tính toán số liệu thống kê
            // Dùng GetValueOrDefault(0) để nếu không có đơn nào thì trả về 0 thay vì lỗi null
            decimal tongDoanhThu = query.Sum(n => n.THANHTOAN).GetValueOrDefault(0);
            int soLuongDon = query.Count();

            // 4. Truyền dữ liệu thống kê qua ViewBag
            ViewBag.TongDoanhThu = tongDoanhThu;
            ViewBag.SoLuongDon = soLuongDon;

            // 5. Lấy danh sách chi tiết và sắp xếp ngày giảm dần
            // Lúc này lệnh SQL mới thực sự chạy và chỉ lấy những dòng cần thiết
            var danhSachHienThi = query.OrderByDescending(n => n.NGAYBAN).ToList();

            return View(danhSachHienThi);
        }
    }
}