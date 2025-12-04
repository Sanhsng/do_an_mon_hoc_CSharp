using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Drawing;
using BEL;
using System.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class DALQLNhanVien:General
    {
        public DataTable layDanhSachNhanVien()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select hinhanh,manv,tennv,ngaysinh,gioitinh,sdt,diachi,ngayvaolam,tinhtrang from tbnhanvien";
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
        public bool themNhanVien(NhanVien nv)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "INSERT INTO tbnhanvien values(@manv,@tennv,@ngaysinh,@gioitinh,@sdt,@diachi,@hinhanh,@ngayvaolam,@tinhtrang)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@manv",nv.MANV );
                    cmd.Parameters.AddWithValue("@tennv",nv.TENNV);
                    cmd.Parameters.AddWithValue("@ngaysinh", nv.NGAYSINH);
                    cmd.Parameters.AddWithValue("@gioitinh", nv.GIOITINH);
                    cmd.Parameters.AddWithValue("@sdt", nv.SDT);
                    cmd.Parameters.AddWithValue("@diachi", nv.DIACHI);
                    cmd.Parameters.AddWithValue("@hinhanh",nv.HINHANH);
                    cmd.Parameters.AddWithValue("@ngayvaolam", nv.NGAYVAOLAM);
                    cmd.Parameters.AddWithValue("@tinhtrang", nv.TINHTRANG);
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
        public bool suaNhanVien(NhanVien nv, string manv)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "update tbnhanvien set manv=@manv, tennv=@tennv,ngaysinh=@ngaysinh,gioitinh=@gioitinh,sdt=@sdt,diachi=@diachi,hinhanh=@hinhanh,ngayvaolam=@ngayvaolam,tinhtrang=@tinhtrang where manv='" + manv + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@manv", nv.MANV);
                    cmd.Parameters.AddWithValue("@tennv", nv.TENNV);
                    cmd.Parameters.AddWithValue("@ngaysinh", nv.NGAYSINH);
                    cmd.Parameters.AddWithValue("@gioitinh", nv.GIOITINH);
                    cmd.Parameters.AddWithValue("@sdt", nv.SDT);
                    cmd.Parameters.AddWithValue("@diachi", nv.DIACHI);
                    cmd.Parameters.AddWithValue("@hinhanh", nv.HINHANH);
                    cmd.Parameters.AddWithValue("@ngayvaolam", nv.NGAYVAOLAM);
                    cmd.Parameters.AddWithValue("@tinhtrang", nv.TINHTRANG);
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
        public bool xoaNhanVien(string manv)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "delete from tbnhanvien where manv='" + manv + "'";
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
