using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shop_Vest.Models;

namespace Shop_Vest.Controllers
{
    public class DangNhapController : Controller
    {
        QuanLyCuaHangDataContext db = new QuanLyCuaHangDataContext();

        // =========================================================================
        // ĐĂNG KÝ
        // =========================================================================
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(DANGNHAP kh, string NhapLaiMatKhau)
        {
            // Kiểm tra trùng email
            var checkEmail = db.DANGNHAPs.FirstOrDefault(x => x.EMAIL == kh.EMAIL);
            if (checkEmail != null)
            {
                ViewBag.ThongBao = "Email đã được đăng ký!";
                return View();
            }

            // Kiểm tra nhập lại mật khẩu
            if (kh.MATKHAU != NhapLaiMatKhau)
            {
                ViewBag.ThongBao = "Mật khẩu nhập lại không khớp!";
                return View();
            }

            // 1. TẠO TÀI KHOẢN DANGNHAP
            DANGNHAP newDN = new DANGNHAP()
            {
                EMAIL = kh.EMAIL.Trim().ToLower(),
                MATKHAU = kh.MATKHAU.Trim(),
                QUYEN = "Khách hàng"
            };
            db.DANGNHAPs.InsertOnSubmit(newDN);

            // 2. TẠO THÔNG TIN KHACHHANG
            KHACHHANG newKH = new KHACHHANG
            {
                TENKH = "Khách hàng mới",
                DIACHI = "Chưa cập nhật",
                SDT = null,
                EMAIL = kh.EMAIL.Trim().ToLower(),
                GIOITINH = null
            };
            db.KHACHHANGs.InsertOnSubmit(newKH);

            db.SubmitChanges();

            TempData["ThongBao"] = "Đăng ký thành công! Vui lòng đăng nhập.";

            // >>>>>> CHỈNH SỬA: Chuyển hướng về trang đăng nhập, nơi sẽ kiểm tra ReturnUrl <<<<<<
            return RedirectToAction("DangNhap");
        }

