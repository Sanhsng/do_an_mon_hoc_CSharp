using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using BEL;
using System.Data;

namespace BAL
{
    public class BALCTPN
    {
        DALCTPN dal=new DALCTPN();
        public bool themMatHang(CTPN ct)
        {
            return dal.ThemMatHang(ct);
        }
        public DataTable layDSctPN(string mapn)
        {
            return dal.layCTphieuNhap(mapn);
        }
        public DataTable layDsNguyenLieu()
        {
            return dal.layDSNguyenLieu();
        }
        public string layManl(string tennl)
        {
            return dal.layMaNl(tennl);
        }
        public bool xoaMatHang(string mamh)
        {
            return dal.xoaMatHang(mamh);
        }
        public bool xoaAlltheoPhieu(string maphieu)
        {
            return dal.xoaALltheoPhieu(maphieu);
        }
    }
}
