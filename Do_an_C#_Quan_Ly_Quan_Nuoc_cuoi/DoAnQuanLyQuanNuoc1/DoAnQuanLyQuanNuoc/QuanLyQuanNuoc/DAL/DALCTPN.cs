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
    public class DALCTPN:General
    {
        public DataTable layCTphieuNhap(string maphieu)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql="select tbkhonguyenlieu.tennl,slnhap,giadonvi,thanhtien from tbCTPN,tbkhoNguyenLieu where tbctpn.manl=tbkhonguyenlieu.manl and tbctpn.mapn='"+maphieu+"'";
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
        public string layMaNl(string tennl)
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select manl from tbkhonguyenlieu where tennl=N'" + tennl + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                SqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                return dt.Rows[0]["manl"].ToString();
            }
            catch
            {
                throw;
            }
        }
        public DataTable layDSNguyenLieu()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select tennl,manl from tbkhonguyenlieu";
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
        public bool ThemMatHang(CTPN ct)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "INSERT INTO tbctpn VALUES (@mapn, @manl, @sl, @dongia,@thanhtien)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@mapn", ct.Mapn);
                    cmd.Parameters.AddWithValue("@manl", ct.Manl);
                    cmd.Parameters.AddWithValue("@sl", ct.Slnhap);
                    cmd.Parameters.AddWithValue("@dongia", ct.Giadonvi);
                    cmd.Parameters.AddWithValue("@thanhtien", ct.Thanhtien);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        kq = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm mặt hàng: " + ex.Message);
            }


            finally
            {
                con.Close();
            }
            return kq;
        }
        public bool xoaMatHang(string mamh)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "delete from tbctpn where manl='"+mamh+"'";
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
                throw new Exception("Lỗi khi xóa mặt hàng: " + ex.Message);
            }


            finally
            {
                con.Close();
            }
            return kq;
        }
        public bool xoaALltheoPhieu(string maphieu)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "delete from tbctpn where mapn='" + maphieu + "'";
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
