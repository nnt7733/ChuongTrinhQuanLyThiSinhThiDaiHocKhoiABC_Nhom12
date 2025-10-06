using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Chương_trình_quản_lý_thí_sinh_dự_thi_đại_học
{
    public partial class FormNhapThiSinhKhoiA : Form
    {
        private QuanLyThiSinh ql;

        public FormNhapThiSinhKhoiA(QuanLyThiSinh ql)
        {
            InitializeComponent();
            this.ql = ql;

            // Khởi tạo combobox và numeric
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
            if (!double.TryParse(txtToan.Text, out double toan) || toan < 0 || toan > 10)
            {
                MessageBox.Show("Điểm Toán phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtToan.Focus();
                return;
            }
            if (!double.TryParse(txtLy.Text, out double ly) || ly < 0 || ly > 10)
            {
                MessageBox.Show("Điểm Lý phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtLy.Focus();
                return;
            }
            if (!double.TryParse(txtHoa.Text, out double hoa) || hoa < 0 || hoa > 10)
            {
                MessageBox.Show("Điểm Hóa phải nằm trong khoảng 0–10!", "Lỗi nhập liệu");
                txtHoa.Focus();
                return;
            }
            var ts = new ThiSinhKhoiA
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
            ts.Diem.Ly = ly;
            ts.Diem.Hoa = hoa;

            ql.ThemThiSinh(ts);
            var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(dataDir);
            var path = Path.Combine(dataDir, "ThiSinh.txt");

            ql.LuuVaoTxt(path);
            MessageBox.Show("Đã thêm thí sinh khối A thành công!", "Thông báo");

            this.Close();
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

