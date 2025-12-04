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
    public class BALDoanhThu
    {
        DALDoanhThu dal=new DALDoanhThu();
        public DataTable timDoanhThu(DateTime tuNgay,DateTime denNgay)
        {
            return dal.TimDoanhThuTheoNgay(tuNgay, denNgay);
        }
        public void layVaLuuDsDoanhThu()
        {
            DataTable data = dal.layVaLuuDSDoanhthu();
            foreach (DataRow row in data.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                if (!dal.KiemTraNgayDaTonTai(ngay))
                {

                    string maDT = dal.SinhMaDoanhThu();
                    int soHD = Convert.ToInt32(row["SoHoaDon"]);
                    int soSP = Convert.ToInt32(row["SoSanPham"]);
                    decimal tong = Convert.ToDecimal(row["TongDoanhThu"]);

                    DoanhThu dt = new DoanhThu(maDT, ngay, soHD, soSP, tong);
                    dal.LuuDoanhThu(dt);
                }
            }
        }

        public DataTable LayDuLieuDoanhThu()
        {
            return dal.LayDSDT();
        }
    }
}
