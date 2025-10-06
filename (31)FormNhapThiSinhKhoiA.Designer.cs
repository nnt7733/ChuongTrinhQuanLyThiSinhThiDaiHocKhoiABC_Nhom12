namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    partial class FormNhapThiSinhKhoiA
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
        private void FormNhapThiSinhKhoiA_Load(object sender, EventArgs e)
        {

        }
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnHuy = new Button();
            btnLuu = new Button();
            groupDiemThi = new GroupBox();
            txtHoa = new TextBox();
            txtLy = new TextBox();
            txtToan = new TextBox();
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
            groupDiemThi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUuTien).BeginInit();
            SuspendLayout();
            // 
            // btnHuy
            // 
            btnHuy.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHuy.Location = new Point(1528, 785);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(112, 45);
            btnHuy.TabIndex = 111;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLuu.Location = new Point(1528, 717);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 43);
            btnLuu.TabIndex = 110;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // groupDiemThi
            // 
            groupDiemThi.Controls.Add(txtHoa);
            groupDiemThi.Controls.Add(txtLy);
            groupDiemThi.Controls.Add(txtToan);
            groupDiemThi.Controls.Add(label5);
            groupDiemThi.Controls.Add(label3);
            groupDiemThi.Controls.Add(Toán);
            groupDiemThi.Location = new Point(193, 693);
            groupDiemThi.Name = "groupDiemThi";
            groupDiemThi.Size = new Size(1250, 147);
            groupDiemThi.TabIndex = 109;
            groupDiemThi.TabStop = false;
            groupDiemThi.Text = "Điểm thi khối A";
            // 
            // txtHoa
            // 
            txtHoa.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoa.Location = new Point(985, 64);
            txtHoa.Name = "txtHoa";
            txtHoa.PlaceholderText = "Nhập điểm hóa";
            txtHoa.Size = new Size(202, 39);
            txtHoa.TabIndex = 5;
            // 
            // txtLy
            // 
            txtLy.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLy.Location = new Point(544, 64);
            txtLy.Name = "txtLy";
            txtLy.PlaceholderText = "Nhập điểm lý";
            txtLy.Size = new Size(202, 39);
            txtLy.TabIndex = 4;
            // 
            // txtToan
            // 
            txtToan.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtToan.Location = new Point(107, 64);
            txtToan.Name = "txtToan";
            txtToan.PlaceholderText = "Nhập điểm toán";
            txtToan.Size = new Size(202, 39);
            txtToan.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(922, 67);
            label5.Name = "label5";
            label5.Size = new Size(57, 32);
            label5.TabIndex = 2;
            label5.Text = "Hóa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(36, 67);
            label3.Name = "label3";
            label3.Size = new Size(65, 32);
            label3.TabIndex = 1;
            label3.Text = "Toán";
            // 
            // Toán
            // 
            Toán.AutoSize = true;
            Toán.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Toán.Location = new Point(498, 67);
            Toán.Name = "Toán";
            Toán.Size = new Size(36, 32);
            Toán.TabIndex = 0;
            Toán.Text = "Lý";
            // 
            // numUuTien
            // 
            numUuTien.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numUuTien.Location = new Point(956, 535);
            numUuTien.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numUuTien.Name = "numUuTien";
            numUuTien.RightToLeft = RightToLeft.No;
            numUuTien.Size = new Size(112, 39);
            numUuTien.TabIndex = 108;
            numUuTien.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(605, 45);
            label1.Name = "label1";
            label1.Size = new Size(402, 54);
            label1.TabIndex = 107;
            label1.Text = "Thêm Thí Sinh Khối A";
            // 
            // cboKhuVuc
            // 
            cboKhuVuc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboKhuVuc.FormattingEnabled = true;
            cboKhuVuc.Items.AddRange(new object[] { "KV1", "KV2", "KV2-NT", "KV3" });
            cboKhuVuc.Location = new Point(350, 534);
            cboKhuVuc.Name = "cboKhuVuc";
            cboKhuVuc.Size = new Size(261, 40);
            cboKhuVuc.TabIndex = 106;
            cboKhuVuc.Text = "chọn khu vực ưu tiên";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoNu.Location = new Point(997, 271);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(71, 36);
            rdoNu.TabIndex = 105;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdoNam.Location = new Point(869, 271);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(90, 36);
            rdoNam.TabIndex = 104;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // txtHoiDong
            // 
            txtHoiDong.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoiDong.Location = new Point(350, 615);
            txtHoiDong.Name = "txtHoiDong";
            txtHoiDong.PlaceholderText = "Nhập hội đồng thi";
            txtHoiDong.Size = new Size(513, 39);
            txtHoiDong.TabIndex = 103;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(1313, 472);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Nhập email";
            txtEmail.Size = new Size(327, 39);
            txtEmail.TabIndex = 102;
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSDT.Location = new Point(869, 469);
            txtSDT.Name = "txtSDT";
            txtSDT.PlaceholderText = "Nhập số điện thoại";
            txtSDT.Size = new Size(303, 39);
            txtSDT.TabIndex = 101;
            // 
            // txtCCCD
            // 
            txtCCCD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCCCD.Location = new Point(350, 465);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.PlaceholderText = "Nhập số căn cước";
            txtCCCD.Size = new Size(320, 39);
            txtCCCD.TabIndex = 100;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(350, 398);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.PlaceholderText = "Nhập địa chỉ";
            txtDiaChi.Size = new Size(489, 39);
            txtDiaChi.TabIndex = 99;
            // 
            // txtNoiSinh
            // 
            txtNoiSinh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNoiSinh.Location = new Point(350, 334);
            txtNoiSinh.Name = "txtNoiSinh";
            txtNoiSinh.PlaceholderText = "Nhập nơi sinh";
            txtNoiSinh.Size = new Size(261, 39);
            txtNoiSinh.TabIndex = 98;
            // 
            // txtTonGiao
            // 
            txtTonGiao.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTonGiao.Location = new Point(350, 266);
            txtTonGiao.Name = "txtTonGiao";
            txtTonGiao.PlaceholderText = "Nhập tôn giáo";
            txtTonGiao.Size = new Size(202, 39);
            txtTonGiao.TabIndex = 97;
            // 
            // txtDanToc
            // 
            txtDanToc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDanToc.Location = new Point(857, 198);
            txtDanToc.Name = "txtDanToc";
            txtDanToc.PlaceholderText = "Nhập dân tộc";
            txtDanToc.Size = new Size(170, 39);
            txtDanToc.TabIndex = 96;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(350, 193);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(188, 39);
            dtpNgaySinh.TabIndex = 95;
            dtpNgaySinh.Value = new DateTime(2025, 9, 16, 0, 0, 0, 0);
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoTen.Location = new Point(857, 113);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.PlaceholderText = "Nhập họ và tên";
            txtHoTen.Size = new Size(338, 39);
            txtHoTen.TabIndex = 94;
            // 
            // txtSoBD
            // 
            txtSoBD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoBD.Location = new Point(350, 113);
            txtSoBD.Name = "txtSoBD";
            txtSoBD.PlaceholderText = "Nhập số báo danh";
            txtSoBD.Size = new Size(261, 39);
            txtSoBD.TabIndex = 93;
            // 
            // lb8
            // 
            lb8.AutoSize = true;
            lb8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb8.Location = new Point(186, 618);
            lb8.Name = "lb8";
            lb8.Size = new Size(154, 32);
            lb8.TabIndex = 92;
            lb8.Text = "Hội đồng thi:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(702, 537);
            label13.Name = "label13";
            label13.Size = new Size(210, 32);
            label13.TabIndex = 91;
            label13.Text = "Đối tượng ưu tiên:";
            // 
            // lb7
            // 
            lb7.AutoSize = true;
            lb7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb7.Location = new Point(235, 537);
            lb7.Name = "lb7";
            lb7.Size = new Size(105, 32);
            lb7.TabIndex = 90;
            lb7.Text = "Khu vực:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(1231, 479);
            label11.Name = "label11";
            label11.Size = new Size(76, 32);
            label11.TabIndex = 89;
            label11.Text = "Email:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(702, 472);
            label10.Name = "label10";
            label10.Size = new Size(161, 32);
            label10.TabIndex = 88;
            label10.Text = "Số điện thoại:";
            // 
            // lb6
            // 
            lb6.AutoSize = true;
            lb6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb6.Location = new Point(193, 468);
            lb6.Name = "lb6";
            lb6.Size = new Size(147, 32);
            lb6.TabIndex = 87;
            lb6.Text = "Số căn cước:";
            // 
            // lb5
            // 
            lb5.AutoSize = true;
            lb5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb5.Location = new Point(248, 401);
            lb5.Name = "lb5";
            lb5.Size = new Size(92, 32);
            lb5.TabIndex = 86;
            lb5.Text = "Địa chỉ:";
            // 
            // lb4
            // 
            lb4.AutoSize = true;
            lb4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb4.Location = new Point(232, 337);
            lb4.Name = "lb4";
            lb4.Size = new Size(108, 32);
            lb4.TabIndex = 85;
            lb4.Text = "Nơi sinh:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(729, 273);
            label6.Name = "label6";
            label6.Size = new Size(110, 32);
            label6.TabIndex = 84;
            label6.Text = "Giới tính:";
            // 
            // lb3
            // 
            lb3.AutoSize = true;
            lb3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb3.Location = new Point(229, 269);
            lb3.Name = "lb3";
            lb3.Size = new Size(111, 32);
            lb3.TabIndex = 83;
            lb3.Text = "Tôn giáo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(737, 200);
            label4.Name = "label4";
            label4.Size = new Size(102, 32);
            label4.TabIndex = 82;
            label4.Text = "Dân tộc:";
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb2.Location = new Point(214, 198);
            lb2.Name = "lb2";
            lb2.Size = new Size(126, 32);
            lb2.TabIndex = 81;
            lb2.Text = "Ngày sinh:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(716, 116);
            label2.Name = "label2";
            label2.Size = new Size(123, 32);
            label2.TabIndex = 80;
            label2.Text = "Họ và tên:";
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb1.Location = new Point(186, 116);
            lb1.Name = "lb1";
            lb1.Size = new Size(154, 32);
            lb1.TabIndex = 79;
            lb1.Text = "Số báo danh:";
            // 
            // FormNhapThiSinhKhoiA
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1933, 884);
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
            Name = "FormNhapThiSinhKhoiA";
            Text = "FormNhapThiSinhKhoiA";
            Load += FormNhapThiSinhKhoiA_Load;
            groupDiemThi.ResumeLayout(false);
            groupDiemThi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUuTien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHuy;
        private Button btnLuu;
        private GroupBox groupDiemThi;
        private TextBox txtHoa;
        private TextBox txtLy;
        private TextBox txtToan;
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
    }
}