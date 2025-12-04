namespace QuanLyQuanNuoc
{
    partial class QuanLyNV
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
            this.btnChonanh = new System.Windows.Forms.Button();
            this.dgvDSNhanVIen = new System.Windows.Forms.DataGridView();
            this.hinhanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.manv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tennv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngaysinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioitinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sdt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diachi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ngayvaolam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tinhtrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label8 = new System.Windows.Forms.Label();
            this.dTP_NgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_SoDienThoai = new System.Windows.Forms.TextBox();
            this.txt_DiaChi = new System.Windows.Forms.TextBox();
            this.rdB_Nu = new System.Windows.Forms.RadioButton();
            this.rdB_Nam = new System.Windows.Forms.RadioButton();
            this.dTP_NgaySinh = new System.Windows.Forms.DateTimePicker();
            this.txt_HoTen = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cbxTinhtrangNV = new System.Windows.Forms.CheckBox();
            this.picNV = new System.Windows.Forms.PictureBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSNhanVIen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNV)).BeginInit();
            this.SuspendLayout();
            // 
            // btnChonanh
            // 
            this.btnChonanh.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnChonanh.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnChonanh.ForeColor = System.Drawing.Color.White;
            this.btnChonanh.Location = new System.Drawing.Point(86, 260);
            this.btnChonanh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnChonanh.Name = "btnChonanh";
            this.btnChonanh.Size = new System.Drawing.Size(140, 49);
            this.btnChonanh.TabIndex = 80;
            this.btnChonanh.Text = "Chọn ảnh";
            this.btnChonanh.UseVisualStyleBackColor = false;
            this.btnChonanh.Click += new System.EventHandler(this.btnChonanh_Click);
            // 
            // dgvDSNhanVIen
            // 
            this.dgvDSNhanVIen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDSNhanVIen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.hinhanh,
            this.manv,
            this.tennv,
            this.ngaysinh,
            this.gioitinh,
            this.sdt,
            this.diachi,
            this.ngayvaolam,
            this.tinhtrang});
            this.dgvDSNhanVIen.Location = new System.Drawing.Point(72, 328);
            this.dgvDSNhanVIen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvDSNhanVIen.Name = "dgvDSNhanVIen";
            this.dgvDSNhanVIen.ReadOnly = true;
            this.dgvDSNhanVIen.RowHeadersWidth = 51;
            this.dgvDSNhanVIen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDSNhanVIen.Size = new System.Drawing.Size(1367, 444);
            this.dgvDSNhanVIen.TabIndex = 78;
            this.dgvDSNhanVIen.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSNhanVIen_CellClick);
            // 
            // hinhanh
            // 
            this.hinhanh.DataPropertyName = "hinhanh";
            this.hinhanh.HeaderText = "Ảnh";
            this.hinhanh.MinimumWidth = 6;
            this.hinhanh.Name = "hinhanh";
            this.hinhanh.ReadOnly = true;
            this.hinhanh.Width = 125;
            // 
            // manv
            // 
            this.manv.DataPropertyName = "manv";
            this.manv.HeaderText = "Mã NV";
            this.manv.MinimumWidth = 6;
            this.manv.Name = "manv";
            this.manv.ReadOnly = true;
            this.manv.Width = 125;
            // 
            // tennv
            // 
            this.tennv.DataPropertyName = "tennv";
            this.tennv.HeaderText = "Tên NV";
            this.tennv.MinimumWidth = 6;
            this.tennv.Name = "tennv";
            this.tennv.ReadOnly = true;
            this.tennv.Width = 125;
            // 
            // ngaysinh
            // 
            this.ngaysinh.DataPropertyName = "ngaysinh";
            this.ngaysinh.HeaderText = "Ngày sinh";
            this.ngaysinh.MinimumWidth = 6;
            this.ngaysinh.Name = "ngaysinh";
            this.ngaysinh.ReadOnly = true;
            this.ngaysinh.Width = 125;
            // 
            // gioitinh
            // 
            this.gioitinh.DataPropertyName = "gioitinh";
            this.gioitinh.HeaderText = "Giới tính";
            this.gioitinh.MinimumWidth = 6;
            this.gioitinh.Name = "gioitinh";
            this.gioitinh.ReadOnly = true;
            this.gioitinh.Width = 125;
            // 
            // sdt
            // 
            this.sdt.DataPropertyName = "sdt";
            this.sdt.HeaderText = "Số đt";
            this.sdt.MinimumWidth = 6;
            this.sdt.Name = "sdt";
            this.sdt.ReadOnly = true;
            this.sdt.Width = 125;
            // 
            // diachi
            // 
            this.diachi.DataPropertyName = "diachi";
            this.diachi.HeaderText = "Địa chỉ";
            this.diachi.MinimumWidth = 6;
            this.diachi.Name = "diachi";
            this.diachi.ReadOnly = true;
            this.diachi.Width = 125;
            // 
            // ngayvaolam
            // 
            this.ngayvaolam.DataPropertyName = "ngayvaolam";
            this.ngayvaolam.HeaderText = "Ngày vào làm";
            this.ngayvaolam.MinimumWidth = 6;
            this.ngayvaolam.Name = "ngayvaolam";
            this.ngayvaolam.ReadOnly = true;
            this.ngayvaolam.Width = 125;
            // 
            // tinhtrang
            // 
            this.tinhtrang.DataPropertyName = "tinhtrang";
            this.tinhtrang.HeaderText = "Tình trạng";
            this.tinhtrang.MinimumWidth = 6;
            this.tinhtrang.Name = "tinhtrang";
            this.tinhtrang.ReadOnly = true;
            this.tinhtrang.Width = 125;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label8.Location = new System.Drawing.Point(277, 242);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 20);
            this.label8.TabIndex = 77;
            this.label8.Text = "Ngày vào làm:";
            // 
            // dTP_NgayVaoLam
            // 
            this.dTP_NgayVaoLam.Location = new System.Drawing.Point(411, 242);
            this.dTP_NgayVaoLam.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dTP_NgayVaoLam.Name = "dTP_NgayVaoLam";
            this.dTP_NgayVaoLam.Size = new System.Drawing.Size(298, 26);
            this.dTP_NgayVaoLam.TabIndex = 76;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(393, -80);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(605, 64);
            this.label7.TabIndex = 75;
            this.label7.Text = "QUẢN LÝ NHÂN VIÊN";
            // 
            // txt_SoDienThoai
            // 
            this.txt_SoDienThoai.Location = new System.Drawing.Point(880, 160);
            this.txt_SoDienThoai.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_SoDienThoai.Name = "txt_SoDienThoai";
            this.txt_SoDienThoai.Size = new System.Drawing.Size(298, 26);
            this.txt_SoDienThoai.TabIndex = 69;
            // 
            // txt_DiaChi
            // 
            this.txt_DiaChi.Location = new System.Drawing.Point(880, 232);
            this.txt_DiaChi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_DiaChi.Name = "txt_DiaChi";
            this.txt_DiaChi.Size = new System.Drawing.Size(298, 26);
            this.txt_DiaChi.TabIndex = 70;
            // 
            // rdB_Nu
            // 
            this.rdB_Nu.AutoSize = true;
            this.rdB_Nu.Location = new System.Drawing.Point(498, 200);
            this.rdB_Nu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rdB_Nu.Name = "rdB_Nu";
            this.rdB_Nu.Size = new System.Drawing.Size(54, 24);
            this.rdB_Nu.TabIndex = 1;
            this.rdB_Nu.Text = "Nữ";
            this.rdB_Nu.UseVisualStyleBackColor = true;
            // 
            // rdB_Nam
            // 
            this.rdB_Nam.AutoSize = true;
            this.rdB_Nam.Location = new System.Drawing.Point(411, 200);
            this.rdB_Nam.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rdB_Nam.Name = "rdB_Nam";
            this.rdB_Nam.Size = new System.Drawing.Size(67, 24);
            this.rdB_Nam.TabIndex = 0;
            this.rdB_Nam.Text = "Nam";
            this.rdB_Nam.UseVisualStyleBackColor = true;
            // 
            // dTP_NgaySinh
            // 
            this.dTP_NgaySinh.Location = new System.Drawing.Point(411, 158);
            this.dTP_NgaySinh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dTP_NgaySinh.Name = "dTP_NgaySinh";
            this.dTP_NgaySinh.Size = new System.Drawing.Size(298, 26);
            this.dTP_NgaySinh.TabIndex = 66;
            // 
            // txt_HoTen
            // 
            this.txt_HoTen.Location = new System.Drawing.Point(880, 102);
            this.txt_HoTen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_HoTen.Name = "txt_HoTen";
            this.txt_HoTen.Size = new System.Drawing.Size(298, 26);
            this.txt_HoTen.TabIndex = 65;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(789, 240);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 20);
            this.label6.TabIndex = 64;
            this.label6.Text = "Địa Chỉ:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label5.Location = new System.Drawing.Point(740, 166);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 20);
            this.label5.TabIndex = 63;
            this.label5.Text = "Số Điện Thoại:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(327, 106);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 20);
            this.label4.TabIndex = 62;
            this.label4.Text = "Mã NV:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(317, 200);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 20);
            this.label3.TabIndex = 61;
            this.label3.Text = "Giới Tính:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(310, 158);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 20);
            this.label2.TabIndex = 60;
            this.label2.Text = "Ngày sinh:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(785, 106);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 20);
            this.label1.TabIndex = 59;
            this.label1.Text = "Họ Tên:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(489, 32);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(373, 46);
            this.label9.TabIndex = 85;
            this.label9.Text = "Quản Lí Nhân Viên";
            // 
            // txtMaNV
            // 
            this.txtMaNV.Location = new System.Drawing.Point(411, 106);
            this.txtMaNV.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.Size = new System.Drawing.Size(298, 26);
            this.txtMaNV.TabIndex = 86;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label10.Location = new System.Drawing.Point(310, 289);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(99, 20);
            this.label10.TabIndex = 88;
            this.label10.Text = "Tình Trạng:";
            // 
            // cbxTinhtrangNV
            // 
            this.cbxTinhtrangNV.AutoSize = true;
            this.cbxTinhtrangNV.Location = new System.Drawing.Point(411, 288);
            this.cbxTinhtrangNV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbxTinhtrangNV.Name = "cbxTinhtrangNV";
            this.cbxTinhtrangNV.Size = new System.Drawing.Size(93, 24);
            this.cbxTinhtrangNV.TabIndex = 89;
            this.cbxTinhtrangNV.Text = "Còn làm";
            this.cbxTinhtrangNV.UseVisualStyleBackColor = true;
            // 
            // picNV
            // 
            this.picNV.BackColor = System.Drawing.Color.White;
            this.picNV.Location = new System.Drawing.Point(68, 38);
            this.picNV.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picNV.Name = "picNV";
            this.picNV.Size = new System.Drawing.Size(186, 214);
            this.picNV.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picNV.TabIndex = 79;
            this.picNV.TabStop = false;
            // 
            // btnXoa
            // 
            this.btnXoa.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.xoa;
            this.btnXoa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnXoa.Location = new System.Drawing.Point(1246, 181);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(57, 62);
            this.btnXoa.TabIndex = 73;
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.sua;
            this.btnSua.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSua.Location = new System.Drawing.Point(1246, 102);
            this.btnSua.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(57, 62);
            this.btnSua.TabIndex = 72;
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.them;
            this.btnThem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnThem.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnThem.Location = new System.Drawing.Point(1246, 19);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(57, 62);
            this.btnThem.TabIndex = 71;
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.reset;
            this.btnReset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnReset.Location = new System.Drawing.Point(1246, 258);
            this.btnReset.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(57, 54);
            this.btnReset.TabIndex = 90;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // QuanLyNV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.cbxTinhtrangNV);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtMaNV);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.rdB_Nu);
            this.Controls.Add(this.rdB_Nam);
            this.Controls.Add(this.btnChonanh);
            this.Controls.Add(this.picNV);
            this.Controls.Add(this.dgvDSNhanVIen);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dTP_NgayVaoLam);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.txt_SoDienThoai);
            this.Controls.Add(this.txt_DiaChi);
            this.Controls.Add(this.dTP_NgaySinh);
            this.Controls.Add(this.txt_HoTen);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "QuanLyNV";
            this.Size = new System.Drawing.Size(1443, 777);
            this.Load += new System.EventHandler(this.QuanLyNV_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSNhanVIen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnChonanh;
        private System.Windows.Forms.PictureBox picNV;
        private System.Windows.Forms.DataGridView dgvDSNhanVIen;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dTP_NgayVaoLam;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox txt_SoDienThoai;
        private System.Windows.Forms.TextBox txt_DiaChi;
        private System.Windows.Forms.RadioButton rdB_Nu;
        private System.Windows.Forms.RadioButton rdB_Nam;
        private System.Windows.Forms.DateTimePicker dTP_NgaySinh;
        private System.Windows.Forms.TextBox txt_HoTen;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox cbxTinhtrangNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn hinhanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn manv;
        private System.Windows.Forms.DataGridViewTextBoxColumn tennv;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngaysinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioitinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn sdt;
        private System.Windows.Forms.DataGridViewTextBoxColumn diachi;
        private System.Windows.Forms.DataGridViewTextBoxColumn ngayvaolam;
        private System.Windows.Forms.DataGridViewTextBoxColumn tinhtrang;
        private System.Windows.Forms.Button btnReset;
    }
}
