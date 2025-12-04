using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BEL;
namespace DAL
{
    public class DALPhieuNhapHang:General
    {
        public DataTable layDSPhieuNhap()
        {
            DataTable dt=new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select mapn,tbnhanvien.tennv,ngaynhap,tongtien from tbphieunhaphang,tbnhanvien where tbphieunhaphang.manv=tbnhanvien.manv";
            try
            {
                using(SqlCommand cmd = new SqlCommand(sql, con))
                {
                    SqlDataReader rd = cmd.ExecuteReader();
                    dt.Load(rd);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally { con.Close(); }
            return dt;
        }
        
        public DataTable layDSnhanVien()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select tennv,manv from tbnhanvien where tinhtrang=1";
            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    SqlDataReader rd = cmd.ExecuteReader();
                    dt.Load(rd);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally { con.Close(); }
            return dt;
        }
        
        public bool LuuPhieu(PhieuNhapHang pn,string mapn)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "update tbphieuNhapHang set mapn=@mapn,manv=@manv,ngaynhap=@ngay,tongtien=@tong where mapn='"+mapn+"'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@mapn", pn.Maphieu);
                    cmd.Parameters.AddWithValue("@manv", pn.Manv);
                    cmd.Parameters.AddWithValue("@ngay", pn.Ngaynhap);
                    cmd.Parameters.AddWithValue("@tong", pn.Tongtien);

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
        public string SinhMaPhieu()
        {
            string maMoi = "PN01";
            try
            {
                if (con.State == ConnectionState.Closed)
                con.Open();
                
                string sql = "SELECT TOP 1 MAPN FROM tbPhieuNhapHang ORDER BY MAPN DESC";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string maCu = result.ToString();
                        int so = int.Parse(maCu.Substring(2));
                        so++;
                        maMoi = "PN" + so.ToString("D2");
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
            return maMoi;
        }
        public bool ThemPhieu(PhieuNhapHang pn)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "INSERT INTO tbphieuNhapHang VALUES (@mapn, @manv, @ngay, @tong)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@mapn", pn.Maphieu);
                    cmd.Parameters.AddWithValue("@manv", pn.Manv);
                    cmd.Parameters.AddWithValue("@ngay", pn.Ngaynhap);
                    cmd.Parameters.AddWithValue("@tong", pn.Tongtien);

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
        public bool huyPhieu(string maphieu)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "delete from tbctpn where mapn='"+maphieu+"'" +
                             "delete from tbphieunhaphang where mapn='"+maphieu+"'";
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
        public DataTable timPhieu(string maphieu)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select mapn,tbnhanvien.tennv,ngaynhap,tongtien from tbphieunhaphang,tbnhanvien where tbphieunhaphang.manv=tbnhanvien.manv and mapn='"+maphieu+"'";
            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    SqlDataReader rd = cmd.ExecuteReader();
                    dt.Load(rd);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally { con.Close(); }
            return dt;
        }
    }
}
