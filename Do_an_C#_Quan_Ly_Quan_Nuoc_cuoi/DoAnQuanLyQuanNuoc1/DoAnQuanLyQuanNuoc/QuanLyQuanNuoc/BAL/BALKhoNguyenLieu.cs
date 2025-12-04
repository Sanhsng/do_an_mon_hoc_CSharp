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
    public class BALKhoNguyenLieu
    {
        DALKhoNguyenLieu dal = new DALKhoNguyenLieu();
        public DataTable layDuLieuKho()
        {
            return dal.layDSKho();
        }
        public bool themNguyenLieu(KhoNguyenLieu kho)
        {
            return dal.themNL(kho);

        }
        public bool capNhatNL(KhoNguyenLieu kho, string manl)
        {
            return dal.suaKho(kho, manl);
        }
        public bool xoaNguyenLieu(string manl)
        {
            return dal.xoaNL(manl);
        }
    }
}
