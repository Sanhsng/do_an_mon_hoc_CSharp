using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class CTHD
    {
        private string mahd;
        private string masp;
        private int soluong;
        private string dongia;
        private string thanhtien;

        public CTHD()
        {
            this.mahd = null;
            this.masp=null;
            this.soluong = 0;
            this.dongia = null;
            this.thanhtien = null;
        }
        
        public CTHD(string mahd, string masp, int soluong, string dongia, string thanhtien)
        {
            this.mahd = mahd;
            this.masp = masp;
            this.soluong = soluong;
            this.dongia = dongia;
            this.thanhtien = thanhtien;
        }
        public string MAhd
        {
            get { return this.mahd; } set { this.mahd = value; }
        }
        public string Masp
        {  get { return this.masp; } set { this.masp = value; } }
        public int Soluong
        { get { return this.soluong;}set { this.soluong = value; } }
        public string Dongia
        {  get { return this.dongia; } set { this.dongia = value;} }
        public string Thanhtien
        { get { return this.thanhtien; } set { this.thanhtien = value; } }
    }
}
