namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    partial class FormNhapThiSinhKhoiC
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
        private void FormNhapThiSinhKhoiC_Load(object sender, EventArgs e)
        {

        }
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupDiemThi = new GroupBox();
            txtDia = new TextBox();
            txtSu = new TextBox();
            txtVan = new TextBox();
            label5 = new Label();
            label3 = new Label();
            Toán = new Label();
            numUuTien = new NumericUpDown();
            label1 = new Label();
            cboKhuVuc = new ComboBox();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            txtHoiDong = new TextBox();
            txtEmail = new TextBox();
            txtSDT = new TextBox();
            txtCCCD = new TextBox();
            txtDiaChi = new TextBox();
            txtNoiSinh = new TextBox();
            txtTonGiao = new TextBox();
            txtDanToc = new TextBox();
            dtpNgaySinh = new DateTimePicker();
            txtHoTen = new TextBox();
            txtSoBD = new TextBox();
            lb8 = new Label();
            label13 = new Label();
            lb7 = new Label();
            label11 = new Label();
            label10 = new Label();
            lb6 = new Label();
            lb5 = new Label();
            lb4 = new Label();
            label6 = new Label();
            lb3 = new Label();
            label4 = new Label();
            lb2 = new Label();
            label2 = new Label();
            lb1 = new Label();
            btnHuy = new Button();
            btnLuu = new Button();
            groupDiemThi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUuTien).BeginInit();
            SuspendLayout();
            // 
            // groupDiemThi
            // 
            groupDiemThi.Controls.Add(txtDia);
            groupDiemThi.Controls.Add(txtSu);
            groupDiemThi.Controls.Add(txtVan);
            groupDiemThi.Controls.Add(label5);
            groupDiemThi.Controls.Add(label3);
            groupDiemThi.Controls.Add(Toán);
            groupDiemThi.Location = new Point(231, 691);
            groupDiemThi.Name = "groupDiemThi";
            groupDiemThi.Size = new Size(1250, 147);
            groupDiemThi.TabIndex = 142;
            groupDiemThi.TabStop = false;
            groupDiemThi.Text = "Điểm thi khối A";
            // 
            // txtDia
            // 
            txtDia.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDia.Location = new Point(985, 64);
            txtDia.Name = "txtDia";
            txtDia.Size = new Size(202, 39);
            txtDia.PlaceholderText = "Nhập điểm địa";
            txtDia.TabIndex = 5;
            // 
            // txtSu
            // 
            txtSu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSu.Location = new Point(544, 64);
            txtSu.Name = "txtSu";
            txtSu.Size = new Size(202, 39);
            txtSu.PlaceholderText = "Nhập điểm sử";
            txtSu.TabIndex = 4;
            // 
            // txtVan
            // 
            txtVan.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVan.Location = new Point(107, 64);
            txtVan.Name = "txtVan";
            txtVan.Size = new Size(202, 39);
            txtVan.PlaceholderText = "Nhập điểm văn";
            txtVan.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(922, 67);
            label5.Name = "label5";
            label5.Size = new Size(49, 32);
            label5.TabIndex = 2;
            label5.Text = "Địa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(36, 67);
            label3.Name = "label3";
            label3.Size = new Size(53, 32);
            label3.TabIndex = 1;
            label3.Text = "Văn";
            // 
            // Toán
            // 
            Toán.AutoSize = true;
            Toán.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Toán.Location = new Point(498, 67);
            Toán.Name = "Toán";
            Toán.Size = new Size(41, 32);
            Toán.TabIndex = 0;
            Toán.Text = "Sử";
            // 
            // numUuTien
            // 
            numUuTien.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numUuTien.Location = new Point(994, 533);
            numUuTien.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numUuTien.Name = "numUuTien";
            numUuTien.RightToLeft = RightToLeft.No;
            numUuTien.Size = new Size(112, 39);
            numUuTien.TabIndex = 141;
            numUuTien.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(643, 43);
            label1.Name = "label1";
            label1.Size = new Size(401, 54);
            label1.TabIndex = 140;
            label1.Text = "Thêm Thí Sinh Khối C";
            // 
            // cboKhuVuc
            // 
            cboKhuVuc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboKhuVuc.FormattingEnabled = true;
            cboKhuVuc.Items.AddRange(new object[] { "KV1", "KV2", "KV2-NT", "KV3" });
            cboKhuVuc.Location = new Point(388, 532);
            cboKhuVuc.Name = "cboKhuVuc";
            cboKhuVuc.Size = new Size(261, 40);
            cboKhuVuc.TabIndex = 139;
            cboKhuVuc.Text = "chọn khu vực ưu tiên";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoNu.Location = new Point(1035, 269);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(71, 36);
            rdoNu.TabIndex = 138;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoNam.Location = new Point(907, 269);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(90, 36);
            rdoNam.TabIndex = 137;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // txtHoiDong
            // 
            txtHoiDong.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoiDong.Location = new Point(388, 613);
            txtHoiDong.Name = "txtHoiDong";
            txtHoiDong.Size = new Size(513, 39);
            txtHoiDong.PlaceholderText = "Nhập hội đồng thi";
            txtHoiDong.TabIndex = 136;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(1351, 470);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(327, 39);
            txtEmail.PlaceholderText = "Nhập email";
            txtEmail.TabIndex = 135;
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSDT.Location = new Point(907, 467);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(303, 39);
            txtSDT.PlaceholderText = "Nhập số điện thoại";
            txtSDT.TabIndex = 134;
            // 
            // txtCCCD
            // 
            txtCCCD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCCCD.Location = new Point(388, 463);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(320, 39);
            txtCCCD.PlaceholderText = "Nhập số căn cước";
            txtCCCD.TabIndex = 133;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(388, 396);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(489, 39);
            txtDiaChi.PlaceholderText = "Nhập địa chỉ";
            txtDiaChi.TabIndex = 132;
            // 
            // txtNoiSinh
            // 
            txtNoiSinh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNoiSinh.Location = new Point(388, 332);
            txtNoiSinh.Name = "txtNoiSinh";
            txtNoiSinh.Size = new Size(261, 39);
            txtNoiSinh.PlaceholderText = "Nhập nơi sinh";
            txtNoiSinh.TabIndex = 131;
            // 
            // txtTonGiao
            // 
            txtTonGiao.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTonGiao.Location = new Point(388, 264);
            txtTonGiao.Name = "txtTonGiao";
            txtTonGiao.Size = new Size(202, 39);
            txtTonGiao.PlaceholderText = "Nhập tôn giáo";
            txtTonGiao.TabIndex = 130;
            // 
            // txtDanToc
            // 
            txtDanToc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDanToc.Location = new Point(895, 196);
            txtDanToc.Name = "txtDanToc";
            txtDanToc.Size = new Size(170, 39);
            txtDanToc.PlaceholderText = "Nhập dân tộc";
            txtDanToc.TabIndex = 129;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(388, 191);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(188, 39);
            dtpNgaySinh.TabIndex = 128;
            dtpNgaySinh.Value = new DateTime(2025, 9, 16, 0, 0, 0, 0);
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoTen.Location = new Point(895, 111);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(338, 39);
            txtHoTen.PlaceholderText = "Nhập họ và tên";
            txtHoTen.TabIndex = 127;
            // 
            // txtSoBD
            // 
            txtSoBD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoBD.Location = new Point(388, 111);
            txtSoBD.Name = "txtSoBD";
            txtSoBD.Size = new Size(261, 39);
            txtSoBD.PlaceholderText = "Nhập số báo danh";
            txtSoBD.TabIndex = 126;
            // 
            // lb8
            // 
            lb8.AutoSize = true;
            lb8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb8.Location = new Point(224, 616);
            lb8.Name = "lb8";
            lb8.Size = new Size(154, 32);
            lb8.TabIndex = 125;
            lb8.Text = "Hội đồng thi:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(740, 535);
            label13.Name = "label13";
            label13.Size = new Size(210, 32);
            label13.TabIndex = 124;
            label13.Text = "Đối tượng ưu tiên:";
            // 
            // lb7
            // 
            lb7.AutoSize = true;
            lb7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb7.Location = new Point(273, 535);
            lb7.Name = "lb7";
            lb7.Size = new Size(105, 32);
            lb7.TabIndex = 123;
            lb7.Text = "Khu vực:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(1269, 477);
            label11.Name = "label11";
            label11.Size = new Size(76, 32);
            label11.TabIndex = 122;
            label11.Text = "Email:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(740, 470);
            label10.Name = "label10";
            label10.Size = new Size(161, 32);
            label10.TabIndex = 121;
            label10.Text = "Số điện thoại:";
            // 
            // lb6
            // 
            lb6.AutoSize = true;
            lb6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb6.Location = new Point(231, 466);
            lb6.Name = "lb6";
            lb6.Size = new Size(147, 32);
            lb6.TabIndex = 120;
            lb6.Text = "Số căn cước:";
            // 
            // lb5
            // 
            lb5.AutoSize = true;
            lb5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb5.Location = new Point(286, 399);
            lb5.Name = "lb5";
            lb5.Size = new Size(92, 32);
            lb5.TabIndex = 119;
            lb5.Text = "Địa chỉ:";
            // 
            // lb4
            // 
            lb4.AutoSize = true;
            lb4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb4.Location = new Point(270, 335);
            lb4.Name = "lb4";
            lb4.Size = new Size(108, 32);
            lb4.TabIndex = 118;
            lb4.Text = "Nơi sinh:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(767, 271);
            label6.Name = "label6";
            label6.Size = new Size(110, 32);
            label6.TabIndex = 117;
            label6.Text = "Giới tính:";
            // 
            // lb3
            // 
            lb3.AutoSize = true;
            lb3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb3.Location = new Point(267, 267);
            lb3.Name = "lb3";
            lb3.Size = new Size(111, 32);
            lb3.TabIndex = 116;
            lb3.Text = "Tôn giáo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(775, 198);
            label4.Name = "label4";
            label4.Size = new Size(102, 32);
            label4.TabIndex = 115;
            label4.Text = "Dân tộc:";
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb2.Location = new Point(252, 196);
            lb2.Name = "lb2";
            lb2.Size = new Size(126, 32);
            lb2.TabIndex = 114;
            lb2.Text = "Ngày sinh:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(754, 114);
            label2.Name = "label2";
            label2.Size = new Size(123, 32);
            label2.TabIndex = 113;
            label2.Text = "Họ và tên:";
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb1.Location = new Point(224, 114);
            lb1.Name = "lb1";
            lb1.Size = new Size(154, 32);
            lb1.TabIndex = 112;
            lb1.Text = "Số báo danh:";
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuy.Location = new Point(1550, 776);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(112, 45);
            btnHuy.TabIndex = 144;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(1550, 708);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 43);
            btnLuu.TabIndex = 143;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // FormNhapThiSinhKhoiC
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1903, 880);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(groupDiemThi);
            Controls.Add(numUuTien);
            Controls.Add(label1);
            Controls.Add(cboKhuVuc);
            Controls.Add(rdoNu);
            Controls.Add(rdoNam);
            Controls.Add(txtHoiDong);
            Controls.Add(txtEmail);
            Controls.Add(txtSDT);
            Controls.Add(txtCCCD);
            Controls.Add(txtDiaChi);
            Controls.Add(txtNoiSinh);
            Controls.Add(txtTonGiao);
            Controls.Add(txtDanToc);
            Controls.Add(dtpNgaySinh);
            Controls.Add(txtHoTen);
            Controls.Add(txtSoBD);
            Controls.Add(lb8);
            Controls.Add(label13);
            Controls.Add(lb7);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(lb6);
            Controls.Add(lb5);
            Controls.Add(lb4);
            Controls.Add(label6);
            Controls.Add(lb3);
            Controls.Add(label4);
            Controls.Add(lb2);
            Controls.Add(label2);
            Controls.Add(lb1);
            Name = "FormNhapThiSinhKhoiC";
            Text = "FormNhapThiSinhKhoiC";
            Load += FormNhapThiSinhKhoiC_Load;
            groupDiemThi.ResumeLayout(false);
            groupDiemThi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUuTien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupDiemThi;
        private TextBox txtDia;
        private TextBox txtSu;
        private TextBox txtVan;
        private Label label5;
        private Label label3;
        private Label Toán;
        private NumericUpDown numUuTien;
        private Label label1;
        private ComboBox cboKhuVuc;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private TextBox txtHoiDong;
        private TextBox txtEmail;
        private TextBox txtSDT;
        private TextBox txtCCCD;
        private TextBox txtDiaChi;
        private TextBox txtNoiSinh;
        private TextBox txtTonGiao;
        private TextBox txtDanToc;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtHoTen;
        private TextBox txtSoBD;
        private Label lb8;
        private Label label13;
        private Label lb7;
        private Label label11;
        private Label label10;
        private Label lb6;
        private Label lb5;
        private Label lb4;
        private Label label6;
        private Label lb3;
        private Label label4;
        private Label lb2;
        private Label label2;
        private Label lb1;
        private Button btnHuy;
        private Button btnLuu;
    }
}