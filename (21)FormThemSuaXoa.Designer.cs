namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    partial class FormThemSuaXoa
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private void FormThemSuaXoa_Load(object sender, EventArgs e)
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
            btnThemA = new Button();
            btnThemB = new Button();
            btnThemC = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(595, 74);
            label1.Margin = new Padding(7, 0, 7, 0);
            label1.Name = "label1";
            label1.Size = new Size(483, 54);
            label1.TabIndex = 0;
            label1.Text = "Thêm / Sửa / Xóa Thí Sinh";
            // 
            // btnThemA
            // 
            btnThemA.Location = new Point(551, 185);
            btnThemA.Name = "btnThemA";
            btnThemA.Size = new Size(548, 77);
            btnThemA.TabIndex = 1;
            btnThemA.Text = "Thêm thí sinh khối A";
            btnThemA.UseVisualStyleBackColor = true;
            btnThemA.Click += btnThemA_Click;
            // 
            // btnThemB
            // 
            btnThemB.Location = new Point(551, 306);
            btnThemB.Name = "btnThemB";
            btnThemB.Size = new Size(548, 77);
            btnThemB.TabIndex = 2;
            btnThemB.Text = "Thêm thí sinh khối B";
            btnThemB.UseVisualStyleBackColor = true;
            btnThemB.Click += btnThemB_Click;
            // 
            // btnThemC
            // 
            btnThemC.Location = new Point(551, 419);
            btnThemC.Name = "btnThemC";
            btnThemC.Size = new Size(548, 77);
            btnThemC.TabIndex = 3;
            btnThemC.Text = "Thêm thí sinh khối C";
            btnThemC.UseVisualStyleBackColor = true;
            btnThemC.Click += btnThemC_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(551, 541);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(548, 77);
            btnCapNhat.TabIndex = 4;
            btnCapNhat.Text = "Cập nhật thông tin thí sinh";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(551, 655);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(548, 77);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa thí sinh";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(551, 765);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(548, 77);
            btnBack.TabIndex = 6;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // FormThemSuaXoa
            // 
            AutoScaleDimensions = new SizeF(22F, 54F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1897, 894);
            Controls.Add(btnBack);
            Controls.Add(btnXoa);
            Controls.Add(btnCapNhat);
            Controls.Add(btnThemC);
            Controls.Add(btnThemB);
            Controls.Add(btnThemA);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(7, 6, 7, 6);
            Name = "FormThemSuaXoa";
            Text = "FormThemSuaXoa";
            Load += FormThemSuaXoa_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnThemA;
        private Button btnThemB;
        private Button btnThemC;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnBack;
    }
}