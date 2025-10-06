using System;
using System.Windows.Forms;

namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    public partial class FormThemSuaXoa : Form
    {
        private QuanLyThiSinh ql;
        public FormThemSuaXoa(QuanLyThiSinh ql)
        {
            InitializeComponent();
            this.ql = ql;
        }
        private void btnThemA_Click(object sender, EventArgs e)
        {
            using (var f = new FormNhapThiSinhKhoiA(ql))
                f.ShowDialog();
        }
        private void btnThemB_Click(object sender, EventArgs e)
        {
            using (var f = new FormNhapThiSinhKhoiB(ql))
                f.ShowDialog();
        }
        private void btnThemC_Click(object sender, EventArgs e)
        {
            using (var f = new FormNhapThiSinhKhoiC(ql))
                f.ShowDialog();
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            using (var f = new FormCapNhatThiSinh(ql))
                f.ShowDialog();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            using (var f = new FormXoaThiSinh(ql))
                f.ShowDialog();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
