using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class KhachHang
    {
        private string makh;
        private string tenkh;
        private string sdt;
        private string email;

        public KhachHang()
        {
            this.makh = null;
            this.tenkh = null;  
            this.sdt = null;
            this.email = null;
        }
        public KhachHang(string makh, string tenkh, string sdt, string email)
        {
            this.makh = makh;
            this.tenkh = tenkh;
            this.sdt = sdt;
            this.email = email;
        }
        public string MAkh
        { get { return this.makh; } set { this.makh = value; } }
        public string Tenkh
        {  get { return this.tenkh; } set { this.tenkh = value; } }
        public string Sdt
        {  get { return this.sdt; } set { this.sdt = value; } }
        public string Email
        {  get { return this.email; } set { this.email = value; } }
    }
}
