using BEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanNuoc
{
    public partial class frmTrangChu : Form
    {
        //public QLHoaDon hoaDon;
        public frmTrangChu()
        {
            InitializeComponent();

            //hoaDon = new QLHoaDon();
        }

        public void frmTrangChu_Load(object sender, EventArgs e)
        {
            ImageList iconsList = new ImageList();
            iconsList.TransparentColor = Color.Blue;
            iconsList.ColorDepth = ColorDepth.Depth32Bit;
            iconsList.ImageSize = new Size(25, 25);
            iconsList.Images.Add(Image.FromFile(Path.Combine(Application.StartupPath, @"icon\home.png")));
            iconsList.Images.Add(Image.FromFile(Path.Combine(Application.StartupPath, @"icon\sanpham.jpg")));
            iconsList.Images.Add(Image.FromFile(Path.Combine(Application.StartupPath, @"icon\nhanvien.jpeg")));
            iconsList.Images.Add(Image.FromFile(Path.Combine(Application.StartupPath, @"icon\hoaDon.jpg")));
            iconsList.Images.Add(Image.FromFile(Path.Combine(Application.StartupPath, @"icon\khachhang.jpg")));
            iconsList.Images.Add(Image.FromFile(Path.Combine(Application.StartupPath, @"icon\phieuNhap.png")));
            iconsList.Images.Add(Image.FromFile(Path.Combine(Application.StartupPath, @"icon\kho.jpg")));
            iconsList.Images.Add(Image.FromFile(Path.Combine(Application.StartupPath, @"icon\doanhThu.jpg")));

            TrangChu trangChu = new TrangChu();
            trangChu.Dock = DockStyle.Fill;
            trangChu.AutoScroll = true;

            QLSanPham sanPham = new QLSanPham();
            sanPham.Dock = DockStyle.Fill;
            sanPham.AutoScroll = true;

            QuanLyNV NV=new QuanLyNV();
            NV.Dock = DockStyle.Fill;
            NV.AutoScroll = true;

            QLHoaDon hoaDon=new QLHoaDon();
            hoaDon.Dock = DockStyle.Fill;
            hoaDon.AutoScroll = true;

            QLKhachHang khachHang = new QLKhachHang();
            khachHang.Dock = DockStyle.Fill;
            khachHang.AutoScroll = true;

            QLPhieuNhapHang phieuNhap = new QLPhieuNhapHang();
            phieuNhap.Dock = DockStyle.Fill;
            phieuNhap.AutoScroll = true;

            QLKhoNguyenLieu khoNL = new QLKhoNguyenLieu();
            khoNL.Dock = DockStyle.Fill;
            khoNL.AutoScroll = true;

            DoanhThu doanhThu = new DoanhThu();
            doanhThu.Dock = DockStyle.Fill;
            doanhThu.AutoScroll = true;

            //myUserControl1.AutoSize = false;

            TabPage tabTrangchu = new TabPage();
            tabTrangchu.Controls.Add(trangChu);
            tabTrangchu.Name = "tabTrangchu";
            tabTrangchu.Text = "Trang chủ";
            tabTrangchu.ImageIndex = 0;

            TabPage tabSanpham = new TabPage();
            tabSanpham.Controls.Add(sanPham);
            tabSanpham.Name = "tabSanpham";
            tabSanpham.Text = "Sản phẩm";
            tabSanpham.ImageIndex = 1;

            TabPage tabNV = new TabPage();
            tabNV.Controls.Add(NV);
            tabNV.Name = "tabQlNhanVien";
            tabNV.Text = "Nhân viên";
            tabNV.ImageIndex = 2;

            TabPage tabHoadon = new TabPage();
            tabHoadon.Controls.Add(hoaDon);
            tabHoadon.Name = "tabHoadon";
            tabHoadon.Text = "Hóa đơn";
            tabHoadon.ImageIndex = 3;

            TabPage tabKhachHang = new TabPage();
            tabKhachHang.Controls.Add(khachHang);
            tabKhachHang.Name = "tabKhachHang";
            tabKhachHang.Text = "Khách hàng";
            tabKhachHang.ImageIndex = 4;


            TabPage tabPhieuNhap = new TabPage();
            tabPhieuNhap.Controls.Add(phieuNhap);
            tabPhieuNhap.Name = "tabPhieuNhap";
            tabPhieuNhap.Text = "Phiếu nhập";
            tabPhieuNhap.ImageIndex = 5;

            TabPage tabKhoNL = new TabPage();
            tabKhoNL.Controls.Add(khoNL);
            tabKhoNL.Name = "tabKhoNL";
            tabKhoNL.Text = "Kho nguyên liệu";
            tabKhoNL.ImageIndex = 6;

            TabPage tabDoanhthu = new TabPage();
            tabDoanhthu.Controls.Add(doanhThu);
            tabDoanhthu.Name = "tabDoanhthu";
            tabDoanhthu.Text = "Doanh thu";
            tabDoanhthu.ImageIndex = 7;

            tctMain.ImageList = iconsList;
            tctMain.TabPages.Add(tabTrangchu);
            tctMain.TabPages.Add(tabSanpham);
            tctMain.TabPages.Add(tabNV);
            tctMain.TabPages.Add(tabHoadon);
            tctMain.TabPages.Add(tabKhachHang);
            tctMain.TabPages.Add(tabPhieuNhap);
            tctMain.TabPages.Add(tabKhoNL);
            tctMain.TabPages.Add(tabDoanhthu);
           
            tctMain.Visible = true;
            // tabControl2.Visible = false;

            //chart1.Series.Clear();

        }

        private void tctMain_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
