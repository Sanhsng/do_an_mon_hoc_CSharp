using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BEL;
namespace DAL
{
    public class DALDangNhap:General
    {
        public bool dangnhap(TaiKhoan tk)
        {
            bool kq = false;
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                string sql = "SELECT COUNT(*) FROM tbtaiKhoan WHERE taikhoan = @taikhoan AND matkhau = @matkhau AND tinhtrang = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@taikhoan", tk.Taikhoan);
                    cmd.Parameters.AddWithValue("@matkhau", tk.Matkhau);

                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                        kq = true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi đăng nhập: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            return kq;
        }

    }
}
