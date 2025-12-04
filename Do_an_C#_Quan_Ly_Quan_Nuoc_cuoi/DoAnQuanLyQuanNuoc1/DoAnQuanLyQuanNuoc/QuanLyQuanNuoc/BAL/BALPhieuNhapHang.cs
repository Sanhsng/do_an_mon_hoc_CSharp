using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BEL;
using System.Data;
using DAL;

namespace BAL
{
    public class BALPhieuNhapHang
    {
        DALPhieuNhapHang dal=new DALPhieuNhapHang();
        public DataTable layDSphieuNhap()
        {
            return dal.layDSPhieuNhap();
        }
        public DataTable layDSNV()
        {
            return dal.layDSnhanVien();
        }
        public string SinhMaPhieu()
        {
            return dal.SinhMaPhieu();
        }
        public bool themPhieu(PhieuNhapHang pn)
        {
            return dal.ThemPhieu(pn);   
        }
        public bool LuuPhieu(PhieuNhapHang pn,string map)
        {
            return dal.LuuPhieu(pn,map);
        }
        public bool huyPhieu(string map)
        {
            return dal.huyPhieu(map);
        }
        public DataTable timPhieuTheoMa(string maphieu)
        {
            return dal.timPhieu(maphieu);
        }
    }
}
