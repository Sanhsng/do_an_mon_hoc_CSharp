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
    public class DALKhoNguyenLieu : General
    {
        public DataTable layDSKho()
        {
            DataTable dt = new DataTable();
            if (ConnectionState.Closed == con.State)
                con.Open();
            string sql = "select * from tbkhonguyenlieu";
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
        public bool themNL(KhoNguyenLieu kho)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "insert into tbkhonguyenlieu values(@manl,@tennl,@donvi,@slt)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@manl", kho.MANL);
                    cmd.Parameters.AddWithValue("@tennl", kho.TENNL);
                    cmd.Parameters.AddWithValue("@donvi", kho.DONVI);
                    cmd.Parameters.AddWithValue("@slt", kho.SLT);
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
        public bool suaKho(KhoNguyenLieu kho, string manl)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "update tbkhonguyenlieu set manl=@manl,tennl=@tennl,donvi=@donvi,slt=@slt where manl='" + manl + "'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@manl", kho.MANL);
                    cmd.Parameters.AddWithValue("@tennl", kho.TENNL);
                    cmd.Parameters.AddWithValue("@donvi", kho.DONVI);
                    cmd.Parameters.AddWithValue("@slt", kho.SLT);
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
        public bool xoaNL(string manl)
        {
            bool kq = false;
            try
            {
                if (ConnectionState.Closed == con.State)
                    con.Open();
                string sql = "delete from tbkhonguyenlieu where manl='" + manl + "'";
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
