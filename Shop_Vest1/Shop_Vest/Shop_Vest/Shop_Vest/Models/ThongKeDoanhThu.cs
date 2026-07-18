using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shop_Vest.Models
{
    public class ThongKeDoanhThu
    {
        public DateTime ThoiGian { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int TongSoLuongHoaDon { get; set; }
        public int TongSoSanPhamBan { get; set; }
    }

    public class ThongKeTongQuan
    {
        public decimal TongDoanhThuNam { get; set; }
        public int TongHoaDonNam { get; set; }
        public List<ThongKeDoanhThu> DoanhThuTheoThang { get; set; }
    }
}