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
    public partial class QLKhachHang : UserControl
    {
        BALKhachHang bal=new BALKhachHang();
        string makhDangChon;
        public QLKhachHang()
        {
            InitializeComponent();
        }

        private void QLKhachHang_Load(object sender, EventArgs e)
        {
            hienThiDSKH(dgvKhachHang);
        }
        private void hienThiDSKH(DataGridView dgv)
        {
            dgv.DataSource = bal.layDSKH();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string sdtMoi = txtSDT.Text.Trim();
            bool daTrung = false;

            foreach (DataGridViewRow row in dgvKhachHang.Rows)
            {
                if (row.IsNewRow) continue;
                string sdtHienTai = row.Cells["SDT"].Value?.ToString().Trim();

                if (sdtHienTai == sdtMoi)
                {
                    daTrung = true;
                    break;
                }
            }
            if (daTrung)
            {
                MessageBox.Show("Số điện thoại đã tồn tại. Vui lòng nhập số khác.", "Trùng số điện thoại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                KhachHang kh = new KhachHang(txtMakh.Text, txtTenkh.Text, txtSDT.Text, txtEmail.Text);
                if (bal.themkh(kh) == true)
                {
                    MessageBox.Show("Thêm khách hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSKH(dgvKhachHang);
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sdtMoi = txtSDT.Text.Trim();
            bool daTrung = false;

            foreach (DataGridViewRow row in dgvKhachHang.Rows)
            {
                if (row.IsNewRow) continue;
                string sdtHienTai = row.Cells["SDT"].Value?.ToString().Trim();

                if (sdtHienTai == sdtMoi)
                {
                    daTrung = true;
                    break;
                }
            }
            if (daTrung)
            {
                MessageBox.Show("Số điện thoại đã tồn tại. Vui lòng nhập số khác.", "Trùng số điện thoại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                KhachHang kh = new KhachHang(txtMakh.Text, txtTenkh.Text, txtSDT.Text, txtEmail.Text);
                if (bal.suaKh(kh, makhDangChon) == true)
                {
                    MessageBox.Show("Sửa thông tin khách hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSKH(dgvKhachHang);
                }
                else
                {
                    MessageBox.Show("Sửa thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này không!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dlg == DialogResult.OK)
            {
                if (bal.xoaKh(makhDangChon))
                {
                    MessageBox.Show("Đã xóa khách hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSKH(dgvKhachHang);
                }
                else
                {
                    MessageBox.Show("Xóa không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            KhachHang kh = new KhachHang();
            txtMakh.Text = kh.MAkh;
            txtTenkh.Text=kh.Tenkh;
            txtSDT.Text = kh.Sdt;
            txtEmail.Text = kh.Email;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            makhDangChon = dgvKhachHang.CurrentRow.Cells[0].Value.ToString();
            txtMakh.Text = makhDangChon;
            txtTenkh.Text= dgvKhachHang.CurrentRow.Cells[1].Value.ToString();
            txtSDT.Text= dgvKhachHang.CurrentRow.Cells[2].Value.ToString();
            txtEmail.Text= dgvKhachHang.CurrentRow.Cells[3].Value.ToString();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            
            dgvKhachHang.DataSource=bal.timKH(txtMakh.Text);
            dgvKhachHang.Refresh();
        }
    }
}
