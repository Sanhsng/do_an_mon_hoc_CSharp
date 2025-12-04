using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class CTPN
    {
        private string mapn;
        private string manl;
        private int slnhap;
        private decimal giadonvi;
        private decimal thanhtien;

        public CTPN()
        {
            this.mapn = null;
            this.manl = null;
            this.slnhap = 0;
            this.giadonvi = 0;
            this.thanhtien = 0;
        }
        public CTPN(string mapn, string manl, int slnhap, decimal giadonvi, decimal thanhtien)
        {
            this.mapn = mapn;
            this.manl = manl;
            this.slnhap = slnhap;
            this.giadonvi = giadonvi;
            this.thanhtien = thanhtien;
        }

        public string Mapn
        {
            get { return this.mapn; }
            set { this.mapn = value; }
        }
        public string Manl
        {
            get { return this.manl; }set { this.manl = value; }
        }
        public int Slnhap
        {
            get { return this.slnhap; }set { this.slnhap = value;}
        }
        public decimal Giadonvi
        {
            get { return this.giadonvi; }
            set { this.giadonvi = value;}
        }
        public decimal Thanhtien
        {
            get { return this.thanhtien; }
            set { this.thanhtien = value; }
        }
    }
}
