using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shop_Vest.Models
{
    public class DonHangViewModel
    {
        public HOADON HoaDon { get; set; }
        public string TenKH { get; set; }
        public string SdtKH { get; set; }
        public DateTime? NgayBan { get; set; }
    }
}