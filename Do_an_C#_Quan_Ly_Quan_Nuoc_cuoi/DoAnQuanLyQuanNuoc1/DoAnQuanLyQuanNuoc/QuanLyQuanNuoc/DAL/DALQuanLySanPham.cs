using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using BEL;
//using static System.Net.Mime.MediaTypeNames;


namespace DAL
{
    public class DALQuanLySanPham:General
    {
        public DataTable layDanhSachSanPham()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select hinhanh,masp,tensp,gia,tenloai,mota,tinhtrang from tbsanpham,tbloaisp where tbsanpham.loaisp=tbloaisp.maloai";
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
            dt.Columns.Add("Anh", typeof(Image));
            foreach (DataRow row in dt.Rows)
            {
                string path = row["hinhanh"]?.ToString();
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        row["Anh"] = Image.FromStream(fs);
                    }
                }
            }

            return dt;
        }
        public DataTable layLoaiSP()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select maloai,tenloai from tbloaisp";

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
        public string layloaiSP(string tenloai)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select maloai from tbloaisp where tenloai=N'" + tenloai + "'";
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
        public bool themSanPham(SanPham sp)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "INSERT INTO tbsanpham values(@masp,@tensp,@gia,@hinhanh,@loaisp,@mota,@tinhtrang)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@masp", sp.MASP);
                    cmd.Parameters.AddWithValue("@tensp", sp.TENSP);
                    cmd.Parameters.AddWithValue("@gia", sp.GIA);
                    cmd.Parameters.AddWithValue("@hinhanh", sp.HINH);
                    cmd.Parameters.AddWithValue("@loaisp",sp.LOAISP);
                    cmd.Parameters.AddWithValue("@mota", sp.MOTA);
                    cmd.Parameters.AddWithValue("@tinhtrang", sp.TINHTRANG);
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
        public bool suaSanPham(SanPham sp,string masp)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "update tbsanpham set masp=@masp, tensp=@tensp,gia=@gia,hinhanh=@hinhanh,loaisp=@loaisp,mota=@mota,tinhtrang=@tinhtrang where masp='"+masp+"'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@masp", sp.MASP);
                    cmd.Parameters.AddWithValue("@tensp", sp.TENSP);
                    cmd.Parameters.AddWithValue("@gia", sp.GIA);
                    cmd.Parameters.AddWithValue("@hinhanh", sp.HINH);
                    cmd.Parameters.AddWithValue("@loaisp", sp.LOAISP);
                    cmd.Parameters.AddWithValue("@mota", sp.MOTA);
                    cmd.Parameters.AddWithValue("@tinhtrang", sp.TINHTRANG);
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
        public bool xoaSanPham(string masp)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "delete from tbsanpham where masp='"+masp+"'";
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
    }
}
