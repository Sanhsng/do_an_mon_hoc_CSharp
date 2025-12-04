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
    public partial class frmCTHD : Form
    {
        BALCTHD bal=new BALCTHD();
        public string TraVeTongTien { get; private set; }

        private string _maHoaDon;
        
        public frmCTHD()
        {
            InitializeComponent();
        }
        private void gbCTHD_Enter(object sender, EventArgs e)
        {

        }

        private void frmCTHD_Load(object sender, EventArgs e)
        {
            hienthiSP(cboSanPham);
            hienthiDSCTHD(dgvCTHD,_maHoaDon);
            phanLoaiHD();
        }
        private void hienthiSP(ComboBox cbo)
        {
            cbo.DataSource = bal.laysp();
            cbo.DisplayMember = "tensp";
            cbo.ValueMember = "masp";
            cbo.SelectedIndex = -1;
        }
        private void hienthiDSCTHD(DataGridView dgv,string mahd)
        {
            dgv.DataSource = bal.layCTHDtheoMAHD(mahd);
            lblMahd.Text = mahd;
        }
        private void phanLoaiHD()
        {
            if(bal.layTinhTrangTheoHD(_maHoaDon))
            {
                btnThem.Enabled=false;
                btnSua.Enabled=false;
                btnXoa.Enabled=false;
                btnLamMoi.Enabled=false;
            }
        }
        public frmCTHD(string maHD)
        {
            InitializeComponent();
            _maHoaDon = maHD;
        }

        private void TinhThanhTien()
        {
            decimal soLuong = nUDSoluong.Value;
            decimal donGia = 0;
            if (decimal.TryParse(txtDonGia.Text, out donGia))
            {
                decimal thanhTien = soLuong * donGia;
                txtThanhTien.Text = thanhTien.ToString();
            }
            else
            {
                txtThanhTien.Text = "0";
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            //string spMoi = cboSanPham.Text.Trim();
            //bool daTrung = false;

            //foreach (DataGridViewRow row in dgvCTHD.Rows)
            //{
            //    if (row.IsNewRow) continue;
            //    string sdtHienTai = row.Cells["SDT"].Value?.ToString().Trim();

            //    if (sdtHienTai == sdtMoi)
            //    {
            //        daTrung = true;
            //        break;
            //    }
            //}

            //if (daTrung)
            //{
            //    MessageBox.Show("Số điện thoại đã tồn tại. Vui lòng nhập số khác.", "Trùng số điện thoại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //else
            //{
                string masp = bal.layMasp(cboSanPham.Text);
            int soluong = int.Parse(nUDSoluong.Value.ToString());
            CTHD ct=new CTHD(lblMahd.Text,masp,soluong, txtDonGia.Text,txtThanhTien.Text);
            if (bal.themCthd(ct) == true)
            {
                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienthiDSCTHD(dgvCTHD, _maHoaDon);
            }
            else
            {
                MessageBox.Show("Thêm thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            string masp = bal.layMasp(cboSanPham.Text);

            int soluong = int.Parse(nUDSoluong.Value.ToString());
            CTHD ct = new CTHD(lblMahd.Text, masp, soluong, txtDonGia.Text, txtThanhTien.Text);
            if (bal.suaCThd(ct,_maHoaDon, masp))
            {
                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienthiDSCTHD(dgvCTHD, _maHoaDon);
            }
            else
            {
                MessageBox.Show("Sửa thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string mahd=lblMahd.Text;
            string masp = dgvCTHD.CurrentRow.Cells["masp"].Value.ToString();
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn xóa món này không!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dlg == DialogResult.OK)
            {
                if (bal.huyCThd(mahd ,masp))
                {
                    MessageBox.Show("Đã xóa món thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienthiDSCTHD(dgvCTHD,mahd);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void dgvCTHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cboSanPham.Text = dgvCTHD.CurrentRow.Cells[1].Value.ToString();
            nUDSoluong.Text = dgvCTHD.CurrentRow.Cells[2].Value.ToString();
           
            txtDonGia.Text = dgvCTHD.CurrentRow.Cells[3].Value.ToString();
            txtThanhTien.Text = dgvCTHD.CurrentRow.Cells[4].Value.ToString();
        }
        

        private void nUDSoluong_ValueChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            CTHD ct = new CTHD();
            cboSanPham.SelectedIndex = -1;
            nUDSoluong.Value = 0;
            txtDonGia.Text = ct.Dongia;
            txtThanhTien.Text = ct.Thanhtien;
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            int slt = int.Parse(bal.laySLTCF());
            //string lsp=bal.layLoaisp(cboSanPham.se)
            //string loaisp = bal.layLoaisp(cboSanPham.SelectedText);
            if (cboSanPham.SelectedIndex==0||cboSanPham.SelectedIndex==1)
            {
                if (slt ==0)
                {
                    MessageBox.Show("Không còn nguyên liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    DataRowView selectedRow = cboSanPham.SelectedItem as DataRowView;
                    if (selectedRow != null)
                    {

                        decimal donGia = Convert.ToDecimal(selectedRow["gia"]);
                        txtDonGia.Text = donGia.ToString();
                        TinhThanhTien();
                    }

                }
            }
            else
            {
                DataRowView selectedRow = cboSanPham.SelectedItem as DataRowView;
                if (selectedRow != null)
                {

                    decimal donGia = Convert.ToDecimal(selectedRow["gia"]);
                    txtDonGia.Text = donGia.ToString();
                    TinhThanhTien();
                }

            }
        }
            

        
        public string TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvCTHD.Rows)
            {
                if (row.Cells["thanhtien"].Value != null)
                {
                    decimal tien = 0;
                    decimal.TryParse(row.Cells["thanhtien"].Value.ToString(), out tien);
                    tong += tien;
                }
            }
            return tong.ToString();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            TraVeTongTien = TinhTongTien();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
