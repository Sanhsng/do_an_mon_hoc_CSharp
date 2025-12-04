using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class PhieuNhapHang
    {
        private string maphieu;
        private string manv;
        private DateTime ngaynhap;
        private decimal tongtien;

        public PhieuNhapHang()
        {
            this.maphieu = null;
            this.manv = null;
            this.ngaynhap=DateTime.Now;
            this.tongtien = 0;
        }
        public PhieuNhapHang(string maphieu, string manv, DateTime ngaynhap, decimal tongtien)
        {
            this.maphieu = maphieu;
            this.manv = manv;
            this.ngaynhap = ngaynhap;
            this.tongtien = tongtien;
        }
        public string Maphieu
        {
            get { return this.maphieu;}set { this.maphieu = value; }    
        }
        public string Manv
        {
            get { return this.manv; }
            set { this.manv = value; }
        }
        public DateTime Ngaynhap
        {
            get { return this.ngaynhap;}
            set { this.ngaynhap = value;}
        }
        public decimal Tongtien
        {
            get { return this.tongtien;}
            set { this.tongtien = value;}
        }
    }
}
