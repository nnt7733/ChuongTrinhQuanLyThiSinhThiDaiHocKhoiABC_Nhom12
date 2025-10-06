using System;
using System.Windows.Forms;

namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    public partial class FormMain : Form
    {
        private QuanLyThiSinh ql; // dữ liệu chung
        private Form? currentChildForm = null;

        public FormMain()
        {
            InitializeComponent();
            ql = new QuanLyThiSinh();
            // nạp file nếu cần
            ql.TaiTuTxt("Data/ThiSinh.txt");
            
            // Không cần thiết lập MDI nữa vì sử dụng panel
            this.WindowState = FormWindowState.Maximized;
        }
        
        private void OpenChildForm(Form childForm)
        {
            // Đóng form con hiện tại nếu có
            if (currentChildForm != null)
            {
                currentChildForm.Close();
                currentChildForm = null;
            }
            
            // Xóa label welcome
            labelWelcome.Visible = false;
            
            // Thiết lập form con
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            
            // Thêm vào panel content
            panelContent.Controls.Add(childForm);
            panelContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        
        private void btnThemSuaXoa_Click(object sender, EventArgs e)
        {
            // Toggle submenu
            panelSubMenuThemSuaXoa.Visible = !panelSubMenuThemSuaXoa.Visible;
            
            // Thay đổi biểu tượng mũi tên
            if (panelSubMenuThemSuaXoa.Visible)
            {
                btnThemSuaXoa.Text = "📝  Thêm / Sửa / Xóa        ▲";
            }
            else
            {
                btnThemSuaXoa.Text = "📝  Thêm / Sửa / Xóa        ▼";
            }
        }
        
        private void btnThemKhoiA_Click(object sender, EventArgs e)
        {
            var f = new FormNhapThiSinhKhoiA(ql);
            OpenChildForm(f);
        }
        
        private void btnThemKhoiB_Click(object sender, EventArgs e)
        {
            var f = new FormNhapThiSinhKhoiB(ql);
            OpenChildForm(f);
        }
        
        private void btnThemKhoiC_Click(object sender, EventArgs e)
        {
            var f = new FormNhapThiSinhKhoiC(ql);
            OpenChildForm(f);
        }
        
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var f = new FormCapNhatThiSinh(ql);
            OpenChildForm(f);
        }
        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            var f = new FormXoaThiSinh(ql);
            OpenChildForm(f);
        }
        
        private void btnQuanLyThongTin_Click(object sender, EventArgs e)
        {
            var f = new FormQuanLyThongTin(ql);
            OpenChildForm(f);
        }
        
        private void btnTimKiemThongKe_Click(object sender, EventArgs e)
        {
            var f = new FormTimKiemThongKe(ql);
            OpenChildForm(f);
        }
        
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
