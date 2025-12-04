using BAL;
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
namespace QuanLyQuanNuoc
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

      

       
        private void gbDangNhap_Enter(object sender, EventArgs e)
        {

        }

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPass.Checked)
            {
                txtMatKhau.PasswordChar = '\0';
            }
            else
            {
                txtMatKhau.PasswordChar = '*';
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            BALDangNhap bAL=new BALDangNhap();
            string tk=txtTaiKhoan.Text;
            string mk=txtMatKhau.Text;
            TaiKhoan taikhoan=new TaiKhoan(tk,mk);

            if(tk==null||mk==null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(bAL.dangnhap(taikhoan))
                {
                    MessageBox.Show("Đăng nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide(); 

                    frmTrangChu frm = new frmTrangChu();

                   
                    frm.FormClosed += (s, args) => this.Show();

                    frm.Show();
                }
                else
                {
                    MessageBox.Show("Thông tin đăng nhập không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }
    }
}
