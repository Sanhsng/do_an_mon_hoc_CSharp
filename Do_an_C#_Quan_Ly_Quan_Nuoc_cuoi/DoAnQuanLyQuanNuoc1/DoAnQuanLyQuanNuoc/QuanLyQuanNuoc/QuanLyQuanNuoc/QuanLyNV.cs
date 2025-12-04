using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using BAL;
using BEL;
namespace QuanLyQuanNuoc
{
    public partial class QuanLyNV : UserControl
    {
        BALQLNhanVien balQLNV = new BALQLNhanVien();
        string duongDanAnhNV;
        string maNvDangChon;
        public QuanLyNV()
        {
            InitializeComponent();
        }

        

        private void QuanLyNV_Load(object sender, EventArgs e)
        {
            cbxTinhtrangNV.Enabled = false;
            hienThiDSNhanVien(dgvDSNhanVIen);
        }
        private void hienThiDSNhanVien(DataGridView dgv)
        {
            dgv.DataSource = balQLNV.layDanhSachNhanVien();
            
            
            if (dgvDSNhanVIen.Columns.Contains("hinhanh"))
                dgvDSNhanVIen.Columns["hinhanh"].Visible = false;
            if (dgvDSNhanVIen.Columns.Contains("Anh"))
            {
                DataGridViewImageColumn imgCol = (DataGridViewImageColumn)dgvDSNhanVIen.Columns["Anh"];
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.HeaderText = "Hình ảnh";
                dgvDSNhanVIen.Columns["Anh"].DisplayIndex = 0;
            }
                
        }
        

        private void btnChonanh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog opf = new OpenFileDialog())
            {
                
                opf.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (opf.ShowDialog() == DialogResult.OK)
                {
                    duongDanAnhNV = opf.FileName;
                    picNV.Image = Image.FromFile(duongDanAnhNV);
                    picNV.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sdtMoi = txt_SoDienThoai.Text.Trim();
            bool daTrung = false;

            foreach (DataGridViewRow row in dgvDSNhanVIen.Rows)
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

                string gioitinh;
                if (rdB_Nam.Checked)
                {
                    gioitinh = rdB_Nam.Text;
                }
                else
                {
                    gioitinh = rdB_Nu.Text;
                }
                NhanVien nv = new NhanVien(txtMaNV.Text, txt_HoTen.Text, dTP_NgaySinh.Value, gioitinh, txt_SoDienThoai.Text, txt_DiaChi.Text, dTP_NgayVaoLam.Value, duongDanAnhNV, true);

                if (balQLNV.themNhanVien(nv) )
                {
                    MessageBox.Show("Thêm thành công 1 nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSNhanVien(dgvDSNhanVIen);
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void dgvDSNhanVIen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cbxTinhtrangNV.Enabled = true;

            duongDanAnhNV = dgvDSNhanVIen.CurrentRow.Cells[0].Value.ToString();


            if (File.Exists(duongDanAnhNV))
            {
                picNV.Image = Image.FromFile(duongDanAnhNV);
                picNV.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                picNV.Image = null;
            }


            maNvDangChon = dgvDSNhanVIen.CurrentRow.Cells[1].Value.ToString();
            txtMaNV.Text = maNvDangChon;
            txt_HoTen.Text = dgvDSNhanVIen.CurrentRow.Cells[2].Value.ToString();
            dTP_NgaySinh.Value = DateTime.Parse(dgvDSNhanVIen.CurrentRow.Cells[3].Value.ToString());

            string gioitinh = dgvDSNhanVIen.CurrentRow.Cells[4].Value.ToString();

            if(gioitinh=="Nam")
            {
                rdB_Nam.Checked = true;
            }
            else
            {
                rdB_Nu.Checked = true;
            }
            txt_SoDienThoai.Text = dgvDSNhanVIen.CurrentRow.Cells[5].Value.ToString();
            txt_DiaChi.Text = dgvDSNhanVIen.CurrentRow.Cells[6].Value.ToString();
            dTP_NgayVaoLam.Value= DateTime.Parse(dgvDSNhanVIen.CurrentRow.Cells[7].Value.ToString());
            bool tinhtrang = bool.Parse(dgvDSNhanVIen.CurrentRow.Cells[8].Value.ToString());
            if (tinhtrang == true)
            {
                cbxTinhtrangNV.Checked = true;
            }
            else { cbxTinhtrangNV.Checked = false; }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            //string sdtMoi = txt_SoDienThoai.Text.Trim();
            //bool daTrung = false;

            //foreach (DataGridViewRow row in dgvDSNhanVIen.Rows)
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
                bool tinhtrang = false;
                if (cbxTinhtrangNV.Checked == true)
                {
                    tinhtrang = true;
                }

                string gioitinh;
                if (rdB_Nam.Checked)
                {
                    gioitinh = rdB_Nam.Text;
                }
                else
                {
                    gioitinh = rdB_Nu.Text;
                }
                NhanVien nv = new NhanVien(txtMaNV.Text, txt_HoTen.Text, dTP_NgaySinh.Value, gioitinh, txt_SoDienThoai.Text, txt_DiaChi.Text, dTP_NgayVaoLam.Value, duongDanAnhNV, tinhtrang);

                if (balQLNV.suaNhanVien(nv, maNvDangChon))
                {
                    MessageBox.Show("Sửa thành công nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSNhanVien(dgvDSNhanVIen);
                }
                else
                {
                    MessageBox.Show("Sửa thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult dlg = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này không!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (dlg == DialogResult.OK)
            {
                if (balQLNV.xoaNhanVien(maNvDangChon))
                {
                    MessageBox.Show("Đã xóa 1 nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDSNhanVien(dgvDSNhanVIen);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            NhanVien nv=new NhanVien();
            txtMaNV.Text = nv.MANV;
            txt_HoTen.Text = nv.TENNV;
            dTP_NgaySinh.Value = nv.NGAYSINH;
            rdB_Nam.Checked = false;
            rdB_Nu.Checked = false;
            picNV.Image = null;
            duongDanAnhNV = "";
            txt_DiaChi.Text = nv.DIACHI;
            txt_SoDienThoai.Text = nv.SDT;
            dTP_NgayVaoLam.Value = nv.NGAYVAOLAM;
            cbxTinhtrangNV.Checked = false;
        }
    }
}
