using BAL;
using BEL;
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
namespace QuanLyQuanNuoc
{
    public partial class QLSanPham : UserControl
    {
        string maSPDangchon;
        string anh;
        public QLSanPham()
        {
            InitializeComponent();
        }

        private void QLSanPham_Load(object sender, EventArgs e)
        {
            cbxTinhTrang.Enabled = false;
            hienThiDsSanPham(dgvSanPham);
            hienthiLoaiSP(cboLoaisp);
        }
        private void hienthiLoaiSP(ComboBox cbo)
        {
            BALQuanLySanPham bAL=new BALQuanLySanPham();
            cbo.DataSource= bAL.layloaiSP();
            cbo.DisplayMember = "tenloai";
            cbo.ValueMember= "maloai";
            cbo.SelectedIndex = -1;
        }
        

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cbxTinhTrang.Enabled = true;
            BALQuanLySanPham bAL = new BALQuanLySanPham();

            anh = dgvSanPham.CurrentRow.Cells[0].Value.ToString();


                if (File.Exists(anh))
                {
                    picAnhSP.Image = Image.FromFile(anh);
                    picAnhSP.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    picAnhSP.Image = null;
                }
            
            
            maSPDangchon = dgvSanPham.CurrentRow.Cells[1].Value.ToString();
            txt_masp.Text = maSPDangchon;
            txt_tensanpham.Text = dgvSanPham.CurrentRow.Cells[2].Value.ToString();
            nudGia.Value = decimal.Parse(dgvSanPham.CurrentRow.Cells[3].Value.ToString());         
            string tenloai = dgvSanPham.CurrentRow.Cells[4].Value.ToString();

            cboLoaisp.Text = bAL.laymaloaiSp(tenloai);
            rtbMota.Text = dgvSanPham.CurrentRow.Cells[5].Value.ToString();
            bool tinhtrang =bool.Parse( dgvSanPham.CurrentRow.Cells[6].Value.ToString());
            if (tinhtrang==true)
            {
                cbxTinhTrang.Checked = false;
            }
            else { cbxTinhTrang.Checked = true; }
        }
        private void hienThiDsSanPham(DataGridView dgv)
        {
            BALQuanLySanPham bAL = new BALQuanLySanPham();
            dgv.DataSource= bAL.layDanhSachSanPham();
            if (dgvSanPham.Columns.Contains("hinhanh"))
                dgvSanPham.Columns["hinhanh"].Visible = false;
            if (dgvSanPham.Columns.Contains("Anh"))
            {
                DataGridViewImageColumn imgCol = (DataGridViewImageColumn)dgvSanPham.Columns["Anh"];
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.HeaderText = "Hình ảnh";
                imgCol.Width = 100;
                dgvSanPham.Columns["Anh"].DisplayIndex = 0;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            
            
            BALQuanLySanPham bal = new BALQuanLySanPham();
            
            SanPham sp=new SanPham(txt_masp.Text,txt_tensanpham.Text,nudGia.Value,anh,cboLoaisp.Text,rtbMota.Text,true);
            
            if (bal.themsp(sp) == true)
            {
                MessageBox.Show("Thêm thành công 1 sản phẩm","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienThiDsSanPham(dgvSanPham);
            }
            else
            {
                MessageBox.Show("Thêm không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            BALQuanLySanPham bal = new BALQuanLySanPham();
            bool tinhtrang=false;
            if (cbxTinhTrang.Checked == false)
            {
                tinhtrang = true;
            }
            
            SanPham sp = new SanPham(txt_masp.Text, txt_tensanpham.Text, nudGia.Value,anh, cboLoaisp.Text, rtbMota.Text, tinhtrang);

            if (bal.suaSP(sp,maSPDangchon))
            {
                MessageBox.Show("Sửa thành công sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                hienThiDsSanPham(dgvSanPham);
            }
            else
            {
                MessageBox.Show("Sửa không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            BALQuanLySanPham bal = new BALQuanLySanPham();
            DialogResult dlg= MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này không!","Thông báo",MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if(dlg == DialogResult.OK)
            {
                if (bal.xoaSanPham(maSPDangchon))
                {
                    MessageBox.Show("Đã xóa sản phẩm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hienThiDsSanPham(dgvSanPham);
                }
                else
                {
                    MessageBox.Show("Xóa không thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            SanPham sanPham = new SanPham();
            txt_masp.Text = sanPham.MASP;
            txt_tensanpham.Text = sanPham.TENSP;
            picAnhSP.Image = null;
            anh = "";
            nudGia.Value = sanPham.GIA;
            cboLoaisp.Text = sanPham.LOAISP;
            rtbMota.Text = sanPham.MOTA;
            cbxTinhTrang.Checked = false;
        }

        private void btnCHonANh_Click(object sender, EventArgs e)
        {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    anh = ofd.FileName;
                    picAnhSP.Image = Image.FromFile(anh);
                    picAnhSP.SizeMode = PictureBoxSizeMode.StretchImage;
                }
        }

        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
