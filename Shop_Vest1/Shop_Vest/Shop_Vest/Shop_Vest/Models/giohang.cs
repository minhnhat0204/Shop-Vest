using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shop_Vest.Models
{
    public class giohang
    {
        QuanLyCuaHangDataContext db = new QuanLyCuaHangDataContext();
        public int masp { get; set; }
        public string tensp { get; set; }
        public decimal gia { get; set; }
        public int soluong { get; set; }
        public string hinhanh { get; set; }
        public decimal thanhtien { get { return soluong * gia; } }
        public giohang(int id)
        {
            SANPHAM sp = db.SANPHAMs.FirstOrDefault(x=>x.MASP == id);
            if(sp!=null)
            {
                masp = sp.MASP;
                tensp = sp.TENSP;
                gia = sp.GIA.Value;
                soluong = 1;
                hinhanh = sp.HINHANH;
            }
        }


    }
}