namespace QuanLyQuanNuoc
{
    partial class QLSanPham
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
            this.txt_masp = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.masp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tensp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loaisp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hinhanh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mota = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tinhtrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_tensanpham = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxTinhTrang = new System.Windows.Forms.CheckBox();
            this.gbQLSP = new System.Windows.Forms.GroupBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.rtbMota = new System.Windows.Forms.RichTextBox();
            this.cboLoaisp = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.nudGia = new System.Windows.Forms.NumericUpDown();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.picAnhSP = new System.Windows.Forms.PictureBox();
            this.btnCHonANh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.gbQLSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhSP)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_masp
            // 
            this.txt_masp.Location = new System.Drawing.Point(175, 20);
            this.txt_masp.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_masp.Multiline = true;
            this.txt_masp.Name = "txt_masp";
            this.txt_masp.Size = new System.Drawing.Size(203, 31);
            this.txt_masp.TabIndex = 59;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(15, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 24);
            this.label4.TabIndex = 61;
            this.label4.Text = "Mã Sản Phẩm:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(15, 165);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 24);
            this.label2.TabIndex = 57;
            this.label2.Text = "Giá Bán:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(15, 214);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 24);
            this.label3.TabIndex = 64;
            this.label3.Text = "Mô Tả:";
            // 
            // dgvSanPham
            // 
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.masp,
            this.tensp,
            this.loaisp,
            this.gia,
            this.hinhanh,
            this.mota,
            this.tinhtrang});
            this.dgvSanPham.Location = new System.Drawing.Point(521, 205);
            this.dgvSanPham.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.RowHeadersWidth = 51;
            this.dgvSanPham.RowTemplate.Height = 24;
            this.dgvSanPham.Size = new System.Drawing.Size(948, 419);
            this.dgvSanPham.TabIndex = 63;
            this.dgvSanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dgvSanPham.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanPham_CellContentClick);
            // 
            // masp
            // 
            this.masp.DataPropertyName = "masp";
            this.masp.HeaderText = "Mã sản phẩm";
            this.masp.MinimumWidth = 6;
            this.masp.Name = "masp";
            this.masp.Width = 125;
            // 
            // tensp
            // 
            this.tensp.DataPropertyName = "tensp";
            this.tensp.HeaderText = "Tên sản phẩm";
            this.tensp.MinimumWidth = 6;
            this.tensp.Name = "tensp";
            this.tensp.Width = 125;
            // 
            // loaisp
            // 
            this.loaisp.DataPropertyName = "tenloai";
            this.loaisp.HeaderText = "Loại sản phẩm";
            this.loaisp.MinimumWidth = 6;
            this.loaisp.Name = "loaisp";
            this.loaisp.Width = 125;
            // 
            // gia
            // 
            this.gia.DataPropertyName = "gia";
            this.gia.HeaderText = "Giá bán";
            this.gia.MinimumWidth = 6;
            this.gia.Name = "gia";
            this.gia.Width = 125;
            // 
            // hinhanh
            // 
            this.hinhanh.DataPropertyName = "hinhanh";
            this.hinhanh.HeaderText = "Hinh Anh";
            this.hinhanh.MinimumWidth = 6;
            this.hinhanh.Name = "hinhanh";
            this.hinhanh.Width = 125;
            // 
            // mota
            // 
            this.mota.DataPropertyName = "mota";
            this.mota.HeaderText = "Mô tả";
            this.mota.MinimumWidth = 6;
            this.mota.Name = "mota";
            this.mota.Width = 125;
            // 
            // tinhtrang
            // 
            this.tinhtrang.DataPropertyName = "tinhtrang";
            this.tinhtrang.HeaderText = "Tình trạng";
            this.tinhtrang.MinimumWidth = 6;
            this.tinhtrang.Name = "tinhtrang";
            this.tinhtrang.Width = 125;
            // 
            // txt_tensanpham
            // 
            this.txt_tensanpham.Location = new System.Drawing.Point(175, 72);
            this.txt_tensanpham.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_tensanpham.Multiline = true;
            this.txt_tensanpham.Name = "txt_tensanpham";
            this.txt_tensanpham.Size = new System.Drawing.Size(203, 26);
            this.txt_tensanpham.TabIndex = 60;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(15, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 24);
            this.label1.TabIndex = 56;
            this.label1.Text = "Tên Sản Phẩm:";
            // 
            // cbxTinhTrang
            // 
            this.cbxTinhTrang.AutoSize = true;
            this.cbxTinhTrang.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxTinhTrang.Location = new System.Drawing.Point(175, 331);
            this.cbxTinhTrang.Name = "cbxTinhTrang";
            this.cbxTinhTrang.Size = new System.Drawing.Size(203, 33);
            this.cbxTinhTrang.TabIndex = 74;
            this.cbxTinhTrang.Text = "Tạm ngưng bán";
            this.cbxTinhTrang.UseVisualStyleBackColor = true;
            // 
            // gbQLSP
            // 
            this.gbQLSP.BackColor = System.Drawing.Color.White;
            this.gbQLSP.Controls.Add(this.btnReset);
            this.gbQLSP.Controls.Add(this.label7);
            this.gbQLSP.Controls.Add(this.rtbMota);
            this.gbQLSP.Controls.Add(this.cboLoaisp);
            this.gbQLSP.Controls.Add(this.label6);
            this.gbQLSP.Controls.Add(this.nudGia);
            this.gbQLSP.Controls.Add(this.txt_masp);
            this.gbQLSP.Controls.Add(this.btnXoa);
            this.gbQLSP.Controls.Add(this.cbxTinhTrang);
            this.gbQLSP.Controls.Add(this.btnSua);
            this.gbQLSP.Controls.Add(this.label1);
            this.gbQLSP.Controls.Add(this.btnThem);
            this.gbQLSP.Controls.Add(this.txt_tensanpham);
            this.gbQLSP.Controls.Add(this.label3);
            this.gbQLSP.Controls.Add(this.label2);
            this.gbQLSP.Controls.Add(this.label4);
            this.gbQLSP.Location = new System.Drawing.Point(3, 205);
            this.gbQLSP.Name = "gbQLSP";
            this.gbQLSP.Size = new System.Drawing.Size(515, 429);
            this.gbQLSP.TabIndex = 75;
            this.gbQLSP.TabStop = false;
            // 
            // btnReset
            // 
            this.btnReset.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.reset;
            this.btnReset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnReset.Location = new System.Drawing.Point(417, 304);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 62);
            this.btnReset.TabIndex = 80;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label7.Location = new System.Drawing.Point(15, 331);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 24);
            this.label7.TabIndex = 79;
            this.label7.Text = "Tình Trạng:";
            // 
            // rtbMota
            // 
            this.rtbMota.Location = new System.Drawing.Point(178, 214);
            this.rtbMota.Name = "rtbMota";
            this.rtbMota.Size = new System.Drawing.Size(200, 111);
            this.rtbMota.TabIndex = 78;
            this.rtbMota.Text = "";
            // 
            // cboLoaisp
            // 
            this.cboLoaisp.FormattingEnabled = true;
            this.cboLoaisp.Location = new System.Drawing.Point(175, 114);
            this.cboLoaisp.Name = "cboLoaisp";
            this.cboLoaisp.Size = new System.Drawing.Size(203, 24);
            this.cboLoaisp.TabIndex = 77;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(15, 114);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 24);
            this.label6.TabIndex = 76;
            this.label6.Text = "Loại SP:";
            // 
            // nudGia
            // 
            this.nudGia.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudGia.Location = new System.Drawing.Point(175, 165);
            this.nudGia.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudGia.Name = "nudGia";
            this.nudGia.Size = new System.Drawing.Size(203, 22);
            this.nudGia.TabIndex = 75;
            // 
            // btnXoa
            // 
            this.btnXoa.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.xoa;
            this.btnXoa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnXoa.Location = new System.Drawing.Point(417, 215);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 71);
            this.btnXoa.TabIndex = 71;
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.sua;
            this.btnSua.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSua.Location = new System.Drawing.Point(417, 136);
            this.btnSua.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 63);
            this.btnSua.TabIndex = 69;
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.Transparent;
            this.btnThem.BackgroundImage = global::QuanLyQuanNuoc.Properties.Resources.them;
            this.btnThem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Location = new System.Drawing.Point(417, 48);
            this.btnThem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(77, 66);
            this.btnThem.TabIndex = 68;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // picAnhSP
            // 
            this.picAnhSP.BackColor = System.Drawing.Color.White;
            this.picAnhSP.Location = new System.Drawing.Point(52, 22);
            this.picAnhSP.Name = "picAnhSP";
            this.picAnhSP.Size = new System.Drawing.Size(200, 162);
            this.picAnhSP.TabIndex = 76;
            this.picAnhSP.TabStop = false;
            // 
            // btnCHonANh
            // 
            this.btnCHonANh.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCHonANh.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnCHonANh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnCHonANh.ForeColor = System.Drawing.Color.White;
            this.btnCHonANh.Location = new System.Drawing.Point(296, 145);
            this.btnCHonANh.Name = "btnCHonANh";
            this.btnCHonANh.Size = new System.Drawing.Size(133, 39);
            this.btnCHonANh.TabIndex = 77;
            this.btnCHonANh.Text = "Chọn ảnh";
            this.btnCHonANh.UseVisualStyleBackColor = false;
            this.btnCHonANh.Click += new System.EventHandler(this.btnCHonANh_Click);
            // 
            // QLSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Controls.Add(this.btnCHonANh);
            this.Controls.Add(this.picAnhSP);
            this.Controls.Add(this.gbQLSP);
            this.Controls.Add(this.dgvSanPham);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "QLSanPham";
            this.Size = new System.Drawing.Size(1472, 637);
            this.Load += new System.EventHandler(this.QLSanPham_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.gbQLSP.ResumeLayout(false);
            this.gbQLSP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhSP)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox txt_masp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.TextBox txt_tensanpham;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox cbxTinhTrang;
        private System.Windows.Forms.GroupBox gbQLSP;
        private System.Windows.Forms.NumericUpDown nudGia;
        private System.Windows.Forms.ComboBox cboLoaisp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RichTextBox rtbMota;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.PictureBox picAnhSP;
        private System.Windows.Forms.Button btnCHonANh;
        private System.Windows.Forms.DataGridViewTextBoxColumn masp;
        private System.Windows.Forms.DataGridViewTextBoxColumn tensp;
        private System.Windows.Forms.DataGridViewTextBoxColumn loaisp;
        private System.Windows.Forms.DataGridViewTextBoxColumn gia;
        private System.Windows.Forms.DataGridViewTextBoxColumn hinhanh;
        private System.Windows.Forms.DataGridViewTextBoxColumn mota;
        private System.Windows.Forms.DataGridViewTextBoxColumn tinhtrang;
    }
}
