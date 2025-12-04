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
    public class DALKhachHang:General
    {
        public DataTable layDSkh()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select* from tbkhachhang";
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
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }

            }
            return dt;
        }
        public bool themKH(KhachHang kh)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "INSERT INTO tbkhachhang values(@makh,@tenkh,@sdt,@email)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@makh",kh.MAkh );
                    cmd.Parameters.AddWithValue("@tenkh",kh.Tenkh );
                    cmd.Parameters.AddWithValue("@sdt", kh.Sdt);
                    cmd.Parameters.AddWithValue("@email",kh.Email);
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
        public bool suaKH(KhachHang kh, string makh)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "update tbkhachhang set makh=@makh,tenkh=@tenkh,sdt=@sdt,email=@email where makh='" + makh + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@makh", kh.MAkh);
                    cmd.Parameters.AddWithValue("@tenkh", kh.Tenkh);
                    cmd.Parameters.AddWithValue("@sdt", kh.Sdt);
                    cmd.Parameters.AddWithValue("@email", kh.Email);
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
        public bool xoaKH(string makh)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "delete from tbkhachhang where makh='" + makh + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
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

        public DataTable timKHtheoMa(string makh)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "SELECT * FROM  tbkhachhang WHERE  makh LIKE @makh";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@makh", "%" + makh + "%");

                try
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);

                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi tìm khách hàng: " + ex.Message);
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
