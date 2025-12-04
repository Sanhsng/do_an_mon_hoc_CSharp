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
    public class BALQuanLySanPham
    {
        public DataTable layloaiSP()
        {
            DALQuanLySanPham dAL=new DALQuanLySanPham();
            return dAL.layLoaiSP();
        }
      
        public DataTable layDanhSachSanPham()
        {
            DALQuanLySanPham dAL = new DALQuanLySanPham();
            return dAL.layDanhSachSanPham();
        }
        public string laymaloaiSp(string tenloai)
        {
            DALQuanLySanPham dAL = new DALQuanLySanPham();
            return dAL.layloaiSP(tenloai);
        }
        public bool themsp(SanPham sp)
        {
            DALQuanLySanPham dal=new DALQuanLySanPham();    
            return dal.themSanPham(sp);
        }
        public bool suaSP(SanPham sp,string masp)
        {
            DALQuanLySanPham dal = new DALQuanLySanPham();
            return dal.suaSanPham(sp,masp);
        }
        public bool xoaSanPham( string masp)
        {
            DALQuanLySanPham dal = new DALQuanLySanPham();
            return dal.xoaSanPham( masp);
        }
    }
}
