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
    public class DALCTHD : General
    {
        public DataTable laySp()
        {

            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select masp,tensp,gia from tbsanpham where tinhtrang=1";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                try
                {
                    SqlDataReader rd = cmd.ExecuteReader();
                    dt.Load(rd);
                    return dt;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public DataTable LayChiTietTheoMaHD(string maHD)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "SELECT tbsanpham.masp,tbsanpham.tensp,tbcthd.soluong,tbcthd.dongia,tbcthd.thanhtien FROM tbcthd,tbsanpham WHERE tbcthd.masp=tbsanpham.masp and tbcthd.mahd = @mahd";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@mahd", maHD);
                try
                {
                    SqlDataReader rd = cmd.ExecuteReader();
                    dt.Load(rd);
                    return dt;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi lấy chi tiết hóa đơn: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }


        }
        public bool layTinhTrang(string mahd)
        {
            bool tinhTrang = false;
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select tinhtrang from tbhoadon where mahd='" + mahd + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    tinhTrang = Convert.ToBoolean(result);
                }
            }
            catch
            {
                throw;
            }
            return tinhTrang;
        }
        public string layMaSP(string tensp)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select masp from tbsanpham where tensp=N'" + tensp + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                SqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                return dt.Rows[0]["masp"].ToString();
            }
            catch
            {
                throw;
            }
        }
        public string laySLTNL()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select slt from tbkhonguyenlieu where manl='NL03'";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                SqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                return dt.Rows[0]["slt"].ToString();
            }
            catch
            {
                throw;
            }
        }
        public string layLoaiSP(string masp)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select maloai from tbloaisp, tbsanpham sp where maloai=loaisp and sp.masp='"+masp+"'";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                SqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                return dt.Rows[0]["maloai"].ToString();
            }
            catch
            {
                throw;
            }
        }
        public bool themCTHD(CTHD ct)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "INSERT INTO tbcthd values(@mahd,@masp,@soluong,@dongia,@thanhtien)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@mahd", ct.MAhd);
                    cmd.Parameters.AddWithValue("@masp", ct.Masp);
                    cmd.Parameters.AddWithValue("@soluong", ct.Soluong);
                    cmd.Parameters.AddWithValue("@dongia", ct.Dongia);
                    cmd.Parameters.AddWithValue("@thanhtien", ct.Thanhtien);
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        kq = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lặp sản phẩm! "+ex.Message);
            }
            finally
            {
                con.Close();
            }
            return kq;
        }
        public bool suaCthd(CTHD ct, string mahd,string masp)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "update tbcthd set mahd=@mahd,masp=@masp,soluong=@soluong,dongia=@dongia,thanhtien=@thanhtien where mahd='" + mahd + "' and masp='"+masp+"'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@mahd", ct.MAhd);
                    cmd.Parameters.AddWithValue("@masp", ct.Masp);
                    cmd.Parameters.AddWithValue("@soluong", ct.Soluong);
                    cmd.Parameters.AddWithValue("@dongia", ct.Dongia);
                    cmd.Parameters.AddWithValue("@thanhtien", ct.Thanhtien);
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        kq = true;
                    }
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
            return kq;
        }
        public bool xoaCthd(string mahd, string masp)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "DELETE FROM tbcthd WHERE mahd = @mahd AND masp = @masp";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@mahd", mahd);
                    cmd.Parameters.AddWithValue("@masp", masp);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        kq = true;
                    }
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
            return kq;
        }
    }
}
