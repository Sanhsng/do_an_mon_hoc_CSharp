using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class SanPham
    {
        private string masp;
        private string tensp;
        private decimal gia;
      
        private string hinhanh;
        private string loaisp;
        private string mota;
        private bool tinhtrang;

        public SanPham()
        {
            this.masp = null;
            this.tensp = null;
            this.gia = 0;
            this.loaisp = null;
            this.mota = null;
            this.tinhtrang = false;
           
            this.hinhanh = null;
        }
        public SanPham(string masp, string tensp, decimal gia,string hinhanh, string loaisp, string mota, bool tinhtrang)
        {
            this.masp = masp;
            this.tensp = tensp;
            this.gia = gia;
           
            this.hinhanh=hinhanh;
            this.loaisp = loaisp;
            this.mota = mota;
            this.tinhtrang = tinhtrang;
        }
        public string MASP
        {
            get { return this.masp; }
            set { this.masp = value; }
        }
        public string TENSP
        { 
            get { return this.tensp; }
            set { this.tensp = value; } 
        }
        public decimal GIA
        { 
            get { return this.gia; }
            set { this.gia = value; }
        }
       
        public string HINH
        {
            get { return this.hinhanh; }
            set { this.hinhanh = value; }
        }
        public string LOAISP
        {
            get { return this.loaisp; } 
            set { this.loaisp = value;}
        }
        public string MOTA
        {
            get { return this.mota; }
            set { this.mota = value; }
        }
        public bool TINHTRANG
        {
            get { return this.tinhtrang;}
            set { this.tinhtrang = value;}
        }
    }
}
