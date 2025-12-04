using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class General
    {
        public SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-UL9RDSH;Initial Catalog=QLQuanNuoc;Integrated Security=True");

    }
}
