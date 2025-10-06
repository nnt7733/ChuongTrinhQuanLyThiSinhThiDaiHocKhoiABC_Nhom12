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
    public partial class FormTimKiemThongKe : Form
    {
        private QuanLyThiSinh ql;

        public FormTimKiemThongKe(QuanLyThiSinh ql)
        {
            InitializeComponent();
            this.ql = ql;
        }

        private void FormTimKiemThongKe_Load(object sender, EventArgs e)
        {
            dgvKetQua.DataSource = null;
            // Hiển thị thông báo hướng dẫn
            var hd = new[]
            {
                new { ThongBao = "Vui lòng nhập thông tin để tìm kiếm hoặc xem thống kê" }
            }.ToList();
            dgvKetQua.DataSource = hd;
        }

        private void btnTimHoTen_Click(object sender, EventArgs e)
        {
            var key = txtHoTen.Text?.Trim() ?? string.Empty;
            
            // Validate input
            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Vui lòng nhập họ tên cần tìm!", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            
            var ketQua = ql.TimTheoHoTen(key).ToList();
            
            if (ketQua.Count == 0)
            {
                MessageBox.Show($"Không tìm thấy thí sinh nào có tên \"{key}\"!", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var ds = ketQua.Select(ts => TaoDoiTuongHienThi(ts)).ToList();
            dgvKetQua.DataSource = ds;
            
            MessageBox.Show($"Tìm thấy {ketQua.Count} thí sinh!", 
                "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTimSoBD_Click(object sender, EventArgs e)
        {
            var sbd = txtSoBD.Text?.Trim();
            
            // Validate input
            if (string.IsNullOrWhiteSpace(sbd))
            {
                MessageBox.Show("Vui lòng nhập số báo danh cần tìm!", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoBD.Focus();
                return;
            }
            
            var ts = ql.TimTheoSoBD(sbd);
            
            if (ts == null)
            {
                MessageBox.Show($"Không tìm thấy thí sinh có số báo danh \"{sbd}\"!", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var ds = new[] { TaoDoiTuongHienThi(ts) }.ToList();
            dgvKetQua.DataSource = ds;
            
            MessageBox.Show("Đã tìm thấy thí sinh!", 
                "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        private object TaoDoiTuongHienThi(ThongTinThiSinh ts)
        {
            if (ts is ThiSinhKhoiA khoiA)
            {
                return new
                {
                    KhoiThi = "Khối A",
                    SoBaoDanh = khoiA.SoBD,
                    HoTen = khoiA.HoTen,
                    DiemToan = khoiA.Diem.Toan,
                    DiemLy = khoiA.Diem.Ly,
                    DiemHoa = khoiA.Diem.Hoa,
                    TongDiem = khoiA.TongDiem()
                };
            }
            else if (ts is ThiSinhKhoiB khoiB)
            {
                return new
                {
                    KhoiThi = "Khối B",
                    SoBaoDanh = khoiB.SoBD,
                    HoTen = khoiB.HoTen,
                    DiemToan = khoiB.Diem.Toan,
                    DiemHoa = khoiB.Diem.Hoa,
                    DiemSinh = khoiB.Diem.Sinh,
                    TongDiem = khoiB.TongDiem()
                };
            }
            else if (ts is ThiSinhKhoiC khoiC)
            {
                return new
                {
                    KhoiThi = "Khối C",
                    SoBaoDanh = khoiC.SoBD,
                    HoTen = khoiC.HoTen,
                    DiemVan = khoiC.Diem.Van,
                    DiemSu = khoiC.Diem.Su,
                    DiemDia = khoiC.Diem.Dia,
                    TongDiem = khoiC.TongDiem()
                };
            }
            
            return new { };
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            var (a, b, c) = ql.DemTheoKhoi();
            var tongSoThiSinh = a + b + c;
            
            var ds = new[]
            {
                new { KhoiThi = "Khối A", SoLuongThiSinh = a },
                new { KhoiThi = "Khối B", SoLuongThiSinh = b },
                new { KhoiThi = "Khối C", SoLuongThiSinh = c },
                new { KhoiThi = "Tổng cộng", SoLuongThiSinh = tongSoThiSinh }
            }.ToList();
            
            dgvKetQua.DataSource = ds;
            
            MessageBox.Show($"Tổng số thí sinh: {tongSoThiSinh}\n" +
                          $"- Khối A: {a} thí sinh\n" +
                          $"- Khối B: {b} thí sinh\n" +
                          $"- Khối C: {c} thí sinh",
                "Thống kê", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThuKhoa_Click(object sender, EventArgs e)
        {
            var (a, b, c) = ql.ThuKhoaTheoKhoi();
            var danhSach = new ThongTinThiSinh?[] { a, b, c }
                .Where(x => x != null)
                .ToList();
            
            if (danhSach.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu thí sinh!", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var ds = danhSach.Select(x => TaoDoiTuongHienThi(x!)).ToList();
            dgvKetQua.DataSource = ds;
            
            MessageBox.Show($"Đã tìm thấy {danhSach.Count} thủ khoa!", 
                "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static double Tong(ThongTinThiSinh ts)
        {
            if (ts is ThiSinhKhoiA a) return a.TongDiem();
            if (ts is ThiSinhKhoiB b) return b.TongDiem();
            if (ts is ThiSinhKhoiC c) return c.TongDiem();
            return 0;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
