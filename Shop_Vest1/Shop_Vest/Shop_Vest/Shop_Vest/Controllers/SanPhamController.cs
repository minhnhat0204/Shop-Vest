using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shop_Vest.Models;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Net;
using System.Globalization;

namespace Shop_Vest.Controllers
{
    public class SanPhamController : Controller
    {
        QuanLyCuaHangDataContext db = new QuanLyCuaHangDataContext();
        public ActionResult TrangChu()
        {
            List<SANPHAM> lst = db.SANPHAMs.Take(6).ToList();
            return View(lst);
        }

        public ActionResult SanPham()
        {
            List<SANPHAM> lst = db.SANPHAMs.ToList();
            return View(lst);
        }

        public ActionResult DanhMuc()
        {
            List<DANHMUC> lstdm = db.DANHMUCs.ToList();
            return PartialView(lstdm);
        }

        public ActionResult SuKien()
        {
            List<SUKIEN> lstsk = db.SUKIENs.ToList();
            return PartialView(lstsk);
        }

        public ActionResult SanPhamDanhMuc(string madm)
        {
            var danhMuc = db.DANHMUCs.FirstOrDefault(dm => dm.MADM == madm);
            List<SANPHAM> sanPhams = new List<SANPHAM>();
            switch (madm)
            {
                case "DM001": // Phong cách Mỹ
                    sanPhams = db.SANPHAMs.Where(sp =>
                        sp.MADM == "DM001" || sp.XUATXU == "Mỹ" || sp.XUATXU == "Việt Nam"
                    ).ToList();
                    break;

                case "DM002": // Phong cách Anh
                    sanPhams = db.SANPHAMs.Where(sp => sp.XUATXU == "Anh").ToList();
                    break;

                case "DM003": // Phong cách Ý
                    sanPhams = db.SANPHAMs.Where(sp =>
                        sp.XUATXU == "Ý" || sp.XUATXU == "Pháp"
                    ).ToList();
                    break;

                case "DM004": // Two-piece suit
                    sanPhams = db.SANPHAMs.Where(sp =>
                        sp.TENSP.Contains("2 mảnh") || sp.TENSP.Contains("Two")
                    ).ToList();
                    break;

                case "DM005": // Three-piece suit
                    sanPhams = db.SANPHAMs.Where(sp =>
                        sp.TENSP.Contains("3 mảnh") || sp.TENSP.Contains("Three")
                    ).ToList();
                    break;

                case "DM006": // Blazer
                    sanPhams = db.SANPHAMs.Where(sp => sp.TENSP.Contains("Blazer")).ToList();
                    break;

                case "DM007": // Tuxedo
                    sanPhams = db.SANPHAMs.Where(sp => sp.TENSP.Contains("Tuxedo")).ToList();
                    break;

                default:
                    sanPhams = db.SANPHAMs.Where(sp => sp.MADM == madm).ToList();
                    break;
            }

            ViewBag.TenDanhMuc = danhMuc?.TENDANHMUC;
            return View(sanPhams);
        }

        public ActionResult DanhSachSuKien(string mask)
        {
            SUKIEN lst = db.SUKIENs.FirstOrDefault(x => x.MASK.Contains(mask));
            return View(lst);
        }

        public ActionResult ChiTietSanPham(int masp)
        {
            SANPHAM sp = db.SANPHAMs.FirstOrDefault(x => x.MASP == masp);
            return View(sp);
        }

        public ActionResult TimKiemForm(FormCollection fc)
        {
            string ma = fc["ma"];
            ma = ma.Trim();
            if (string.IsNullOrEmpty(ma))
            {
                return View(new List<SANPHAM>());
            }

            List<SANPHAM> dssp = db.SANPHAMs.Where(x => x.TENSP.Contains(ma)).ToList();
            return View(dssp);
        }

        public ActionResult SanPhamLienQuan(string malq)
        {
            List<SANPHAM> lst = db.SANPHAMs.Where(x => x.MADM == malq).Take(4).ToList();
            return PartialView(lst);
        }

        public ActionResult TimKiemNangCao()
        {
            return View();
        }
        [HttpPost]
        public ActionResult TimKiemNangCao(FormCollection collect)
        {
            var price = collect["price"];
            var keyword = collect["keyword"];
            var sort = collect["sort"];
            List<SANPHAM> list = db.SANPHAMs.ToList();
            var minprice = -1;
            var maxprice = -1;
            if (!String.IsNullOrEmpty(price))
            {
                switch (price)
                {
                    case "1":
                        {
                            maxprice = 2000000;
                            list = list.FindAll(x => x.GIA <= maxprice).ToList();
                            break;
                        }
                    case "2":
                        {
                            minprice = 2000000;
                            maxprice = 3500000;
                            list = list.FindAll(x => x.GIA > minprice && x.GIA <= maxprice).ToList();
                            break;
                        }
                    case "3":
                        {
                            minprice = 3500000;
                            list = list.FindAll(x => x.GIA > minprice).ToList();
                            break;
                        }
                    default: break;
                }
            }
            if (!String.IsNullOrEmpty(keyword))
            {
                list = list.FindAll(x => x.TENSP.ToLower().Contains(keyword.ToLower().Trim()));
            }
            if (!String.IsNullOrEmpty(sort))
            {
                if (sort == "0")
                {
                    list = list.OrderBy(s => s.GIA).ToList();
                }
                else
                {
                    list = list.OrderByDescending(s => s.GIA).ToList();
                }
            }
            return View("SanPham", list);
        }

