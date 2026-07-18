using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shop_Vest.Models
{
    public class danhsachgiohang
    {
        public List<giohang> list;

        //Ban đầu cchưa có sản phẩm trong giỏ hàng
        public danhsachgiohang()
        {
            list = new List<giohang>();
        }

        //Trong giỏ hàng đã có sản phẩm
        public danhsachgiohang(List<giohang> giohangs)
        {
            list = giohangs;
        }

        public int soLuongMH()
        {
            return list.Count();
        }

        public int tongSLHang()
        {
            return list.Sum(x => x.soluong);
        }

        public decimal tongThanhTien()
        {
            return list.Sum(x => x.thanhtien);
        }

        public int Them(int id)
        {
            var sp = list.Find(x => x.masp == id);
            if (sp != null)
            {
                sp.soluong++;
            }
            else
            {
                giohang newItem = new giohang(id);
                if (newItem != null)
                {
                    list.Add(newItem);
                }
                else
                {
                    return -1;
                }
            }
            return 1;
        }

        public int Xoa(int id)
        {
            var sp = list.Find(x => x.masp == id);
            if (sp != null)
            {
                list.Remove(sp);
                return 1;
            }
            return -1;
        }

        public int Giam(int id)
        {
            var sp = list.Find(x => x.masp == id);
            if (sp != null)
            {
                sp.soluong--;
                if (sp.soluong <= 0)
                {
                    list.Remove(sp);
                }
                return 1;
            }
            return -1;
        }


        public int CapNhatSL(int masp, int soluongmoi)
        {
            giohang item = list.FirstOrDefault(x => x.masp == masp);

            if (item != null)
            {
                if (soluongmoi <= 0)
                {
                    list.Remove(item);
                    return 1;
                }
                item.soluong = soluongmoi;
                return 1;
            }
            return 0;
        }
    }
}