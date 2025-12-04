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
    public partial class QLPhieuNhapHang : UserControl
    {
        BALPhieuNhapHang bal=new BALPhieuNhapHang();
        BALCTPN balCtp=new BALCTPN();
        string maPhieuDangchon;
       
        public QLPhieuNhapHang()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void QLPhieuNhapHang_Load(object sender, EventArgs e)
        {
            hienThiDSphieuNhap(dgvPhieuNhap);
            hienThiDSnv(cboNhanVien);
            HienthiDSmatHang(cboTenNL);
            
        }
        private void hienThiDSphieuNhap(DataGridView dgv)
        {
            dgv.DataSource = bal.layDSphieuNhap();
        }
        private void hienThiDSnv(ComboBox cbo)
        {
            cbo.DataSource = bal.layDSNV();
            cbo.DisplayMember = "tennv";
            cbo.ValueMember = "manv";
        }

        private void gbCTPN_Enter(object sender, EventArgs e)
        {

        }

        private void btnThemPhieu_Click(object sender, EventArgs e)
        {
            

            if (cboNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nhân viên lập phiếu!");
                return;
            }

            string manv = cboNhanVien.SelectedValue.ToString();

            decimal tongTien = 0;

            txtMaphieu.Text = bal.SinhMaPhieu();
            dtpNgayNhap.Value = DateTime.Now;
            cboNhanVien.SelectedIndex = -1;
            dgvCTPN.Rows.Clear();
            lblTongTien.Text = "0";

            PhieuNhapHang pn = new PhieuNhapHang(txtMaphieu.Text, manv, dtpNgayNhap.Value, tongTien);

            if (bal.themPhieu(pn) == true)
            {
                MessageBox.Show("Đã thêm 1 phiếu nhập mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienThiDSphieuNhap(dgvPhieuNhap);
            }
            else
            {
                MessageBox.Show("Thêm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private decimal TinhTongTien()
        {
            decimal tong = 0;

            foreach (DataGridViewRow row in dgvCTPN.Rows)
            {
                if (row.IsNewRow) continue;

                if (decimal.TryParse(row.Cells["ThanhTien"].Value?.ToString(), out decimal thanhTien))
                {
                    tong += thanhTien;
                }
            }

            lblTongTien.Text = tong.ToString(); 
            return tong;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn nhân viên lập phiếu!");
                return;
            }
            decimal tongTien = TinhTongTien();
            string manv = cboNhanVien.SelectedValue.ToString();
            PhieuNhapHang pn=new PhieuNhapHang(txtMaphieu.Text, manv, dtpNgayNhap.Value, tongTien);
            if (bal.LuuPhieu(pn,maPhieuDangchon))
            {
                MessageBox.Show("Đã lưu lại phiếu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienThiDSphieuNhap(dgvPhieuNhap);
            }
            else
            {
                MessageBox.Show("Lưu không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void TinhThanhTien()
        {
            decimal soLuong = nUDsoLuong.Value;
            decimal donGia = 0;
            if (
                decimal.TryParse(txtDongia.Text, out donGia))
            {
                decimal thanhTien = soLuong * donGia;
                lblThanhTien.Text = thanhTien.ToString();
            }
            else
            {
                lblThanhTien.Text = "0";
            }
        }
        private void btnThemMH_Click(object sender, EventArgs e)
        {
            string manl = balCtp.layManl(cboTenNL.Text);
            CTPN ct=new CTPN(txtMaphieu.Text,manl,int.Parse( nUDsoLuong.Value.ToString()),decimal.Parse(txtDongia.Text),decimal.Parse(lblThanhTien.Text));
            if (balCtp.themMatHang(ct))
            {
                MessageBox.Show("Đã thêm 1 mặt hàng mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            }
            else
            {
                MessageBox.Show("Thêm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            hienThiDSchitiet(dgvCTPN);
        }
        private void hienThiDSchitiet(DataGridView dgv)
        {
            dgv.DataSource = balCtp.layDSctPN(maPhieuDangchon);
        }
        private void HienthiDSmatHang(ComboBox cbo)
        {
            cbo.DataSource = balCtp.layDsNguyenLieu();
            cbo.DisplayMember = "Tennl";
            cbo.ValueMember = "manl";
            cbo.SelectedIndex = -1;
        }
        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            maPhieuDangchon = dgvPhieuNhap.CurrentRow.Cells[0].Value.ToString();
            txtMaphieu.Text = maPhieuDangchon;
            dtpNgayNhap.Value= Convert.ToDateTime( dgvPhieuNhap.CurrentRow.Cells[2].Value.ToString());
            cboNhanVien.Text= dgvPhieuNhap.CurrentRow.Cells[1].Value.ToString();
            lblTongTien.Text= dgvPhieuNhap.CurrentRow.Cells[3].Value.ToString();

            hienThiDSchitiet(dgvCTPN);
        }

        private void dgvCTPN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cboTenNL.Text= dgvCTPN.CurrentRow.Cells[0].Value.ToString();
            nUDsoLuong.Value= int.Parse( dgvCTPN.CurrentRow.Cells[1].Value.ToString());
            txtDongia.Text= dgvCTPN.CurrentRow.Cells[2].Value.ToString();
            lblThanhTien.Text= dgvCTPN.CurrentRow.Cells[3].Value.ToString();
           
        }

        private void nUDsoLuong_ValueChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        private void txtDongia_TextChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        private void btnXoaMH_Click(object sender, EventArgs e)
        {
            string manl = balCtp.layManl(cboTenNL.Text);
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn xóa mặt hàng này không!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dlg == DialogResult.OK)
            {
                if (balCtp.xoaMatHang(manl))
                {
                    MessageBox.Show("Đã xóa 1 mặt hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //hienThiDSphieuNhap(dgvPhieuNhap);
                }
                else
                {
                    MessageBox.Show("Xóa không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                hienThiDSchitiet(dgvCTPN);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn hủy phiếu nhập hàng này không!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dlg == DialogResult.OK)
            {
                if (bal.huyPhieu(maPhieuDangchon))
                {
                    MessageBox.Show("Đã hủy 1 phiếu nhập hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    balCtp.xoaAlltheoPhieu(maPhieuDangchon);
                    hienThiDSphieuNhap(dgvPhieuNhap);
                }
                else
                {
                    MessageBox.Show("Hủy không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            PhieuNhapHang pn = new PhieuNhapHang();
            CTPN ct=new CTPN();

            txtMaphieu.Text = pn.Maphieu;
            dtpNgayNhap.Value=pn.Ngaynhap;
            cboNhanVien.SelectedIndex = -1;
            lblTongTien.Text = pn.Tongtien.ToString();

            cboTenNL.SelectedIndex = -1;
            nUDsoLuong.Value = ct.Slnhap;
            txtDongia.Text=ct.Giadonvi.ToString();
            lblThanhTien.Text=ct.Thanhtien.ToString();
        }

        private void btnTimPN_Click(object sender, EventArgs e)
        {
            dgvPhieuNhap.DataSource = bal.timPhieuTheoMa(txtMaPTim.Text);
            dgvPhieuNhap.Refresh();
        }

        private void btnXemAll_Click(object sender, EventArgs e)
        {
            txtMaPTim.Text = null;
            hienThiDSphieuNhap(dgvPhieuNhap);
        }
    }
}
