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
    public class BALQLNhanVien
    {
        DALQLNhanVien dalQLNV=new DALQLNhanVien();
        public DataTable layDanhSachNhanVien()
        {
            return dalQLNV.layDanhSachNhanVien();
        }
        public bool themNhanVien(NhanVien nv)
        {
            return dalQLNV.themNhanVien(nv);
        }
        public bool suaNhanVien(NhanVien nv,string manv)
        {
            return dalQLNV.suaNhanVien(nv,manv);
        }
        public bool xoaNhanVien(string manv)
        {
            return dalQLNV.xoaNhanVien(manv);
        }
    }
}
