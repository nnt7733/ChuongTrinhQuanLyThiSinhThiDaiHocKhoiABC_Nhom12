namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    partial class FormTimKiemThongKe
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtHoTen = new TextBox();
            btnTimHoTen = new Button();
            txtSoBD = new TextBox();
            btnTimSoBD = new Button();
            btnThongKe = new Button();
            btnThuKhoa = new Button();
            dgvKetQua = new DataGridView();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 204);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(358, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Tìm kiếm và Thống kê";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 12F);
            txtHoTen.Location = new Point(30, 85);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.PlaceholderText = "Nhập họ tên cần tìm";
            txtHoTen.Size = new Size(350, 34);
            txtHoTen.TabIndex = 1;
            // 
            // btnTimHoTen
            // 
            btnTimHoTen.BackColor = Color.FromArgb(0, 122, 204);
            btnTimHoTen.FlatStyle = FlatStyle.Flat;
            btnTimHoTen.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTimHoTen.ForeColor = Color.White;
            btnTimHoTen.Location = new Point(395, 82);
            btnTimHoTen.Name = "btnTimHoTen";
            btnTimHoTen.Size = new Size(155, 45);
            btnTimHoTen.TabIndex = 2;
            btnTimHoTen.Text = "Tìm";
            btnTimHoTen.TextAlign = ContentAlignment.MiddleCenter;
            btnTimHoTen.UseVisualStyleBackColor = false;
            btnTimHoTen.Click += btnTimHoTen_Click;
            // 
            // txtSoBD
            // 
            txtSoBD.Font = new Font("Segoe UI", 12F);
            txtSoBD.Location = new Point(565, 85);
            txtSoBD.Name = "txtSoBD";
            txtSoBD.PlaceholderText = "Nhập số báo danh cần tìm";
            txtSoBD.Size = new Size(330, 34);
            txtSoBD.TabIndex = 3;
            // 
            // btnTimSoBD
            // 
            btnTimSoBD.BackColor = Color.FromArgb(0, 122, 204);
            btnTimSoBD.FlatStyle = FlatStyle.Flat;
            btnTimSoBD.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTimSoBD.ForeColor = Color.White;
            btnTimSoBD.Location = new Point(910, 82);
            btnTimSoBD.Name = "btnTimSoBD";
            btnTimSoBD.Size = new Size(155, 45);
            btnTimSoBD.TabIndex = 4;
            btnTimSoBD.Text = "Tìm";
            btnTimSoBD.TextAlign = ContentAlignment.MiddleCenter;
            btnTimSoBD.UseVisualStyleBackColor = false;
            btnTimSoBD.Click += btnTimSoBD_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThongKe.BackColor = Color.FromArgb(40, 167, 69);
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(1080, 20);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(200, 48);
            btnThongKe.TabIndex = 5;
            btnThongKe.Text = "Thống kê";
            btnThongKe.TextAlign = ContentAlignment.MiddleCenter;
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnThuKhoa
            // 
            btnThuKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThuKhoa.BackColor = Color.FromArgb(255, 193, 7);
            btnThuKhoa.FlatStyle = FlatStyle.Flat;
            btnThuKhoa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThuKhoa.ForeColor = Color.Black;
            btnThuKhoa.Location = new Point(1080, 78);
            btnThuKhoa.Name = "btnThuKhoa";
            btnThuKhoa.Size = new Size(200, 48);
            btnThuKhoa.TabIndex = 6;
            btnThuKhoa.Text = "Thủ khoa";
            btnThuKhoa.TextAlign = ContentAlignment.MiddleCenter;
            btnThuKhoa.UseVisualStyleBackColor = false;
            btnThuKhoa.Click += btnThuKhoa_Click;
            // 
            // dgvKetQua
            // 
            dgvKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKetQua.BackgroundColor = Color.White;
            dgvKetQua.BorderStyle = BorderStyle.Fixed3D;
            dgvKetQua.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            dgvKetQua.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKetQua.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvKetQua.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.ColumnHeadersHeight = 40;
            dgvKetQua.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvKetQua.DefaultCellStyle.Padding = new Padding(3);
            dgvKetQua.Location = new Point(30, 140);
            dgvKetQua.Margin = new Padding(10);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.RowHeadersWidth = 50;
            dgvKetQua.RowTemplate.Height = 35;
            dgvKetQua.Size = new Size(1030, 480);
            dgvKetQua.TabIndex = 7;
            dgvKetQua.ReadOnly = true;
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvKetQua.ScrollBars = ScrollBars.Both;
            dgvKetQua.EnableHeadersVisualStyles = false;
            // 
            // btnDong
            // 
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDong.BackColor = Color.FromArgb(220, 53, 69);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(1150, 635);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(130, 50);
            btnDong.TabIndex = 8;
            btnDong.Text = "❌ Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // FormTimKiemThongKe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(1310, 700);
            MaximizeBox = true;
            MinimumSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(btnDong);
            Controls.Add(dgvKetQua);
            Controls.Add(btnThuKhoa);
            Controls.Add(btnThongKe);
            Controls.Add(btnTimSoBD);
            Controls.Add(txtSoBD);
            Controls.Add(btnTimHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblTitle);
            Name = "FormTimKiemThongKe";
            Text = "Tìm Kiếm Và Thống Kê";
            Load += FormTimKiemThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitle;
        private TextBox txtHoTen;
        private Button btnTimHoTen;
        private TextBox txtSoBD;
        private Button btnTimSoBD;
        private Button btnThongKe;
        private Button btnThuKhoa;
        private DataGridView dgvKetQua;
        private Button btnDong;
    }
}