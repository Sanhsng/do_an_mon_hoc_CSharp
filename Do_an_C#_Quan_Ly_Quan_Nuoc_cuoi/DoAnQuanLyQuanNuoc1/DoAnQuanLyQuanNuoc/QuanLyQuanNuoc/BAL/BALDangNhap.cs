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
    public class BALDangNhap
    {
        public bool dangnhap(TaiKhoan tk)
        {
            DALDangNhap dAL=new DALDangNhap();
            return dAL.dangnhap(tk);
        }
    }
}
