namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    partial class FormXoaThiSinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private void FormXoaThiSinh_Load(object sender, EventArgs e)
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
            labelSoBD = new Label();
            txtSoBD = new TextBox();
            btnXoa = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(771, 109);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(243, 54);
            label1.TabIndex = 0;
            label1.Text = "Xóa Thí Sinh";
            // 
            // labelSoBD
            // 
            labelSoBD.AutoSize = true;
            labelSoBD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSoBD.Location = new Point(541, 260);
            labelSoBD.Margin = new Padding(4, 0, 4, 0);
            labelSoBD.Name = "labelSoBD";
            labelSoBD.Size = new Size(217, 32);
            labelSoBD.TabIndex = 1;
            labelSoBD.Text = "Nhập Số Báo Danh";
            // 
            // txtSoBD
            // 
            txtSoBD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoBD.Location = new Point(945, 257);
            txtSoBD.Margin = new Padding(4, 4, 4, 4);
            txtSoBD.Name = "txtSoBD";
            txtSoBD.PlaceholderText = "Nhập số báo danh cần xóa";
            txtSoBD.Size = new Size(285, 39);
            txtSoBD.TabIndex = 2;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = SystemColors.ControlText;
            btnXoa.Location = new Point(621, 419);
            btnXoa.Margin = new Padding(4, 4, 4, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(146, 51);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(868, 419);
            btnHuy.Margin = new Padding(4, 4, 4, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(146, 51);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // FormXoaThiSinh
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1844, 879);
            Controls.Add(btnHuy);
            Controls.Add(btnXoa);
            Controls.Add(txtSoBD);
            Controls.Add(labelSoBD);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FormXoaThiSinh";
            Text = "FormXoaThiSinh";
            Load += FormXoaThiSinh_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label labelSoBD;
        private TextBox txtSoBD;
        private Button btnXoa;
        private Button btnHuy;
    }
}