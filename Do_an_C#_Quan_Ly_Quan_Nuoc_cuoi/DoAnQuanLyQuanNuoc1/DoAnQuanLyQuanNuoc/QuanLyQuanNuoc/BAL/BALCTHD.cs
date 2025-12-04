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
    public class BALCTHD
    {
        DALCTHD dal = new DALCTHD();
        public DataTable laysp()
        {
            return dal.laySp();
        }
        public DataTable layCTHDtheoMAHD(string mahd)
        {
            return dal.LayChiTietTheoMaHD(mahd);
        }
        public string layMasp(string tensp)
        {
            return dal.layMaSP(tensp);
        }
        public bool themCthd(CTHD ct)
        {
            return dal.themCTHD(ct);
        }
        public bool suaCThd(CTHD ct, string mahd,string masp)
        {
            return dal.suaCthd(ct, mahd,masp);

        }
        public bool huyCThd(string mahd, string masp)
        {
            return dal.xoaCthd(mahd, masp);
        }
        public bool layTinhTrangTheoHD(string mahd)
        {
            return dal.layTinhTrang(mahd);
        }
        public string laySLTCF()
        {
            return dal.laySLTNL();
        }
        //public string layLoaisp(string masp)
        //{
        //    return dal.layLoaiSP(masp);
        //}
    }
}
