using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEL
{
    public class NhanVien
    {
        private string manv;
        private string tennv;
        private DateTime ngaysinh;
        private string gioitinh;
        private string sdt;
        private string diachi;
        private DateTime ngayvaolam;
        private string hinhanh;
        private bool tinhtrang;

        public NhanVien()
        {
            this.manv = null;
            this.tennv = null;
            this.ngaysinh= DateTime.Now;
            this.gioitinh = null;
            this.sdt = null;
            this.diachi = null;
            this.ngayvaolam= DateTime.Now;
            this.hinhanh = null;
            this.tinhtrang = false;
        }
        public NhanVien(string manv, string tennv, DateTime ngaysinh, string gioitinh, string sdt, string diachi, DateTime ngayvaolam, string hinhanh, bool tinhtrang)
        {
            this.manv = manv;
            this.tennv = tennv;
            this.ngaysinh = ngaysinh;
            this.gioitinh = gioitinh;
            this.sdt = sdt;
            this.diachi = diachi;
            this.ngayvaolam = ngayvaolam;
            this.hinhanh = hinhanh;
            this.tinhtrang = tinhtrang;
        }
        public string MANV
        {
            get { return manv; } set { manv = value; }  
        }
        public string TENNV
        {
            get { return tennv; } set {  tennv = value; }
        }
        public DateTime NGAYSINH
        {
            get { return ngaysinh; } set { ngaysinh = value; }
        }
        public string GIOITINH
        
        {
            get { return gioitinh; } set {  gioitinh = value; }
        }
        public string HINHANH
        {
            get { return hinhanh; } set { hinhanh = value; }
        }
        public string DIACHI
        { get { return diachi; } set { diachi = value; } }
        public string SDT
        {  get { return sdt; } set { sdt = value; } }
        public DateTime NGAYVAOLAM
        { get { return ngayvaolam; } set { ngayvaolam = value; } }
        public bool TINHTRANG
        { get { return tinhtrang; } set { tinhtrang = value; } }
    }
}
