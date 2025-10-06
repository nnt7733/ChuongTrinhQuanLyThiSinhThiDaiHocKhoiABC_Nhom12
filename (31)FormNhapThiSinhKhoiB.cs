using System;
using System.Windows.Forms;

namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    public partial class FormNhapThiSinhKhoiB : Form
    {
        private QuanLyThiSinh ql;
        public FormNhapThiSinhKhoiB(QuanLyThiSinh ql)
        {
            InitializeComponent();
            this.ql = ql;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // --- Kiểm tra dữ liệu cơ bản ---
            if (string.IsNullOrWhiteSpace(txtSoBD.Text))
            {
                MessageBox.Show("Số báo danh không được để trống!", "Lỗi nhập liệu");
                txtSoBD.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Họ tên không được để trống!", "Lỗi nhập liệu");
                txtHoTen.Focus();
                return;
            }

            // --- Kiểm tra điểm ---
            if (!double.TryParse(txtToan.Text, out double toan) || toan < 0 || toan > 10)
            {
                MessageBox.Show("Điểm Toán phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtToan.Focus();
                return;
            }
            if (!double.TryParse(txtSinh.Text, out double sinh) || sinh < 0 || sinh > 10)
            {
                MessageBox.Show("Điểm Sinh phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtSinh.Focus();
                return;
            }
            if (!double.TryParse(txtSinh.Text, out double hoa) || hoa < 0 || hoa > 10)
            {
                MessageBox.Show("Điểm Hóa phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtSinh.Focus();
                return;
            }
            var ts = new ThiSinhKhoiB
            {
                SoBD = txtSoBD.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = new NgayThangNam(
                    dtpNgaySinh.Value.Day,
                    dtpNgaySinh.Value.Month,
                    dtpNgaySinh.Value.Year),
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                DanToc = txtDanToc.Text.Trim(),
                TonGiao = txtTonGiao.Text.Trim(),
                NoiSinh = txtNoiSinh.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                SoCanCuoc = txtCCCD.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                KhuVuc = cboKhuVuc.Text,
                DoiTuongUuTien = (int)numUuTien.Value,
                HoiDongThi = txtHoiDong.Text.Trim()
            };
            ts.Diem.Toan = toan;
            ts.Diem.Hoa = hoa;
            ts.Diem.Sinh = sinh;
            ql.ThemThiSinh(ts);
            var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataDir);
            var path = Path.Combine(dataDir, "ThiSinh.txt");

            ql.LuuVaoTxt(path);
            MessageBox.Show("Đã thêm thí sinh khối B thành công!", "Thông báo");

            this.Close();
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}