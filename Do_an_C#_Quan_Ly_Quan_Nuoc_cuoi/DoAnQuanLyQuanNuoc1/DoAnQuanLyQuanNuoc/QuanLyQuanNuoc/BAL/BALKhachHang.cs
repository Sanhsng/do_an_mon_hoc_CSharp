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
    public class BALKhachHang
    {
        DALKhachHang DAL = new DALKhachHang();
        public DataTable layDSKH()
        {
            return DAL.layDSkh();
        }
        public bool themkh(KhachHang kh)
        {
            return DAL.themKH(kh);
        }
        public bool suaKh(KhachHang kh,string makh)
        {
            return DAL.suaKH(kh, makh);
        }
        public bool xoaKh(string makh)
        {
            return DAL.xoaKH(makh);
        }
        public DataTable timKH(string makh)
        {
            return DAL.timKHtheoMa(makh);
        }
    }
}