        // =========================================================================
        // ĐĂNG NHẬP (CẢ GET VÀ POST)
        // =========================================================================
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(string email, string matkhau)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matkhau))
            {
                ViewBag.ThongBao = "Vui lòng nhập email và mật khẩu!";
                return View();
            }

            email = email.Trim().ToLower();
            matkhau = matkhau.Trim();

            var kh = db.DANGNHAPs.FirstOrDefault(k => k.EMAIL.Trim().ToLower() == email && k.MATKHAU == matkhau);

            if (kh == null)
            {
                ViewBag.ThongBao = "Sai tài khoản hoặc mật khẩu!";
                return View();
            }

            // Đăng nhập thành công
            Session["User"] = kh;

            // Lấy Tên Khách Hàng
            if (kh.QUYEN == "Khách hàng")
            {
                var ten = db.KHACHHANGs.FirstOrDefault(k => k.EMAIL.Trim().ToLower() == email);
                Session["Ten"] = ten != null ? ten.TENKH : kh.QUYEN;

                // >>>>>> CHỈNH SỬA QUAN TRỌNG: XỬ LÝ RETURN URL <<<<<<
                if (TempData["ReturnUrl"] != null)
                {
                    string returnUrl = TempData["ReturnUrl"].ToString();
                    TempData["ThongBao"] = $"Chào mừng {Session["Ten"]}. Tiếp tục thanh toán!";
                    TempData.Remove("ReturnUrl"); // Xóa ReturnUrl sau khi sử dụng
                    return Redirect(returnUrl);
                }

                // Mặc định, về trang Sản Phẩm
                TempData["ThongBao"] = $"Chào mừng {Session["Ten"]}!";
                return RedirectToAction("SanPham", "SanPham");
            }
            else // Admin/Nhân viên
            {
                Session["Ten"] = kh.QUYEN;
                TempData["ThongBao"] = $"Chào mừng Quản trị viên: {kh.QUYEN}!";
                return RedirectToAction("TrangChu", "SanPham"); // Trang Admin/Nhân viên
            }
        }

        // =========================================================================
        // ĐĂNG XUẤT VÀ QUẢN LÝ 
        // =========================================================================

        public ActionResult DangXuat()
        {
            Session.Clear(); // Xóa toàn bộ Session để đảm bảo logout sạch sẽ
            return RedirectToAction("TrangChu", "SanPham");
        }

        public ActionResult DanhSachNguoiDung()
        {
            List<DANGNHAP> lst = db.DANGNHAPs.ToList();
            ViewBag.soluong = lst.Count();
            return View(lst);
        }

        public ActionResult XoaNguoiDung(int id)
        {
            DANGNHAP dn = db.DANGNHAPs.FirstOrDefault(x => x.MADN == id);
            if (dn != null)
            {
                db.DANGNHAPs.DeleteOnSubmit(dn);
                db.SubmitChanges();
            }
            return RedirectToAction("DanhSachNguoiDung");
        }

        // 1. GET: Hiển thị trang thêm mới
        public ActionResult ThemTaiKhoan()
        {
            return View();
        }

        // 2. POST: Xử lý lưu tài khoản mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemTaiKhoan(DANGNHAP model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem email đã tồn tại chưa
                var checkEmail = db.DANGNHAPs.FirstOrDefault(x => x.EMAIL == model.EMAIL);
                if (checkEmail != null)
                {
                    ModelState.AddModelError("", "Email này đã được sử dụng!");
                    return View(model);
                }

                // Thêm mới
                db.DANGNHAPs.InsertOnSubmit(model);
                db.SubmitChanges();

                TempData["ThongBao"] = string.Format("Đã thêm tài khoản {0} thành công!", model.EMAIL);
                return RedirectToAction("DanhSachNguoiDung"); // Tên Action danh sách của bạn
            }
            return View(model);
        }
        public ActionResult SuaThongTin(int id)
        {
            // Tìm người dùng theo mã
            // Lưu ý: Dùng SingleOrDefault hoặc FirstOrDefault
            var nguoiDung = db.DANGNHAPs.FirstOrDefault(n => n.MADN == id);

            if (nguoiDung == null)
            {
                Response.StatusCode = 404;
                return null; // Hoặc return HttpNotFound();
            }

            // Tạo danh sách Quyền để hiển thị ra DropdownList
            // Bạn có thể thêm các quyền khác vào đây nếu muốn
            List<string> danhSachQuyen = new List<string> { "Admin", "Nhân viên", "Khách hàng" };
            ViewBag.DanhSachQuyen = new SelectList(danhSachQuyen, nguoiDung.QUYEN);

            return View(nguoiDung);
        }

        // 2. POST: Xử lý cập nhật dữ liệu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaThongTin(int id, string matKhau, string quyen)
        {
            var nguoiDung = db.DANGNHAPs.FirstOrDefault(n => n.MADN == id);

            if (nguoiDung != null)
            {
                // Chỉ cập nhật Mật Khẩu và Quyền theo yêu cầu
                // Kiểm tra nếu người dùng có nhập mật khẩu mới thì mới đổi, không thì giữ nguyên (tùy bạn chọn)
                // Ở đây mình code theo hướng: Nhập gì lưu nấy.
                if (!string.IsNullOrEmpty(matKhau))
                {
                    nguoiDung.MATKHAU = matKhau;
                }

                nguoiDung.QUYEN = quyen;

                // Lưu xuống DB
                db.SubmitChanges();

                // Thông báo thành công (Dùng string.Format cho VS2013)
                TempData["ThongBao"] = string.Format("Cập nhật thông tin cho tài khoản {0} thành công!", nguoiDung.EMAIL);

                // Chuyển hướng về trang danh sách (Bạn thay 'DanhSachNguoiDung' bằng tên Action hiển thị list của bạn)
                return RedirectToAction("DanhSachNguoiDung");
            }

            // Nếu lỗi thì load lại view
            return View(nguoiDung);
        }

    }
   }