        public ActionResult CreateNew()
        {
            ViewBag.LoaiSP = new SelectList(db.DANHMUCs.ToList(), "MADM", "TENDANHMUC");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult CreateOnSubmit(SANPHAM sp, HttpPostedFileBase fileupload)
        {
            if (ModelState.IsValid)
            {
                string filename = "";
                string Dir = "/Images";

                if (fileupload != null && fileupload.ContentLength > 0)
                {
                    filename = Path.GetFileName(fileupload.FileName);
                    var physicalDir = Server.MapPath(Dir);
                    if (!Directory.Exists(physicalDir))
                    {
                        Directory.CreateDirectory(physicalDir);
                    }

                    var path = Path.Combine(physicalDir, filename);
                    fileupload.SaveAs(path);
                }

                sp.HINHANH = filename;
                db.SANPHAMs.InsertOnSubmit(sp);
                db.SubmitChanges();
            }

            return RedirectToAction("SanPham");
        }

        public ActionResult XemDanhSachSanPham()
        {
            List<SANPHAM> lst = db.SANPHAMs.ToList();
            ViewBag.soluong = lst.Count();
            return View(lst);
        }

        public ActionResult XoaSanPham(int id)
        {
            SANPHAM sp = db.SANPHAMs.SingleOrDefault(x => x.MASP == id);

            if (sp != null)
            {
                db.SANPHAMs.DeleteOnSubmit(sp);
                db.SubmitChanges();
            }
            return RedirectToAction("XemDanhSachSanPham");
        }

        // File: SanPhamController.cs

        [HttpPost]
        // Đảm bảo [ValidateAntiForgeryToken] KHÔNG TỒN TẠI ở đây
        public ActionResult SuaSanPham(int? MASP, string GIA, string MOTA, HttpPostedFileBase fileupload)
        {
            // Dùng using để đảm bảo giải phóng tài nguyên DB
            using (QuanLyCuaHangDataContext dbContext = new QuanLyCuaHangDataContext())
            {
                try
                {
                    if (!MASP.HasValue || MASP.Value <= 0)
                    {
                        return Json(new { success = false, message = "Mã sản phẩm không hợp lệ." });
                    }

                    // 1. Lấy sản phẩm hiện tại từ database
                    SANPHAM sp = dbContext.SANPHAMs.SingleOrDefault(x => x.MASP == MASP.Value);

                    if (sp == null)
                    {
                        return Json(new { success = false, message = "Không tìm thấy sản phẩm." });
                    }

                    // 2. Cập nhật giá
                    if (string.IsNullOrEmpty(GIA))
                    {
                        sp.GIA = null;
                    }
                    else
                    {
                        decimal giaValue;
                        // Sử dụng NumberStyles.Any để Parse số nguyên thô
                        if (decimal.TryParse(GIA, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out giaValue))
                        {
                            sp.GIA = giaValue;
                        }
                        else
                        {
                            return Json(new { success = false, message = "Giá trị Giá Bán không hợp lệ. Vui lòng chỉ nhập số." });
                        }
                    }

                    // 3. Cập nhật mô tả
                    sp.MOTA = MOTA;

                    // 4. Xử lý upload ảnh mới
                    if (fileupload != null && fileupload.ContentLength > 0)
                    {
                        string filename = Path.GetFileName(fileupload.FileName);
                        string newFileName = DateTime.Now.Ticks + "_" + filename; // Tên file duy nhất

                        string dir = "/Images";
                        var physicalDir = Server.MapPath(dir);

                        if (!Directory.Exists(physicalDir))
                        {
                            Directory.CreateDirectory(physicalDir);
                        }

                        var path = Path.Combine(physicalDir, newFileName);
                        fileupload.SaveAs(path);

                        sp.HINHANH = newFileName;
                    }

                    dbContext.SubmitChanges(); // Lưu thay đổi

                    return Json(new
                    {
                        success = true,
                        message = "Cập nhật thành công.",
                        newPriceDisplay = sp.GIA.HasValue ? sp.GIA.Value.ToString("N0", new CultureInfo("vi-VN")) + " đ" : "N/A",
                        newMotaDisplay = sp.MOTA ?? "Chưa có mô tả"
                    });
                }
                catch (Exception ex)
                {
                    // Ghi log lỗi chi tiết
                    System.Diagnostics.Debug.WriteLine($"Lỗi xử lý AJAX POST: {ex.ToString()}");
                    return Json(new { success = false, message = "Lỗi Server không xác định. Vui lòng kiểm tra Output Debug." });
                }
            } // DBContext được giải phóng tại đây
        }
    }
}