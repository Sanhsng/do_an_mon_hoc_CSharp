using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BEL;
namespace DAL
{
    public class DALDoanhThu:General
    {
        public DataTable TimDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            DataTable dt = new DataTable();
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                string sql = "SELECT * FROM tbDoanhThu WHERE NgayLap BETWEEN @tuNgay AND @denNgay ORDER BY NgayLap";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@tuNgay", tuNgay);
                cmd.Parameters.AddWithValue("@denNgay", denNgay);

                SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                throw new Exception ("Lỗi tìm doanh thu: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }
        public string SinhMaDoanhThu()
        {
            string maMoi = "DT01";
            string sql = "SELECT TOP 1 maDT FROM tbDoanhThu ORDER BY maDT DESC";

            if (con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            var result = cmd.ExecuteScalar();

            if (result != null)
            {
                string maCu = result.ToString();
                int so = int.Parse(maCu.Substring(2));
                so++;
                maMoi = "DT" + so.ToString("D2");
            }

            con.Close();
            return maMoi;
        }
        public DataTable LayDSDT()
        {
            DataTable dt = new DataTable();
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                string sql = "select * from tbdoanhthu";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }
        public DataTable layVaLuuDSDoanhthu()
        {
            DataTable dt = new DataTable();
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                string sql = @"SELECT 
                        CONVERT(DATE, hd.ngaylaphd) AS Ngay,
                        COUNT(DISTINCT hd.mahd) AS SoHoaDon,
                        SUM(cthd.soluong) AS SoSanPham,
                        SUM(cthd.thanhtien) AS TongDoanhThu
                    FROM tbHoaDon hd
                    JOIN tbCTHD cthd ON hd.mahd = cthd.mahd
                    GROUP BY CONVERT(DATE, hd.ngaylaphd)
                    ORDER BY Ngay ASC";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
            }
            return dt;
        }
        public bool KiemTraNgayDaTonTai(DateTime ngay)
        {
            string sql = "SELECT COUNT(*) FROM tbDoanhThu WHERE CONVERT(DATE, ngaylap) = @ngay";
            if (con.State == ConnectionState.Closed)
                con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ngay", ngay);

            int count = (int)cmd.ExecuteScalar();
            con.Close();

            return count > 0;
        }

        public bool LuuDoanhThu(DoanhThu dt)
        {
            string sql = "INSERT INTO tbDoanhThu VALUES (@maDT, @ngay, @sohd, @sosp, @tong)";
            if (con.State == ConnectionState.Closed)
                con.Open();

            var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@maDT", dt.MADT);
            cmd.Parameters.AddWithValue("@ngay", dt.NgayLap);
            cmd.Parameters.AddWithValue("@sohd", dt.TongHD);
            cmd.Parameters.AddWithValue("@sosp", dt.TongSP);
            cmd.Parameters.AddWithValue("@tong", dt.TongDT);

            bool kq = cmd.ExecuteNonQuery() > 0;
            con.Close();
            return kq;
        }
    }
}
