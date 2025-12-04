using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class HoaDon
    {
        private string mahd;
        private string manv;
        private DateTime ngaylap;
        private decimal tongtien;
        private string makh;
        private bool tinhtrang;

        public HoaDon()
        {
            this.mahd = null;
            this.manv= null;
            this.ngaylap=DateTime.Now;
            this.tongtien = 0;
            this.makh = null;
            this.tinhtrang = false;
        }
        public HoaDon(string mahd, string manv, DateTime ngaylap, decimal tongtien, string makh, bool tinhtrang)
        {
            this.mahd = mahd;
            this.manv = manv;
            this.ngaylap = ngaylap;
            this.tongtien = tongtien;
            this.makh = makh;
            this.tinhtrang = tinhtrang;
        }
        public string MAHD
        {
            get { return this.mahd; } set { this.mahd = value; }
        }
        public string MANV
        {
            get { return this.manv; } set { this.manv = value; }
        }
        public DateTime NGAYLAP
        {  get { return this.ngaylap; } set { this.ngaylap = value; } } 
        public decimal TONGTIEN
        {  get { return this.tongtien;} set { this.tongtien = value; } }
        public string MAKH
        {  get { return this.makh; } set { this.makh = value; } }
        public bool TINHTRANG
        {  get { return this.tinhtrang; } set { this.tinhtrang = value; } }
    }
}
