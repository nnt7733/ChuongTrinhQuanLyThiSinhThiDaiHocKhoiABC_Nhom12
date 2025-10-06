using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System;
using System.Windows.Forms;

namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    public partial class FormXoaThiSinh : Form
    {
        private QuanLyThiSinh ql;
        public FormXoaThiSinh(QuanLyThiSinh ql)
        {
            InitializeComponent();
            this.ql = ql;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sbd = txtSoBD.Text.Trim();

            if (string.IsNullOrWhiteSpace(sbd))
            {
                MessageBox.Show("Vui lòng nhập số báo danh!", "Thông báo");
                return;
            }
            var ts = ql.TimTheoSoBD(sbd);
            if (ts == null)
            {
                MessageBox.Show("Không tìm thấy thí sinh có số báo danh này!", "Kết quả");
                return;
            }
            ql.XoaThiSinh(sbd);
            ql.LuuVaoTxt("Data/ThiSinh.txt");
            MessageBox.Show("Đã xóa thí sinh thành công!", "Kết quả");
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
