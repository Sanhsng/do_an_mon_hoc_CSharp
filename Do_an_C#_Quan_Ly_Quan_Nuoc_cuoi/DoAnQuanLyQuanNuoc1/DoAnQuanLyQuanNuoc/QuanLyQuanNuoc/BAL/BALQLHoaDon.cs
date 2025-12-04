using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BEL;
using DAL;
namespace BAL
{
    public class BALQLHoaDon
    {
        DALQLHoaDon dal=new DALQLHoaDon();
        public DataTable layDSHD()
        {
            return dal.layDanhSachHoaDon();
        }
        public DataTable layNhanVien()
        {
            return dal.layNhanVien();
        }
        public DataTable layDSKH()
        {
            return dal.layKhachHang();
        }
        public string laymanv(string tennv)
        {
            return dal.laymanv(tennv);
        }
        public string laymakh(string tenkh)
        {
            return dal.laymakh(tenkh);
        }
        public bool taoHoaDon(HoaDon hd)
        {
            return dal.taoHoaDon(hd);
        }
        public bool suaHd(HoaDon hd, string mahd)
        {
            return dal.suaHd(hd, mahd);
        }
        public bool xoaHd(string mahd)
        {
            return dal.xoaHd(mahd);
        }
        public DataTable timHDtheoMa(string mahd)
        {
            return dal.TimHoaDonTheoMa(mahd);
        }
        public DataTable timHDtheoTinhTrang(bool tinhtrang)
        {
            return dal.TimHoaDonTheoTT(tinhtrang);
        }
    }
}
