using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanNuoc
{
    public partial class TrangChu : UserControl
    {
        public TrangChu()
        {
            InitializeComponent();
        }

        private void TrangChu_Load(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Form frmCha = this.FindForm(); 

            if (frmCha != null)
            {
                frmCha.Close();
                MessageBox.Show("Đã đăng xuất","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
