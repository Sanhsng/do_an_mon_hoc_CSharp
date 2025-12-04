namespace QuanLyQuanNuoc
{
    partial class DoanhThu
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpTungay = new System.Windows.Forms.DateTimePicker();
            this.dtpDenngay = new System.Windows.Forms.DateTimePicker();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.madt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaylap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tonghoadon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tongsanpham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tongdoanhthu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTim = new System.Windows.Forms.Button();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnHienThiAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(484, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "Doanh Thu";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Từ Ngày :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(31, 144);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Đến Ngày :";
            // 
            // dtpTungay
            // 
            this.dtpTungay.Location = new System.Drawing.Point(124, 88);
            this.dtpTungay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpTungay.Name = "dtpTungay";
            this.dtpTungay.Size = new System.Drawing.Size(243, 22);
            this.dtpTungay.TabIndex = 3;
            // 
            // dtpDenngay
            // 
            this.dtpDenngay.Location = new System.Drawing.Point(128, 139);
            this.dtpDenngay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDenngay.Name = "dtpDenngay";
            this.dtpDenngay.Size = new System.Drawing.Size(239, 22);
            this.dtpDenngay.TabIndex = 4;
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.madt,
            this.ngaylap,
            this.tonghoadon,
            this.tongsanpham,
            this.tongdoanhthu});
            this.dgvDoanhThu.Location = new System.Drawing.Point(34, 210);
            this.dgvDoanhThu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.RowHeadersWidth = 62;
            this.dgvDoanhThu.RowTemplate.Height = 28;
            this.dgvDoanhThu.Size = new System.Drawing.Size(806, 251);
            this.dgvDoanhThu.TabIndex = 5;
            // 
            // madt
            // 
            this.madt.DataPropertyName = "madt";
            this.madt.HeaderText = "Mã Doanh Thu";
            this.madt.MinimumWidth = 6;
            this.madt.Name = "madt";
            this.madt.Width = 125;
            // 
            // ngaylap
            // 
            this.ngaylap.DataPropertyName = "ngaylap";
            this.ngaylap.HeaderText = "Ngày";
            this.ngaylap.MinimumWidth = 8;
            this.ngaylap.Name = "ngaylap";
            this.ngaylap.Width = 150;
            // 
            // tonghoadon
            // 
            this.tonghoadon.DataPropertyName = "tonghoadon";
            this.tonghoadon.HeaderText = "Số Hóa Đơn";
            this.tonghoadon.MinimumWidth = 8;
            this.tonghoadon.Name = "tonghoadon";
            this.tonghoadon.Width = 150;
            // 
            // tongsanpham
            // 
            this.tongsanpham.DataPropertyName = "tongsanpham";
            this.tongsanpham.HeaderText = "Số Sản Phẩm";
            this.tongsanpham.MinimumWidth = 8;
            this.tongsanpham.Name = "tongsanpham";
            this.tongsanpham.Width = 150;
            // 
            // tongdoanhthu
            // 
            this.tongdoanhthu.DataPropertyName = "tongdoanhthu";
            this.tongdoanhthu.HeaderText = "Doanh Thu";
            this.tongdoanhthu.MinimumWidth = 8;
            this.tongdoanhthu.Name = "tongdoanhthu";
            this.tongdoanhthu.Width = 150;
            // 
            // btnTim
            // 
            this.btnTim.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.timkiem;
            this.btnTim.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTim.Location = new System.Drawing.Point(447, 94);
            this.btnTim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(73, 53);
            this.btnTim.TabIndex = 7;
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // chartDoanhThu
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend1);
            this.chartDoanhThu.Location = new System.Drawing.Point(861, 45);
            this.chartDoanhThu.Name = "chartDoanhThu";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartDoanhThu.Series.Add(series1);
            this.chartDoanhThu.Size = new System.Drawing.Size(590, 456);
            this.chartDoanhThu.TabIndex = 8;
            this.chartDoanhThu.Text = "Thống kê";
            // 
            // btnHienThiAll
            // 
            this.btnHienThiAll.Location = new System.Drawing.Point(564, 111);
            this.btnHienThiAll.Name = "btnHienThiAll";
            this.btnHienThiAll.Size = new System.Drawing.Size(103, 36);
            this.btnHienThiAll.TabIndex = 9;
            this.btnHienThiAll.Text = "Xem tất cả";
            this.btnHienThiAll.UseVisualStyleBackColor = true;
            this.btnHienThiAll.Click += new System.EventHandler(this.btnHienThiAll_Click);
            // 
            // DoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnHienThiAll);
            this.Controls.Add(this.chartDoanhThu);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.dgvDoanhThu);
            this.Controls.Add(this.dtpDenngay);
            this.Controls.Add(this.dtpTungay);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "DoanhThu";
            this.Size = new System.Drawing.Size(1685, 654);
            this.Load += new System.EventHandler(this.DoanhThu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpTungay;
        private System.Windows.Forms.DateTimePicker dtpDenngay;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private System.Windows.Forms.Button btnHienThiAll;
        private System.Windows.Forms.DataGridViewTextBoxColumn madt;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaylap;
        private System.Windows.Forms.DataGridViewTextBoxColumn tonghoadon;
        private System.Windows.Forms.DataGridViewTextBoxColumn tongsanpham;
        private System.Windows.Forms.DataGridViewTextBoxColumn tongdoanhthu;
    }
}
