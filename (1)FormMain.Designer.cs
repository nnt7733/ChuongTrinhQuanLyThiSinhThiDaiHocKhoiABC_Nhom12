namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    partial class FormMain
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
        private void FormMain_Load(object sender, EventArgs e)
        {

        }
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelLeft = new Panel();
            labelTitle = new Label();
            btnThemSuaXoa = new Button();
            panelSubMenuThemSuaXoa = new Panel();
            btnThemKhoiA = new Button();
            btnThemKhoiB = new Button();
            btnThemKhoiC = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnQuanLyThongTin = new Button();
            btnTimKiemThongKe = new Button();
            btnThoat = new Button();
            panelContent = new Panel();
            labelWelcome = new Label();
            panelLeft.SuspendLayout();
            panelSubMenuThemSuaXoa.SuspendLayout();
            panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.AutoScroll = true;
            panelLeft.BackColor = Color.FromArgb(0, 68, 139);
            panelLeft.Controls.Add(btnThoat);
            panelLeft.Controls.Add(btnTimKiemThongKe);
            panelLeft.Controls.Add(btnQuanLyThongTin);
            panelLeft.Controls.Add(panelSubMenuThemSuaXoa);
            panelLeft.Controls.Add(btnThemSuaXoa);
            panelLeft.Controls.Add(labelTitle);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(320, 900);
            panelLeft.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = false;
            labelTitle.Dock = DockStyle.Top;
            labelTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Padding = new Padding(20, 30, 20, 0);
            labelTitle.Size = new Size(320, 110);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "QUẢN LÝ THÍ SINH DỰ THI ĐẠI HỌC";
            // 
            // btnThemSuaXoa
            // 
            btnThemSuaXoa.BackColor = Color.FromArgb(0, 68, 139);
            btnThemSuaXoa.Dock = DockStyle.Top;
            btnThemSuaXoa.FlatAppearance.BorderSize = 0;
            btnThemSuaXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 93, 164);
            btnThemSuaXoa.FlatStyle = FlatStyle.Flat;
            btnThemSuaXoa.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThemSuaXoa.ForeColor = Color.White;
            btnThemSuaXoa.Location = new Point(0, 110);
            btnThemSuaXoa.Name = "btnThemSuaXoa";
            btnThemSuaXoa.Padding = new Padding(20, 0, 20, 0);
            btnThemSuaXoa.Size = new Size(320, 60);
            btnThemSuaXoa.TabIndex = 1;
            btnThemSuaXoa.Text = "📝  Thêm / Sửa / Xóa        ▼";
            btnThemSuaXoa.TextAlign = ContentAlignment.MiddleLeft;
            btnThemSuaXoa.UseVisualStyleBackColor = false;
            btnThemSuaXoa.Click += btnThemSuaXoa_Click;
            // 
            // panelSubMenuThemSuaXoa
            // 
            panelSubMenuThemSuaXoa.BackColor = Color.FromArgb(15, 80, 150);
            panelSubMenuThemSuaXoa.Controls.Add(btnXoa);
            panelSubMenuThemSuaXoa.Controls.Add(btnCapNhat);
            panelSubMenuThemSuaXoa.Controls.Add(btnThemKhoiC);
            panelSubMenuThemSuaXoa.Controls.Add(btnThemKhoiB);
            panelSubMenuThemSuaXoa.Controls.Add(btnThemKhoiA);
            panelSubMenuThemSuaXoa.Dock = DockStyle.Top;
            panelSubMenuThemSuaXoa.Location = new Point(0, 170);
            panelSubMenuThemSuaXoa.Name = "panelSubMenuThemSuaXoa";
            panelSubMenuThemSuaXoa.Size = new Size(320, 250);
            panelSubMenuThemSuaXoa.TabIndex = 2;
            panelSubMenuThemSuaXoa.Visible = false;
            // 
            // btnThemKhoiA
            // 
            btnThemKhoiA.BackColor = Color.FromArgb(15, 80, 150);
            btnThemKhoiA.Dock = DockStyle.Top;
            btnThemKhoiA.FlatAppearance.BorderSize = 0;
            btnThemKhoiA.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 105, 175);
            btnThemKhoiA.FlatStyle = FlatStyle.Flat;
            btnThemKhoiA.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThemKhoiA.ForeColor = Color.White;
            btnThemKhoiA.Location = new Point(0, 0);
            btnThemKhoiA.Name = "btnThemKhoiA";
            btnThemKhoiA.Padding = new Padding(40, 0, 0, 0);
            btnThemKhoiA.Size = new Size(320, 50);
            btnThemKhoiA.TabIndex = 0;
            btnThemKhoiA.Text = "Thêm thí sinh khối A";
            btnThemKhoiA.TextAlign = ContentAlignment.MiddleLeft;
            btnThemKhoiA.UseVisualStyleBackColor = false;
            btnThemKhoiA.Click += btnThemKhoiA_Click;
            // 
            // btnThemKhoiB
            // 
            btnThemKhoiB.BackColor = Color.FromArgb(15, 80, 150);
            btnThemKhoiB.Dock = DockStyle.Top;
            btnThemKhoiB.FlatAppearance.BorderSize = 0;
            btnThemKhoiB.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 105, 175);
            btnThemKhoiB.FlatStyle = FlatStyle.Flat;
            btnThemKhoiB.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThemKhoiB.ForeColor = Color.White;
            btnThemKhoiB.Location = new Point(0, 50);
            btnThemKhoiB.Name = "btnThemKhoiB";
            btnThemKhoiB.Padding = new Padding(40, 0, 0, 0);
            btnThemKhoiB.Size = new Size(320, 50);
            btnThemKhoiB.TabIndex = 1;
            btnThemKhoiB.Text = "Thêm thí sinh khối B";
            btnThemKhoiB.TextAlign = ContentAlignment.MiddleLeft;
            btnThemKhoiB.UseVisualStyleBackColor = false;
            btnThemKhoiB.Click += btnThemKhoiB_Click;
            // 
            // btnThemKhoiC
            // 
            btnThemKhoiC.BackColor = Color.FromArgb(15, 80, 150);
            btnThemKhoiC.Dock = DockStyle.Top;
            btnThemKhoiC.FlatAppearance.BorderSize = 0;
            btnThemKhoiC.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 105, 175);
            btnThemKhoiC.FlatStyle = FlatStyle.Flat;
            btnThemKhoiC.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThemKhoiC.ForeColor = Color.White;
            btnThemKhoiC.Location = new Point(0, 100);
            btnThemKhoiC.Name = "btnThemKhoiC";
            btnThemKhoiC.Padding = new Padding(40, 0, 0, 0);
            btnThemKhoiC.Size = new Size(320, 50);
            btnThemKhoiC.TabIndex = 2;
            btnThemKhoiC.Text = "Thêm thí sinh khối C";
            btnThemKhoiC.TextAlign = ContentAlignment.MiddleLeft;
            btnThemKhoiC.UseVisualStyleBackColor = false;
            btnThemKhoiC.Click += btnThemKhoiC_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(15, 80, 150);
            btnCapNhat.Dock = DockStyle.Top;
            btnCapNhat.FlatAppearance.BorderSize = 0;
            btnCapNhat.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 105, 175);
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(0, 150);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Padding = new Padding(40, 0, 0, 0);
            btnCapNhat.Size = new Size(320, 50);
            btnCapNhat.TabIndex = 3;
            btnCapNhat.Text = "Cập nhật thông tin thí sinh";
            btnCapNhat.TextAlign = ContentAlignment.MiddleLeft;
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(15, 80, 150);
            btnXoa.Dock = DockStyle.Top;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 105, 175);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(0, 200);
            btnXoa.Name = "btnXoa";
            btnXoa.Padding = new Padding(40, 0, 0, 0);
            btnXoa.Size = new Size(320, 50);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa thí sinh";
            btnXoa.TextAlign = ContentAlignment.MiddleLeft;
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnQuanLyThongTin
            // 
            btnQuanLyThongTin.BackColor = Color.FromArgb(0, 68, 139);
            btnQuanLyThongTin.Dock = DockStyle.Top;
            btnQuanLyThongTin.FlatAppearance.BorderSize = 0;
            btnQuanLyThongTin.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 93, 164);
            btnQuanLyThongTin.FlatStyle = FlatStyle.Flat;
            btnQuanLyThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnQuanLyThongTin.ForeColor = Color.White;
            btnQuanLyThongTin.Location = new Point(0, 420);
            btnQuanLyThongTin.Name = "btnQuanLyThongTin";
            btnQuanLyThongTin.Padding = new Padding(20, 0, 0, 0);
            btnQuanLyThongTin.Size = new Size(320, 60);
            btnQuanLyThongTin.TabIndex = 3;
            btnQuanLyThongTin.Text = "📊  Quản lý thông tin thí sinh";
            btnQuanLyThongTin.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyThongTin.UseVisualStyleBackColor = false;
            btnQuanLyThongTin.Click += btnQuanLyThongTin_Click;
            // 
            // btnTimKiemThongKe
            // 
            btnTimKiemThongKe.BackColor = Color.FromArgb(0, 68, 139);
            btnTimKiemThongKe.Dock = DockStyle.Top;
            btnTimKiemThongKe.FlatAppearance.BorderSize = 0;
            btnTimKiemThongKe.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 93, 164);
            btnTimKiemThongKe.FlatStyle = FlatStyle.Flat;
            btnTimKiemThongKe.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTimKiemThongKe.ForeColor = Color.White;
            btnTimKiemThongKe.Location = new Point(0, 480);
            btnTimKiemThongKe.Name = "btnTimKiemThongKe";
            btnTimKiemThongKe.Padding = new Padding(20, 0, 0, 0);
            btnTimKiemThongKe.Size = new Size(320, 60);
            btnTimKiemThongKe.TabIndex = 4;
            btnTimKiemThongKe.Text = "🔍  Tìm kiếm và Thống kê";
            btnTimKiemThongKe.TextAlign = ContentAlignment.MiddleLeft;
            btnTimKiemThongKe.UseVisualStyleBackColor = false;
            btnTimKiemThongKe.Click += btnTimKiemThongKe_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(0, 68, 139);
            btnThoat.Dock = DockStyle.Top;
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 53, 69);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(0, 540);
            btnThoat.Name = "btnThoat";
            btnThoat.Padding = new Padding(20, 0, 0, 0);
            btnThoat.Size = new Size(320, 60);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "❌  Thoát";
            btnThoat.TextAlign = ContentAlignment.MiddleLeft;
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
            panelContent.Controls.Add(labelWelcome);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(320, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1080, 900);
            panelContent.TabIndex = 1;
            // 
            // labelWelcome
            // 
            labelWelcome.AutoSize = true;
            labelWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelWelcome.ForeColor = Color.FromArgb(0, 68, 139);
            labelWelcome.Location = new Point(50, 50);
            labelWelcome.Name = "labelWelcome";
            labelWelcome.Size = new Size(600, 48);
            labelWelcome.TabIndex = 0;
            labelWelcome.Text = "Chào mừng đến với Hệ thống Quản lý Thí sinh";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1400, 900);
            Controls.Add(panelContent);
            Controls.Add(panelLeft);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Thí sinh Dự thi Đại học";
            Load += FormMain_Load;
            panelLeft.ResumeLayout(false);
            panelSubMenuThemSuaXoa.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private Panel panelContent;
        private Label labelTitle;
        private Label labelWelcome;
        private Button btnThemSuaXoa;
        private Panel panelSubMenuThemSuaXoa;
        private Button btnThemKhoiA;
        private Button btnThemKhoiB;
        private Button btnThemKhoiC;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnQuanLyThongTin;
        private Button btnTimKiemThongKe;
        private Button btnThoat;
    }
}