using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BEL;
namespace DAL
{
    public class DALQLHoaDon:General
    {
        public DataTable layDanhSachHoaDon()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select mahd,ngaylaphd,tbnhanvien.tennv,tongtien,tbkhachhang.tenkh, CASE WHEN tbhoadon.tinhtrang = 1 THEN N'Đã thanh toán' ELSE N'Chưa thanh toán' END AS tinhtrang from tbhoadon,tbkhachhang,tbnhanvien where tbhoadon.makh=tbkhachhang.makh and tbhoadon.nhanvienlap=tbnhanvien.manv";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                try
                {
                    SqlDataReader rd = cmd.ExecuteReader();
                    dt.Load(rd);

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
                finally
                {
                     con.Close();
                }

            }
            return dt;
        }
        public DataTable layNhanVien()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select manv,tennv from tbnhanvien where tinhtrang=1";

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
        public DataTable layKhachHang()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select makh,tenkh from tbkhachhang";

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
        public bool taoHoaDon(HoaDon hd)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "INSERT INTO tbhoadon values(@mahd,@ngaylaphd,@nhanvienlap,@tongtien,@makh,@tinhtrang)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@mahd",hd.MAHD );
                    cmd.Parameters.AddWithValue("@ngaylaphd",hd.NGAYLAP);
                    cmd.Parameters.AddWithValue("@nhanvienlap",hd.MANV );
                    cmd.Parameters.AddWithValue("@tongtien",hd.TONGTIEN );
                    cmd.Parameters.AddWithValue("@makh",hd.MAKH);
                    cmd.Parameters.AddWithValue("@tinhtrang",hd.TINHTRANG);
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        kq = true;
                    }
                }
            }
            catch { }

            finally
            {
                con.Close();
            }
            return kq;
        }
        public string laymanv(string tennv)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select manv from tbnhanvien where tennv=N'" + tennv + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                SqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                return dt.Rows[0]["manv"].ToString();
            }
            catch
            {
                throw;
            }
        }
        public string laymakh(string tenkh)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select makh from tbkhachhang where tenkh=N'" + tenkh + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                SqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                return dt.Rows[0]["makh"].ToString();
            }
            catch
            {
                throw;
            }
        }
        public bool suaHd(HoaDon hd, string mahd)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "update tbhoadon set mahd=@mahd,ngaylaphd= @ngaylaphd,nhanvienlap=@nhanvienlap,tongtien=@tongtien,makh=@makh,tinhtrang=@tinhtrang where tinhtrang=0 and mahd='" + mahd + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@mahd", hd.MAHD);
                    cmd.Parameters.AddWithValue("@ngaylaphd", hd.NGAYLAP);
                    cmd.Parameters.AddWithValue("@nhanvienlap", hd.MANV);
                    cmd.Parameters.AddWithValue("@tongtien", hd.TONGTIEN);
                    cmd.Parameters.AddWithValue("@makh", hd.MAKH);
                    cmd.Parameters.AddWithValue("@tinhtrang", hd.TINHTRANG);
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
        public bool xoaHd( string mahd)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql= "delete from tbcthd where mahd='"+mahd +" '" +
                           "delete from tbhoadon where mahd='"+mahd + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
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
       
        public DataTable TimHoaDonTheoMa(string maHD)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "SELECT mahd, ngaylaphd, tbnhanvien.tennv, tongtien, tbkhachhang.tenkh, CASE WHEN tbhoadon.tinhtrang = 1 THEN N'Đã thanh toán' ELSE N'Chưa thanh toán' END AS tinhtrang " +
                         "FROM tbhoadon, tbkhachhang, tbnhanvien " +
                         "WHERE tbhoadon.makh = tbkhachhang.makh " +
                         "AND tbhoadon.nhanvienlap = tbnhanvien.manv " +
                         "AND mahd LIKE @mahd";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@mahd", "%" + maHD + "%");

                try
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);
                    
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi tìm hóa đơn: " + ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }

            }
            return dt;

        }
        public DataTable TimHoaDonTheoTT(bool tinhtrang)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "SELECT mahd, ngaylaphd, tbnhanvien.tennv, tongtien, tbkhachhang.tenkh, CASE WHEN tbhoadon.tinhtrang = 1 THEN N'Đã thanh toán' ELSE N'Chưa thanh toán' END AS tinhtrang " +
                         "FROM tbhoadon, tbkhachhang, tbnhanvien " +
                         "WHERE tbhoadon.makh = tbkhachhang.makh " +
                         "AND tbhoadon.nhanvienlap = tbnhanvien.manv " +
                         "AND tbhoadon.tinhtrang=@tinhtrang";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@tinhtrang",tinhtrang);

                try
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);

                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi tìm hóa đơn: " + ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }

            }
            return dt;

        }
    }
}
