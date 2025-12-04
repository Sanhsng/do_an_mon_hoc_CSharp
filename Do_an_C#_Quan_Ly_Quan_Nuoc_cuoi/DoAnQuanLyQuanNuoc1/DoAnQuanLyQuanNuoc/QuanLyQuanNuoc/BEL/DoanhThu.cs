using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class DoanhThu
    {
        private string madt;
        private DateTime ngaylap;
        private int tongHd;
        private int tongSP;
        private decimal tongDT;

        public DoanhThu()
        {
            this.madt = null;
            this.ngaylap = DateTime.Now;
            this.tongHd = 0;
            this.tongSP = 0;
            this.tongDT = 0;
        }
        public DoanhThu(string madt, DateTime ngaylap, int tongHd, int tongSP, decimal tongDT)
        {
            this.madt = madt;
            this.ngaylap = ngaylap;
            this.tongHd = tongHd;
            this.tongSP = tongSP;
            this.tongDT = tongDT;
        }

        public string MADT
        { get { return this.madt; } set { this.madt = value; } }
        public DateTime NgayLap
        { get { return this.ngaylap; } set { this.ngaylap = value; } }
        public int TongHD
        {
            get { return this.tongHd; }
            set { this.tongHd = value; }
        }
        public int TongSP
        {
            get { return this.tongSP; } set { this.tongSP = value;}
        }
        public decimal TongDT
        {
            get { return this.tongDT; } set { this.tongDT = value;}
        }
    }
}
