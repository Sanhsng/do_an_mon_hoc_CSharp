namespace QuanLyQuanNuoc
{
    partial class QLPhieuNhapHang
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QLPhieuNhapHang));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpNgayNhap = new System.Windows.Forms.DateTimePicker();
            this.btnThemMH = new System.Windows.Forms.Button();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.nUDsoLuong = new System.Windows.Forms.NumericUpDown();
            this.dgvCTPN = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDongia = new System.Windows.Forms.TextBox();
            this.lblThanhTien = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txtMaphieu = new System.Windows.Forms.TextBox();
            this.dgvPhieuNhap = new System.Windows.Forms.DataGridView();
            this.mapn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tennv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaynhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tongtien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbThongtinPhieu = new System.Windows.Forms.GroupBox();
            this.btnThemPhieu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.gbCTPN = new System.Windows.Forms.GroupBox();
            this.cboTenNL = new System.Windows.Forms.ComboBox();
            this.btnXoaMH = new System.Windows.Forms.Button();
            this.gbDSPN = new System.Windows.Forms.GroupBox();
            this.btnXemAll = new System.Windows.Forms.Button();
            this.btnTimPN = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMaPTim = new System.Windows.Forms.TextBox();
            this.tenhang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slnhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.giadonvi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.thanhtien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.nUDsoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCTPN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuNhap)).BeginInit();
            this.gbThongtinPhieu.SuspendLayout();
            this.gbCTPN.SuspendLayout();
            this.gbDSPN.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(9, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ngày nhập";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dtpNgayNhap
            // 
            this.dtpNgayNhap.Location = new System.Drawing.Point(111, 63);
            this.dtpNgayNhap.Name = "dtpNgayNhap";
            this.dtpNgayNhap.Size = new System.Drawing.Size(200, 22);
            this.dtpNgayNhap.TabIndex = 1;
            // 
            // btnThemMH
            // 
            this.btnThemMH.BackColor = System.Drawing.Color.Navy;
            this.btnThemMH.FlatAppearance.BorderSize = 0;
            this.btnThemMH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThemMH.ForeColor = System.Drawing.Color.White;
            this.btnThemMH.Location = new System.Drawing.Point(493, 22);
            this.btnThemMH.Name = "btnThemMH";
            this.btnThemMH.Size = new System.Drawing.Size(143, 42);
            this.btnThemMH.TabIndex = 2;
            this.btnThemMH.Text = "Thêm mặt hàng";
            this.btnThemMH.UseVisualStyleBackColor = false;
            this.btnThemMH.Click += new System.EventHandler(this.btnThemMH_Click);
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(111, 94);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(121, 24);
            this.cboNhanVien.TabIndex = 3;
            // 
            // nUDsoLuong
            // 
            this.nUDsoLuong.Location = new System.Drawing.Point(351, 34);
            this.nUDsoLuong.Name = "nUDsoLuong";
            this.nUDsoLuong.Size = new System.Drawing.Size(120, 22);
            this.nUDsoLuong.TabIndex = 4;
            this.nUDsoLuong.ValueChanged += new System.EventHandler(this.nUDsoLuong_ValueChanged);
            // 
            // dgvCTPN
            // 
            this.dgvCTPN.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvCTPN.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCTPN.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tenhang,
            this.slnhap,
            this.giadonvi,
            this.thanhtien});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Menu;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.RoyalBlue;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCTPN.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvCTPN.Location = new System.Drawing.Point(12, 113);
            this.dgvCTPN.Name = "dgvCTPN";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCTPN.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvCTPN.RowHeadersWidth = 51;
            this.dgvCTPN.RowTemplate.Height = 24;
            this.dgvCTPN.Size = new System.Drawing.Size(599, 456);
            this.dgvCTPN.TabIndex = 5;
            this.dgvCTPN.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCTPN_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(9, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 17);
            this.label2.TabIndex = 6;
            this.label2.Text = "Nhân viên";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(16, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 17);
            this.label3.TabIndex = 7;
            this.label3.Text = "Tổng tiền:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(11, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 17);
            this.label4.TabIndex = 8;
            this.label4.Text = "Thành tiền:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label5.Location = new System.Drawing.Point(260, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 17);
            this.label5.TabIndex = 9;
            this.label5.Text = "Đơn giá:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(252, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 17);
            this.label6.TabIndex = 10;
            this.label6.Text = "Số lượng";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label7.Location = new System.Drawing.Point(9, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 17);
            this.label7.TabIndex = 11;
            this.label7.Text = "Tên hàng";
            // 
            // txtDongia
            // 
            this.txtDongia.Location = new System.Drawing.Point(351, 63);
            this.txtDongia.Name = "txtDongia";
            this.txtDongia.Size = new System.Drawing.Size(100, 22);
            this.txtDongia.TabIndex = 14;
            this.txtDongia.TextChanged += new System.EventHandler(this.txtDongia_TextChanged);
            // 
            // lblThanhTien
            // 
            this.lblThanhTien.AutoSize = true;
            this.lblThanhTien.Location = new System.Drawing.Point(115, 63);
            this.lblThanhTien.Name = "lblThanhTien";
            this.lblThanhTien.Size = new System.Drawing.Size(0, 16);
            this.lblThanhTien.TabIndex = 15;
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Location = new System.Drawing.Point(119, 124);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(0, 16);
            this.lblTongTien.TabIndex = 16;
            // 
            // btnLuu
            // 
            this.btnLuu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLuu.BackgroundImage")));
            this.btnLuu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Location = new System.Drawing.Point(415, 93);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(49, 38);
            this.btnLuu.TabIndex = 17;
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnHuy.BackgroundImage")));
            this.btnHuy.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHuy.FlatAppearance.BorderSize = 0;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Location = new System.Drawing.Point(415, 44);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(49, 42);
            this.btnHuy.TabIndex = 18;
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label10.Location = new System.Drawing.Point(9, 30);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(74, 17);
            this.label10.TabIndex = 19;
            this.label10.Text = "Mã phiếu";
            // 
            // txtMaphieu
            // 
            this.txtMaphieu.Location = new System.Drawing.Point(111, 24);
            this.txtMaphieu.Name = "txtMaphieu";
            this.txtMaphieu.Size = new System.Drawing.Size(100, 22);
            this.txtMaphieu.TabIndex = 20;
            // 
            // dgvPhieuNhap
            // 
            this.dgvPhieuNhap.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhieuNhap.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuNhap.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mapn,
            this.tennv,
            this.ngaynhap,
            this.tongtien});
            this.dgvPhieuNhap.GridColor = System.Drawing.Color.Silver;
            this.dgvPhieuNhap.Location = new System.Drawing.Point(6, 73);
            this.dgvPhieuNhap.Name = "dgvPhieuNhap";
            this.dgvPhieuNhap.RowHeadersWidth = 51;
            this.dgvPhieuNhap.RowTemplate.Height = 24;
            this.dgvPhieuNhap.Size = new System.Drawing.Size(568, 283);
            this.dgvPhieuNhap.TabIndex = 21;
            this.dgvPhieuNhap.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuNhap_CellClick);
            // 
            // mapn
            // 
            this.mapn.DataPropertyName = "mapn";
            this.mapn.HeaderText = "Mã phiếu";
            this.mapn.MinimumWidth = 6;
            this.mapn.Name = "mapn";
            this.mapn.Width = 125;
            // 
            // tennv
            // 
            this.tennv.DataPropertyName = "tennv";
            this.tennv.HeaderText = "Nhân viên nhập";
            this.tennv.MinimumWidth = 6;
            this.tennv.Name = "tennv";
            this.tennv.Width = 125;
            // 
            // ngaynhap
            // 
            this.ngaynhap.DataPropertyName = "ngaynhap";
            this.ngaynhap.HeaderText = "Ngày nhập";
            this.ngaynhap.MinimumWidth = 6;
            this.ngaynhap.Name = "ngaynhap";
            this.ngaynhap.Width = 125;
            // 
            // tongtien
            // 
            this.tongtien.DataPropertyName = "tongtien";
            this.tongtien.HeaderText = "Tổng tiền";
            this.tongtien.MinimumWidth = 6;
            this.tongtien.Name = "tongtien";
            this.tongtien.Width = 125;
            // 
            // gbThongtinPhieu
            // 
            this.gbThongtinPhieu.Controls.Add(this.btnThemPhieu);
            this.gbThongtinPhieu.Controls.Add(this.btnLamMoi);
            this.gbThongtinPhieu.Controls.Add(this.label10);
            this.gbThongtinPhieu.Controls.Add(this.label1);
            this.gbThongtinPhieu.Controls.Add(this.dtpNgayNhap);
            this.gbThongtinPhieu.Controls.Add(this.cboNhanVien);
            this.gbThongtinPhieu.Controls.Add(this.btnHuy);
            this.gbThongtinPhieu.Controls.Add(this.txtMaphieu);
            this.gbThongtinPhieu.Controls.Add(this.btnLuu);
            this.gbThongtinPhieu.Controls.Add(this.label2);
            this.gbThongtinPhieu.Controls.Add(this.label3);
            this.gbThongtinPhieu.Controls.Add(this.lblTongTien);
            this.gbThongtinPhieu.Location = new System.Drawing.Point(3, 3);
            this.gbThongtinPhieu.Name = "gbThongtinPhieu";
            this.gbThongtinPhieu.Size = new System.Drawing.Size(547, 187);
            this.gbThongtinPhieu.TabIndex = 24;
            this.gbThongtinPhieu.TabStop = false;
            this.gbThongtinPhieu.Text = "Thông tin phiếu nhập";
            // 
            // btnThemPhieu
            // 
            this.btnThemPhieu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnThemPhieu.BackgroundImage")));
            this.btnThemPhieu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnThemPhieu.FlatAppearance.BorderSize = 0;
            this.btnThemPhieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemPhieu.Location = new System.Drawing.Point(415, 0);
            this.btnThemPhieu.Name = "btnThemPhieu";
            this.btnThemPhieu.Size = new System.Drawing.Size(49, 34);
            this.btnThemPhieu.TabIndex = 22;
            this.btnThemPhieu.UseVisualStyleBackColor = true;
            this.btnThemPhieu.Click += new System.EventHandler(this.btnThemPhieu_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLamMoi.BackgroundImage")));
            this.btnLamMoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(415, 137);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(49, 40);
            this.btnLamMoi.TabIndex = 21;
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // gbCTPN
            // 
            this.gbCTPN.Controls.Add(this.cboTenNL);
            this.gbCTPN.Controls.Add(this.btnXoaMH);
            this.gbCTPN.Controls.Add(this.dgvCTPN);
            this.gbCTPN.Controls.Add(this.btnThemMH);
            this.gbCTPN.Controls.Add(this.txtDongia);
            this.gbCTPN.Controls.Add(this.label5);
            this.gbCTPN.Controls.Add(this.label6);
            this.gbCTPN.Controls.Add(this.lblThanhTien);
            this.gbCTPN.Controls.Add(this.nUDsoLuong);
            this.gbCTPN.Controls.Add(this.label7);
            this.gbCTPN.Controls.Add(this.label4);
            this.gbCTPN.Location = new System.Drawing.Point(583, 3);
            this.gbCTPN.Name = "gbCTPN";
            this.gbCTPN.Size = new System.Drawing.Size(639, 575);
            this.gbCTPN.TabIndex = 25;
            this.gbCTPN.TabStop = false;
            this.gbCTPN.Text = "Chi tiết phiếu nhập";
            this.gbCTPN.Enter += new System.EventHandler(this.gbCTPN_Enter);
            // 
            // cboTenNL
            // 
            this.cboTenNL.FormattingEnabled = true;
            this.cboTenNL.Location = new System.Drawing.Point(101, 27);
            this.cboTenNL.Name = "cboTenNL";
            this.cboTenNL.Size = new System.Drawing.Size(121, 24);
            this.cboTenNL.TabIndex = 23;
            // 
            // btnXoaMH
            // 
            this.btnXoaMH.BackColor = System.Drawing.Color.Navy;
            this.btnXoaMH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnXoaMH.ForeColor = System.Drawing.Color.White;
            this.btnXoaMH.Location = new System.Drawing.Point(493, 70);
            this.btnXoaMH.Name = "btnXoaMH";
            this.btnXoaMH.Size = new System.Drawing.Size(143, 36);
            this.btnXoaMH.TabIndex = 24;
            this.btnXoaMH.Text = "Xóa mặt hàng";
            this.btnXoaMH.UseVisualStyleBackColor = false;
            this.btnXoaMH.Click += new System.EventHandler(this.btnXoaMH_Click);
            // 
            // gbDSPN
            // 
            this.gbDSPN.Controls.Add(this.btnXemAll);
            this.gbDSPN.Controls.Add(this.btnTimPN);
            this.gbDSPN.Controls.Add(this.label8);
            this.gbDSPN.Controls.Add(this.txtMaPTim);
            this.gbDSPN.Controls.Add(this.dgvPhieuNhap);
            this.gbDSPN.Location = new System.Drawing.Point(3, 197);
            this.gbDSPN.Name = "gbDSPN";
            this.gbDSPN.Size = new System.Drawing.Size(588, 375);
            this.gbDSPN.TabIndex = 26;
            this.gbDSPN.TabStop = false;
            this.gbDSPN.Text = "Danh sách phiếu nhập";
            // 
            // btnXemAll
            // 
            this.btnXemAll.Location = new System.Drawing.Point(469, 35);
            this.btnXemAll.Name = "btnXemAll";
            this.btnXemAll.Size = new System.Drawing.Size(96, 28);
            this.btnXemAll.TabIndex = 24;
            this.btnXemAll.Text = "Xem tất cả";
            this.btnXemAll.UseVisualStyleBackColor = true;
            this.btnXemAll.Click += new System.EventHandler(this.btnXemAll_Click);
            // 
            // btnTimPN
            // 
            this.btnTimPN.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnTimPN.BackgroundImage")));
            this.btnTimPN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTimPN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimPN.Location = new System.Drawing.Point(415, 35);
            this.btnTimPN.Name = "btnTimPN";
            this.btnTimPN.Size = new System.Drawing.Size(36, 32);
            this.btnTimPN.TabIndex = 23;
            this.btnTimPN.UseVisualStyleBackColor = true;
            this.btnTimPN.Click += new System.EventHandler(this.btnTimPN_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label8.Location = new System.Drawing.Point(40, 37);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 17);
            this.label8.TabIndex = 23;
            this.label8.Text = "Mã phiếu";
            // 
            // txtMaPTim
            // 
            this.txtMaPTim.Location = new System.Drawing.Point(149, 35);
            this.txtMaPTim.Multiline = true;
            this.txtMaPTim.Name = "txtMaPTim";
            this.txtMaPTim.Size = new System.Drawing.Size(236, 33);
            this.txtMaPTim.TabIndex = 23;
            // 
            // tenhang
            // 
            this.tenhang.DataPropertyName = "tennl";
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.tenhang.DefaultCellStyle = dataGridViewCellStyle1;
            this.tenhang.HeaderText = "Tên hàng";
            this.tenhang.MinimumWidth = 6;
            this.tenhang.Name = "tenhang";
            this.tenhang.Width = 125;
            // 
            // slnhap
            // 
            this.slnhap.DataPropertyName = "slnhap";
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.slnhap.DefaultCellStyle = dataGridViewCellStyle2;
            this.slnhap.HeaderText = "Số lượng";
            this.slnhap.MinimumWidth = 6;
            this.slnhap.Name = "slnhap";
            this.slnhap.Width = 125;
            // 
            // giadonvi
            // 
            this.giadonvi.DataPropertyName = "giadonvi";
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            this.giadonvi.DefaultCellStyle = dataGridViewCellStyle3;
            this.giadonvi.HeaderText = "Đơn giá";
            this.giadonvi.MinimumWidth = 6;
            this.giadonvi.Name = "giadonvi";
            this.giadonvi.Width = 125;
            // 
            // thanhtien
            // 
            this.thanhtien.DataPropertyName = "thanhtien";
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.thanhtien.DefaultCellStyle = dataGridViewCellStyle4;
            this.thanhtien.HeaderText = "Thành tiền";
            this.thanhtien.MinimumWidth = 6;
            this.thanhtien.Name = "thanhtien";
            this.thanhtien.Width = 125;
            // 
            // QLPhieuNhapHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.gbDSPN);
            this.Controls.Add(this.gbCTPN);
            this.Controls.Add(this.gbThongtinPhieu);
            this.Name = "QLPhieuNhapHang";
            this.Size = new System.Drawing.Size(1225, 702);
            this.Load += new System.EventHandler(this.QLPhieuNhapHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nUDsoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCTPN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuNhap)).EndInit();
            this.gbThongtinPhieu.ResumeLayout(false);
            this.gbThongtinPhieu.PerformLayout();
            this.gbCTPN.ResumeLayout(false);
            this.gbCTPN.PerformLayout();
            this.gbDSPN.ResumeLayout(false);
            this.gbDSPN.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpNgayNhap;
        private System.Windows.Forms.Button btnThemMH;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.NumericUpDown nUDsoLuong;
        private System.Windows.Forms.DataGridView dgvCTPN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDongia;
        private System.Windows.Forms.Label lblThanhTien;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtMaphieu;
        private System.Windows.Forms.DataGridView dgvPhieuNhap;
        private System.Windows.Forms.GroupBox gbThongtinPhieu;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox gbCTPN;
        private System.Windows.Forms.GroupBox gbDSPN;
        private System.Windows.Forms.Button btnThemPhieu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoaMH;
        private System.Windows.Forms.Button btnTimPN;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMaPTim;
        private System.Windows.Forms.DataGridViewTextBoxColumn mapn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tennv;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaynhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn tongtien;
        private System.Windows.Forms.ComboBox cboTenNL;
        private System.Windows.Forms.Button btnXemAll;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenhang;
        private System.Windows.Forms.DataGridViewTextBoxColumn slnhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn giadonvi;
        private System.Windows.Forms.DataGridViewTextBoxColumn thanhtien;
    }
}
