namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    partial class FormQuanLyThongTin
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
            labelTitle = new Label();
            dgvDanhSach = new DataGridView();
            btnTai = new Button();
            btnLuu = new Button();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSach).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelTitle.Location = new Point(30, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(420, 37);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Danh sách thông tin thí sinh";
            // 
            // dgvDanhSach
            // 
            dgvDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDanhSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhSach.Location = new Point(30, 75);
            dgvDanhSach.Margin = new Padding(30);
            dgvDanhSach.Name = "dgvDanhSach";
            dgvDanhSach.RowHeadersWidth = 62;
            dgvDanhSach.RowTemplate.Height = 33;
            dgvDanhSach.Size = new Size(1140, 500);
            dgvDanhSach.TabIndex = 1;
            dgvDanhSach.ReadOnly = true;
            dgvDanhSach.AllowUserToAddRows = false;
            dgvDanhSach.AllowUserToDeleteRows = false;
            dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvDanhSach.ScrollBars = ScrollBars.Both;
            // 
            // btnTai
            // 
            btnTai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTai.Font = new Font("Segoe UI", 11F);
            btnTai.Location = new Point(30, 595);
            btnTai.Name = "btnTai";
            btnTai.Size = new Size(130, 45);
            btnTai.TabIndex = 2;
            btnTai.Text = "Tải tệp";
            btnTai.UseVisualStyleBackColor = true;
            btnTai.Click += btnTai_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLuu.Font = new Font("Segoe UI", 11F);
            btnLuu.Location = new Point(180, 595);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(130, 45);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu tệp";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnDong
            // 
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDong.Font = new Font("Segoe UI", 11F);
            btnDong.Location = new Point(1040, 595);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(130, 45);
            btnDong.TabIndex = 4;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // FormQuanLyThongTin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 650);
            Controls.Add(btnDong);
            Controls.Add(btnLuu);
            Controls.Add(btnTai);
            Controls.Add(dgvDanhSach);
            Controls.Add(labelTitle);
            MaximizeBox = true;
            MinimumSize = new Size(800, 500);
            Name = "FormQuanLyThongTin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Thông Tin Thí Sinh";
            Load += FormQuanLyThongTin_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDanhSach).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelTitle;
        private DataGridView dgvDanhSach;
        private Button btnTai;
        private Button btnLuu;
        private Button btnDong;
    }
}