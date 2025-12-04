using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class KhoNguyenLieu
    {
        private string manl;
        private string tennl;
        private string donvi;
        private int slt;

        public KhoNguyenLieu()
        {
            this.manl = null;
            this.tennl = null;
            this.donvi = null;
            this.slt = 0;
        }
        public KhoNguyenLieu(string manl, string tennl, string donvi, int slt)
        {
            this.manl = manl;
            this.tennl = tennl;
            this.donvi = donvi;
            this.slt = slt;
        }

        public string MANL
        {
            get { return this.manl; } set { this.manl = value; }
        }
        public string TENNL
        {
            get { return this.tennl; } set { this.tennl = value; }
        }
        public string DONVI
        {
            get { return this.donvi; } set { this.donvi = value; }
        }
        public int SLT
        {
            get { return this.slt; }
            set { this.slt = value; }
        }
    }
}
