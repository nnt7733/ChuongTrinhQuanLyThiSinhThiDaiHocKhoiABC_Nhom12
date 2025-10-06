namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    partial class FormCapNhatThiSinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private void FormCapNhatThiSinh_Load(object sender, EventArgs e)
        {

        }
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnHuy = new Button();
            btnLuu = new Button();
            grpDiem = new GroupBox();
            txtMon3 = new TextBox();
            txtMon2 = new TextBox();
            txtMon1 = new TextBox();
            lblMon3 = new Label();
            lblMon1 = new Label();
            lblMon2 = new Label();
            btnTim = new Button();
            txtSoBD = new TextBox();
            label2 = new Label();
            grpThongTin = new GroupBox();
            numUuTien = new NumericUpDown();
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
            textBox1 = new TextBox();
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
            label3 = new Label();
            lb1 = new Label();
            grpDiem.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUuTien).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(562, 37);
            label1.Name = "label1";
            label1.Size = new Size(533, 54);
            label1.TabIndex = 0;
            label1.Text = "Cập Nhật Thông Tin Thí Sinh";
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuy.Location = new Point(1505, 805);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(112, 45);
            btnHuy.TabIndex = 140;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(1505, 739);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 43);
            btnLuu.TabIndex = 139;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // grpDiem
            // 
            grpDiem.Controls.Add(txtMon3);
            grpDiem.Controls.Add(txtMon2);
            grpDiem.Controls.Add(txtMon1);
            grpDiem.Controls.Add(lblMon3);
            grpDiem.Controls.Add(lblMon1);
            grpDiem.Controls.Add(lblMon2);
            grpDiem.Location = new Point(181, 723);
            grpDiem.Name = "grpDiem";
            grpDiem.Size = new Size(1250, 147);
            grpDiem.TabIndex = 138;
            grpDiem.TabStop = false;
            grpDiem.Text = "Điểm thi";
            // 
            // txtMon3
            // 
            txtMon3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMon3.Location = new Point(985, 64);
            txtMon3.Name = "txtMon3";
            txtMon3.Size = new Size(202, 39);
            txtMon3.PlaceholderText = "Nhập điểm môn 3";
            txtMon3.TabIndex = 5;
            // 
            // txtMon2
            // 
            txtMon2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMon2.Location = new Point(561, 64);
            txtMon2.Name = "txtMon2";
            txtMon2.Size = new Size(202, 39);
            txtMon2.PlaceholderText = "Nhập điểm môn 2";
            txtMon2.TabIndex = 4;
            // 
            // txtMon1
            // 
            txtMon1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMon1.Location = new Point(118, 64);
            txtMon1.Name = "txtMon1";
            txtMon1.Size = new Size(202, 39);
            txtMon1.PlaceholderText = "Nhập điểm môn 1";
            txtMon1.TabIndex = 3;
            // 
            // lblMon3
            // 
            lblMon3.AutoSize = true;
            lblMon3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMon3.Location = new Point(895, 67);
            lblMon3.Name = "lblMon3";
            lblMon3.Size = new Size(84, 32);
            lblMon3.TabIndex = 2;
            lblMon3.Text = "Môn 3";
            // 
            // lblMon1
            // 
            lblMon1.AutoSize = true;
            lblMon1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMon1.Location = new Point(21, 67);
            lblMon1.Name = "lblMon1";
            lblMon1.Size = new Size(91, 32);
            lblMon1.TabIndex = 1;
            lblMon1.Text = "Môn 1 ";
            // 
            // lblMon2
            // 
            lblMon2.AutoSize = true;
            lblMon2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMon2.Location = new Point(471, 67);
            lblMon2.Name = "lblMon2";
            lblMon2.Size = new Size(84, 32);
            lblMon2.TabIndex = 0;
            lblMon2.Text = "Môn 2";
            // 
            // btnTim
            // 
            btnTim.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTim.Location = new Point(990, 104);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(112, 49);
            btnTim.TabIndex = 143;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // txtSoBD
            // 
            txtSoBD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoBD.Location = new Point(562, 109);
            txtSoBD.Name = "txtSoBD";
            txtSoBD.Size = new Size(150, 39);
            txtSoBD.PlaceholderText = "Nhập số báo danh cần tìm";
            txtSoBD.TabIndex = 142;
            txtSoBD.Click += txtSoBD_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(316, 112);
            label2.Name = "label2";
            label2.Size = new Size(216, 32);
            label2.TabIndex = 141;
            label2.Text = "Nhập số báo danh:";
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(numUuTien);
            grpThongTin.Controls.Add(cboKhuVuc);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(txtHoiDong);
            grpThongTin.Controls.Add(txtEmail);
            grpThongTin.Controls.Add(txtSDT);
            grpThongTin.Controls.Add(txtCCCD);
            grpThongTin.Controls.Add(txtDiaChi);
            grpThongTin.Controls.Add(txtNoiSinh);
            grpThongTin.Controls.Add(txtTonGiao);
            grpThongTin.Controls.Add(txtDanToc);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(textBox1);
            grpThongTin.Controls.Add(lb8);
            grpThongTin.Controls.Add(label13);
            grpThongTin.Controls.Add(lb7);
            grpThongTin.Controls.Add(label11);
            grpThongTin.Controls.Add(label10);
            grpThongTin.Controls.Add(lb6);
            grpThongTin.Controls.Add(lb5);
            grpThongTin.Controls.Add(lb4);
            grpThongTin.Controls.Add(label6);
            grpThongTin.Controls.Add(lb3);
            grpThongTin.Controls.Add(label4);
            grpThongTin.Controls.Add(lb2);
            grpThongTin.Controls.Add(label3);
            grpThongTin.Controls.Add(lb1);
            grpThongTin.Location = new Point(156, 161);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1587, 556);
            grpThongTin.TabIndex = 144;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông Tin Cá Nhân";
            // 
            // numUuTien
            // 
            numUuTien.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numUuTien.Location = new Point(836, 430);
            numUuTien.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numUuTien.Name = "numUuTien";
            numUuTien.RightToLeft = RightToLeft.No;
            numUuTien.Size = new Size(112, 39);
            numUuTien.TabIndex = 201;
            numUuTien.TextAlign = HorizontalAlignment.Center;
            // 
            // cboKhuVuc
            // 
            cboKhuVuc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboKhuVuc.FormattingEnabled = true;
            cboKhuVuc.Items.AddRange(new object[] { "KV1", "KV2", "KV2-NT", "KV3" });
            cboKhuVuc.Location = new Point(230, 429);
            cboKhuVuc.Name = "cboKhuVuc";
            cboKhuVuc.Size = new Size(261, 40);
            cboKhuVuc.TabIndex = 200;
            cboKhuVuc.Text = "chọn khu vực ưu tiên";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoNu.Location = new Point(877, 166);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(71, 36);
            rdoNu.TabIndex = 199;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoNam.Location = new Point(749, 166);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(90, 36);
            rdoNam.TabIndex = 198;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // txtHoiDong
            // 
            txtHoiDong.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoiDong.Location = new Point(230, 498);
            txtHoiDong.Name = "txtHoiDong";
            txtHoiDong.Size = new Size(513, 39);
            txtHoiDong.PlaceholderText = "Nhập hội đồng thi";
            txtHoiDong.TabIndex = 197;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(1183, 364);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(327, 39);
            txtEmail.PlaceholderText = "Nhập email";
            txtEmail.TabIndex = 196;
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSDT.Location = new Point(749, 364);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(303, 39);
            txtSDT.PlaceholderText = "Nhập số điện thoại";
            txtSDT.TabIndex = 195;
            // 
            // txtCCCD
            // 
            txtCCCD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCCCD.Location = new Point(230, 360);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(320, 39);
            txtCCCD.PlaceholderText = "Nhập số căn cước";
            txtCCCD.TabIndex = 194;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(230, 293);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(489, 39);
            txtDiaChi.PlaceholderText = "Nhập địa chỉ";
            txtDiaChi.TabIndex = 193;
            // 
            // txtNoiSinh
            // 
            txtNoiSinh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNoiSinh.Location = new Point(230, 229);
            txtNoiSinh.Name = "txtNoiSinh";
            txtNoiSinh.Size = new Size(261, 39);
            txtNoiSinh.PlaceholderText = "Nhập nơi sinh";
            txtNoiSinh.TabIndex = 192;
            // 
            // txtTonGiao
            // 
            txtTonGiao.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTonGiao.Location = new Point(230, 161);
            txtTonGiao.Name = "txtTonGiao";
            txtTonGiao.Size = new Size(202, 39);
            txtTonGiao.PlaceholderText = "Nhập tôn giáo";
            txtTonGiao.TabIndex = 191;
            // 
            // txtDanToc
            // 
            txtDanToc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDanToc.Location = new Point(737, 93);
            txtDanToc.Name = "txtDanToc";
            txtDanToc.Size = new Size(170, 39);
            txtDanToc.PlaceholderText = "Nhập dân tộc";
            txtDanToc.TabIndex = 190;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(230, 88);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(188, 39);
            dtpNgaySinh.TabIndex = 189;
            dtpNgaySinh.Value = new DateTime(2025, 9, 16, 0, 0, 0, 0);
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoTen.Location = new Point(737, 23);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(338, 39);
            txtHoTen.PlaceholderText = "Nhập họ và tên";
            txtHoTen.TabIndex = 188;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(230, 23);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(261, 39);
            textBox1.PlaceholderText = "Số báo danh";
            textBox1.Enabled = false;
            textBox1.TabIndex = 187;
            // 
            // lb8
            // 
            lb8.AutoSize = true;
            lb8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb8.Location = new Point(66, 501);
            lb8.Name = "lb8";
            lb8.Size = new Size(154, 32);
            lb8.TabIndex = 186;
            lb8.Text = "Hội đồng thi:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(582, 432);
            label13.Name = "label13";
            label13.Size = new Size(210, 32);
            label13.TabIndex = 185;
            label13.Text = "Đối tượng ưu tiên:";
            // 
            // lb7
            // 
            lb7.AutoSize = true;
            lb7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb7.Location = new Point(115, 432);
            lb7.Name = "lb7";
            lb7.Size = new Size(105, 32);
            lb7.TabIndex = 184;
            lb7.Text = "Khu vực:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(1111, 371);
            label11.Name = "label11";
            label11.Size = new Size(76, 32);
            label11.TabIndex = 183;
            label11.Text = "Email:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(582, 367);
            label10.Name = "label10";
            label10.Size = new Size(161, 32);
            label10.TabIndex = 182;
            label10.Text = "Số điện thoại:";
            // 
            // lb6
            // 
            lb6.AutoSize = true;
            lb6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb6.Location = new Point(73, 363);
            lb6.Name = "lb6";
            lb6.Size = new Size(147, 32);
            lb6.TabIndex = 181;
            lb6.Text = "Số căn cước:";
            // 
            // lb5
            // 
            lb5.AutoSize = true;
            lb5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb5.Location = new Point(128, 296);
            lb5.Name = "lb5";
            lb5.Size = new Size(92, 32);
            lb5.TabIndex = 180;
            lb5.Text = "Địa chỉ:";
            // 
            // lb4
            // 
            lb4.AutoSize = true;
            lb4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb4.Location = new Point(112, 232);
            lb4.Name = "lb4";
            lb4.Size = new Size(108, 32);
            lb4.TabIndex = 179;
            lb4.Text = "Nơi sinh:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(609, 168);
            label6.Name = "label6";
            label6.Size = new Size(110, 32);
            label6.TabIndex = 178;
            label6.Text = "Giới tính:";
            // 
            // lb3
            // 
            lb3.AutoSize = true;
            lb3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb3.Location = new Point(109, 164);
            lb3.Name = "lb3";
            lb3.Size = new Size(111, 32);
            lb3.TabIndex = 177;
            lb3.Text = "Tôn giáo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(617, 95);
            label4.Name = "label4";
            label4.Size = new Size(102, 32);
            label4.TabIndex = 176;
            label4.Text = "Dân tộc:";
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb2.Location = new Point(94, 93);
            lb2.Name = "lb2";
            lb2.Size = new Size(126, 32);
            lb2.TabIndex = 175;
            lb2.Text = "Ngày sinh:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(596, 26);
            label3.Name = "label3";
            label3.Size = new Size(123, 32);
            label3.TabIndex = 174;
            label3.Text = "Họ và tên:";
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb1.Location = new Point(66, 26);
            lb1.Name = "lb1";
            lb1.Size = new Size(154, 32);
            lb1.TabIndex = 173;
            lb1.Text = "Số báo danh:";
            // 
            // FormCapNhatThiSinh
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1894, 882);
            Controls.Add(grpThongTin);
            Controls.Add(btnTim);
            Controls.Add(txtSoBD);
            Controls.Add(label2);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(grpDiem);
            Controls.Add(label1);
            Name = "FormCapNhatThiSinh";
            Text = "FormCapNhatThiSinh";
            Load += FormCapNhatThiSinh_Load;
            grpDiem.ResumeLayout(false);
            grpDiem.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUuTien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnHuy;
        private Button btnLuu;
        private GroupBox grpDiem;
        private TextBox txtMon3;
        private TextBox txtMon2;
        private TextBox txtMon1;
        private Label lblMon3;
        private Label lblMon1;
        private Label lblMon2;
        private Button btnTim;
        private TextBox txtSoBD;
        private Label label2;
        private GroupBox grpThongTin;
        private NumericUpDown numUuTien;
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
        private TextBox textBox1;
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
        private Label label3;
        private Label lb1;
    }
}