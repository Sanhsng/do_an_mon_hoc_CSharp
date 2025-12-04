using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class TaiKhoan
    {
        private string taikhoan;    
        private string matkhau;
        
        public TaiKhoan()
        {
            taikhoan = null;
            matkhau=null;
        }
        public TaiKhoan(string taikhoan, string matkhau)
        {
            this.taikhoan = taikhoan;
            this.matkhau = matkhau;
        }
        public string Taikhoan
        {
            get{ return taikhoan; }
            set{ this.taikhoan=value;}
        }
        public string Matkhau
        {
            get { return matkhau; }
            set { this.matkhau=value;}
        }
    }
}
