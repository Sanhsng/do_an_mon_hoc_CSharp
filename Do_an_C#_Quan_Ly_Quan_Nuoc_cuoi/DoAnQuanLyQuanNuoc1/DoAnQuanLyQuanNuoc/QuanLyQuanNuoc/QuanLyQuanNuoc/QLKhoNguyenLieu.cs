using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BEL;
using BAL;
namespace QuanLyQuanNuoc
{
    public partial class QLKhoNguyenLieu : UserControl
    {
        BALKhoNguyenLieu bal = new BALKhoNguyenLieu();
        string maNLDangCHon;
        public QLKhoNguyenLieu()
        {
            InitializeComponent();
        }

        private void QLKhoNguyenLieu_Load(object sender, EventArgs e)
        {
            hienThiDSNguyenLieu(dgvKhoNL);
        }
        private void hienThiDSNguyenLieu(DataGridView dgv)
        {
            dgv.DataSource = bal.layDuLieuKho();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            int slt = int.Parse(txtSLT.Text);
            KhoNguyenLieu nl = new KhoNguyenLieu(txtMaNL.Text, txtTenNL.Text, txtDonVi.Text, slt);
            if (bal.themNguyenLieu(nl))
            {
                MessageBox.Show("Thêm thành công 1 nguyên liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienThiDSNguyenLieu(dgvKhoNL);
            }
            else
            {
                MessageBox.Show("Thêm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        

        private void btnSua_Click(object sender, EventArgs e)
        {
            int slt = int.Parse(txtSLT.Text);
            KhoNguyenLieu nl = new KhoNguyenLieu(txtMaNL.Text, txtTenNL.Text, txtDonVi.Text, slt);
            if (bal.capNhatNL(nl, maNLDangCHon))
            {
                MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienThiDSNguyenLieu(dgvKhoNL);
            }
            else
            {
                MessageBox.Show("Cập nhật không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dig = MessageBox.Show("Bạn có chắc muốn xóa nguyên liệu này không!", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dig == DialogResult.Yes)
            {
                if (bal.xoaNguyenLieu(maNLDangCHon))
                {
                    MessageBox.Show("Đã xóa 1 nguyên liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSNguyenLieu(dgvKhoNL);
                }
                else
                {
                    MessageBox.Show("Xóa không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }
        

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            KhoNguyenLieu nl = new KhoNguyenLieu();
            txtMaNL.Text = nl.MANL;
            txtTenNL.Text = nl.TENNL;
            txtDonVi.Text = nl.DONVI;
            txtSLT.Text = nl.SLT.ToString();

        }

        private void dgvKhoNL_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            maNLDangCHon = dgvKhoNL.CurrentRow.Cells[0].Value.ToString();
            txtMaNL.Text = maNLDangCHon;
            txtTenNL.Text = dgvKhoNL.CurrentRow.Cells[1].Value.ToString();
            txtDonVi.Text = dgvKhoNL.CurrentRow.Cells[2].Value.ToString();
            txtSLT.Text = dgvKhoNL.CurrentRow.Cells[3].Value.ToString();
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            int slt = int.Parse(txtSLT.Text);
            KhoNguyenLieu nl = new KhoNguyenLieu(txtMaNL.Text, txtTenNL.Text, txtDonVi.Text, slt);
            if (bal.capNhatNL(nl, maNLDangCHon))
            {
                MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienThiDSNguyenLieu(dgvKhoNL);
            }
            else
            {
                MessageBox.Show("Cập nhật không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}