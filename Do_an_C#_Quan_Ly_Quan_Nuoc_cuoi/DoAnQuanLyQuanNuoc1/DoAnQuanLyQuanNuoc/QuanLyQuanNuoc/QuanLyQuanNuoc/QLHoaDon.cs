using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BAL;
using BEL;
namespace QuanLyQuanNuoc
{
    public partial class QLHoaDon : UserControl
    {
        BALQLHoaDon bal=new BALQLHoaDon();
        string mahdDangChon;
        string tinhtrangHDDangCHon;
       
        public QLHoaDon()
        {
            InitializeComponent();
        }

        decimal tongTien;

        private void QLHoaDon_Load(object sender, EventArgs e)
        {
            hienThiDSHoaDon(dgvDSHoaDon);
            hienThiDSNV(cboNVlapHD);
            hienThiDSKH(cboKhachHang);
            CapNhatTongTien(tongTien);
        }
        public void CapNhatTongTien(decimal tong)
        {
            txtTongtien.Text = tong.ToString();
        }
        private void hienThiDSHoaDon(DataGridView dgv)
        {
            dgv.DataSource = bal.layDSHD();
        }
        private void hienThiDSNV(ComboBox cbo)
        {
            cbo.DataSource = bal.layNhanVien();
            cbo.DisplayMember = "tennv";
            cbo.ValueMember = "manv";
        }
        private void hienThiDSKH(ComboBox cbo)
        {

            cbo.DataSource = bal.layDSKH();
            cbo.DisplayMember = "tenkh";
            cbo.ValueMember = "makh";
        }
        private void dgvDSHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            mahdDangChon = dgvDSHoaDon.CurrentRow.Cells[0].Value.ToString();
            txt_mahd.Text = mahdDangChon;
            dtpNgayLap.Value = DateTime.Parse(dgvDSHoaDon.CurrentRow.Cells[1].Value.ToString());
            cboNVlapHD.Text = dgvDSHoaDon.CurrentRow.Cells[2].Value.ToString();
            cboKhachHang.Text = dgvDSHoaDon.CurrentRow.Cells[4].Value.ToString();
            txtTongtien.Text = dgvDSHoaDon.CurrentRow.Cells[3].Value.ToString();
            tinhtrangHDDangCHon= cboTinhtrangHD.Text = dgvDSHoaDon.CurrentRow.Cells[5].Value.ToString();

            

        }

        private void btnTaoHD_Click(object sender, EventArgs e)
        {
            string manv = bal.laymanv(cboNVlapHD.Text);
            string makh = bal.laymakh(cboKhachHang.Text);
            bool tinhtrangHD=false;
            
            if(cboTinhtrangHD.SelectedIndex==0)
            {
                tinhtrangHD = true;
            }
            
            HoaDon hd = new HoaDon(txt_mahd.Text,manv,dtpNgayLap.Value, decimal.Parse( txtTongtien.Text), makh,tinhtrangHD);
            if (bal.taoHoaDon(hd) == true)
            {
                MessageBox.Show("Đã tạo 1 hóa đơn mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienThiDSHoaDon(dgvDSHoaDon);
            }
            else
            {
                MessageBox.Show("Tạo hóa đơn thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

       

        private void btnSuaHD_Click(object sender, EventArgs e)
        {

            if (tinhtrangHDDangCHon == "Đã thanh toán")
            {
                MessageBox.Show("Hóa đơn này đã thanh toán, không được phép sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {

                string manv = bal.laymanv(cboNVlapHD.Text);
                string makh = bal.laymakh(cboKhachHang.Text);
                bool tinhtrangHD = false;

                if (cboTinhtrangHD.SelectedIndex == 0)
                {
                    tinhtrangHD = true;
                }

                HoaDon hd = new HoaDon(txt_mahd.Text, manv, dtpNgayLap.Value, decimal.Parse(txtTongtien.Text), makh, tinhtrangHD);
                if (bal.suaHd(hd, mahdDangChon) == true)
                {
                    MessageBox.Show("Đã sửa hóa đơn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSHoaDon(dgvDSHoaDon);
                }
                else
                {
                    MessageBox.Show("Sửa hóa đơn thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void btnHuyHD_Click(object sender, EventArgs e)
        {
            

            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này không!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dlg == DialogResult.OK)
            {
                if (bal.xoaHd(mahdDangChon))
                {
                    MessageBox.Show("Đã xóa hóa đơn thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSHoaDon(dgvDSHoaDon);
                }
                else
                {
                    MessageBox.Show("Xóa không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void btnTimHD_Click(object sender, EventArgs e)
        {
           
            if (txtMAHDtim.Text == "")
            {
                if(cboTinhTrangLoc.SelectedIndex==0)
                {
                    dgvDSHoaDon.DataSource = bal.timHDtheoTinhTrang(true);
                    dgvDSHoaDon.Refresh();
                }
                else if(cboTinhTrangLoc.SelectedIndex==1)
                {
                    dgvDSHoaDon.DataSource=bal.timHDtheoTinhTrang(false); 
                    dgvDSHoaDon.Refresh();
                }
            }
            else
            {
                string mahd=txtMAHDtim.Text;
                dgvDSHoaDon.DataSource = bal.timHDtheoMa(mahd);
                dgvDSHoaDon.Refresh();
            }

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            HoaDon hd = new HoaDon();
            txt_mahd.Text = hd.MAHD;
            dtpNgayLap.Value = hd.NGAYLAP;
            cboNVlapHD.Text = hd.MANV;
            cboKhachHang.Text = hd.MAKH;
            txtTongtien.Text = hd.TONGTIEN.ToString();
            cboTinhtrangHD.Text = "";
        }

        private void dgvDSHoaDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maHD = dgvDSHoaDon.Rows[e.RowIndex].Cells["mahd"].Value.ToString();

                frmCTHD cthd = new frmCTHD(maHD);
                //cthd.ShowDialog();

                //frmCTHD frm = new frmCTHD();

                if (cthd.ShowDialog() == DialogResult.OK)
                {
                    string ketQua = cthd.TraVeTongTien;

                    txtTongtien.Text = ketQua;
                }
            }
        }

        private void cboTinhTrangLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMAHDtim.Text = null;
        }

        private void dgvDSHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
