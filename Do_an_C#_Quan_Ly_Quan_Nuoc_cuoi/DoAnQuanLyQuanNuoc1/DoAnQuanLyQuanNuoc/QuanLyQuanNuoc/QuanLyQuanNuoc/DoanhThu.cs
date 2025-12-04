using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BAL;
using BEL;

namespace QuanLyQuanNuoc
{
    public partial class DoanhThu : UserControl
    {
        BALDoanhThu bal=new BALDoanhThu();
        public DoanhThu()
        {
            InitializeComponent();
        }

        private void DoanhThu_Load(object sender, EventArgs e)
        {
            hienThiDSDoanhThu(dgvDoanhThu);
            VeBieuDo();
        }
        private void hienThiDSDoanhThu(DataGridView dgv)
        {
            bal.layVaLuuDsDoanhThu();
            dgv.DataSource = bal.LayDuLieuDoanhThu();
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTungay.Value;
            DateTime denNgay= dtpDenngay.Value;

            dgvDoanhThu.DataSource=bal.timDoanhThu(tuNgay, denNgay);
        }

        private void btnHienThiAll_Click(object sender, EventArgs e)
        {
            hienThiDSDoanhThu(dgvDoanhThu);
        }
        private void VeBieuDo()
        {
            DataTable dt = bal.LayDuLieuDoanhThu();

            chartDoanhThu.Series.Clear();
            chartDoanhThu.ChartAreas.Clear();
            chartDoanhThu.ChartAreas.Add("DoanhThu");

            Series sDoanhThu = new Series("Tổng doanh thu");
            sDoanhThu.ChartType = SeriesChartType.Column;
            sDoanhThu.Color = Color.Green;

            //// 2. Series số sản phẩm
            //Series sSanPham = new Series("Tổng sản phẩm");
            //sSanPham.ChartType = SeriesChartType.Line;
            //sSanPham.Color = Color.Orange;
            //sSanPham.BorderWidth = 2;

            //// 3. Series số hóa đơn
            //Series sHoaDon = new Series("Số hóa đơn");
            //sHoaDon.ChartType = SeriesChartType.Line;
            //sHoaDon.Color = Color.Blue;
            //sHoaDon.BorderWidth = 2;

            foreach (DataRow row in dt.Rows)
            {
                string ngay = Convert.ToDateTime(row["ngaylap"]).ToString("dd/MM");

                decimal doanhThu = Convert.ToDecimal(row["tongdoanhthu"]);
                //int soSP = Convert.ToInt32(row["tongsanpham"]);
                //int soHD = Convert.ToInt32(row["tonghoadon"]);

                sDoanhThu.Points.AddXY(ngay, doanhThu);
                //sSanPham.Points.AddXY(ngay, soSP);
                //sHoaDon.Points.AddXY(ngay, soHD);
            }

            chartDoanhThu.Series.Add(sDoanhThu);
            //chartDoanhThu.Series.Add(sSanPham);
            //chartDoanhThu.Series.Add(sHoaDon);
        }


    }
}
