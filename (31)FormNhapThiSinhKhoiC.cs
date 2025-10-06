using System;
using System.Windows.Forms;

namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    public partial class FormNhapThiSinhKhoiC : Form
    {
        private QuanLyThiSinh ql;

        public FormNhapThiSinhKhoiC(QuanLyThiSinh ql)
        {
            InitializeComponent();
            this.ql = ql;

            cboKhuVuc.Items.AddRange(new[] { "KV1", "KV2", "KV2-NT", "KV3" });
            cboKhuVuc.SelectedIndex = 0;
            numUuTien.Minimum = 0;
            numUuTien.Maximum = 2;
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
            if (!double.TryParse(txtVan.Text, out double van) || van < 0 || van > 10)
            {
                MessageBox.Show("Điểm Toán phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtVan.Focus();
                return;
            }
            if (!double.TryParse(txtSu.Text, out double su) || su < 0 || su > 10)
            {
                MessageBox.Show("Điểm Sinh phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtSu.Focus();
                return;
            }
            if (!double.TryParse(txtDia.Text, out double dia) || dia < 0 || dia > 10)
            {
                MessageBox.Show("Điểm Hóa phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtDia.Focus();
                return;
            }
            var ts = new ThiSinhKhoiC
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
            ts.Diem.Van = van;
            ts.Diem.Su = su;
            ts.Diem.Dia = dia;
            ql.ThemThiSinh(ts);
            var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataDir);
            var path = Path.Combine(dataDir, "ThiSinh.txt");

            ql.LuuVaoTxt(path);
            MessageBox.Show("Đã thêm thí sinh khối c thành công!", "Thông báo");
            this.Close();
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
