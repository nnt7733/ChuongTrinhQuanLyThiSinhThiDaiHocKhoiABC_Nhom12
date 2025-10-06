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
    public partial class FormCapNhatThiSinh : Form
    {
        private QuanLyThiSinh ql;
        private ThongTinThiSinh thiSinhDangSua;
        private string khoiDangSua;

        public FormCapNhatThiSinh(QuanLyThiSinh ql)
        {
            InitializeComponent();
            this.ql = ql;

            grpThongTin.Enabled = false;
            grpDiem.Enabled = false;

            cboKhuVuc.Items.AddRange(new[] { "KV1", "KV2", "KV2-NT", "KV3" });
            cboKhuVuc.SelectedIndex = 0;
            numUuTien.Minimum = 0;
            numUuTien.Maximum = 2;
        }
        private void txtSoBD_Click(object sender, EventArgs e)
        {
            if (txtSoBD.Text == "số báo danh")
                txtSoBD.Clear();
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            string sbd = txtSoBD.Text.Trim();
            thiSinhDangSua = ql.TimTheoSoBD(sbd);

            if (thiSinhDangSua == null)
            {
                MessageBox.Show("Không tìm thấy thí sinh có SBD này!", "Thông báo");
                grpThongTin.Enabled = false;
                grpDiem.Enabled = false;
                return;
            }
            grpThongTin.Enabled = true;
            grpDiem.Enabled = true;
            txtHoTen.Text = thiSinhDangSua.HoTen;
            dtpNgaySinh.Value = new DateTime(
                thiSinhDangSua.NgaySinh.Nam,
                thiSinhDangSua.NgaySinh.Thang,
                thiSinhDangSua.NgaySinh.Ngay);

            if (thiSinhDangSua.GioiTinh == "Nam") rdoNam.Checked = true; else rdoNu.Checked = true;
            txtDanToc.Text = thiSinhDangSua.DanToc;
            txtTonGiao.Text = thiSinhDangSua.TonGiao;
            txtNoiSinh.Text = thiSinhDangSua.NoiSinh;
            txtDiaChi.Text = thiSinhDangSua.DiaChi;
            txtCCCD.Text = thiSinhDangSua.SoCanCuoc;
            txtSDT.Text = thiSinhDangSua.SoDienThoai;
            txtEmail.Text = thiSinhDangSua.Email;
            cboKhuVuc.Text = thiSinhDangSua.KhuVuc;
            numUuTien.Value = thiSinhDangSua.DoiTuongUuTien;
            txtHoiDong.Text = thiSinhDangSua.HoiDongThi;

            // --- Xác định khối & hiển thị 3 môn ---
            if (thiSinhDangSua is ThiSinhKhoiA a)
            {
                khoiDangSua = "A";
                lblMon1.Text = "Toán"; lblMon2.Text = "Lý"; lblMon3.Text = "Hóa";
                txtMon1.Text = a.Diem.Toan.ToString();
                txtMon2.Text = a.Diem.Ly.ToString();
                txtMon3.Text = a.Diem.Hoa.ToString();
            }
            else if (thiSinhDangSua is ThiSinhKhoiB b)
            {
                khoiDangSua = "B";
                lblMon1.Text = "Toán"; lblMon2.Text = "Hóa"; lblMon3.Text = "Sinh";
                txtMon1.Text = b.Diem.Toan.ToString();
                txtMon2.Text = b.Diem.Hoa.ToString();
                txtMon3.Text = b.Diem.Sinh.ToString();
            }
            else if (thiSinhDangSua is ThiSinhKhoiC c)
            {
                khoiDangSua = "C";
                lblMon1.Text = "Văn"; lblMon2.Text = "Sử"; lblMon3.Text = "Địa";
                txtMon1.Text = c.Diem.Van.ToString();
                txtMon2.Text = c.Diem.Su.ToString();
                txtMon3.Text = c.Diem.Dia.ToString();
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (thiSinhDangSua == null)
            {
                MessageBox.Show("Chưa có thí sinh nào để cập nhật!", "Lỗi");
                return;
            }
            thiSinhDangSua.HoTen = txtHoTen.Text.Trim();
            thiSinhDangSua.NgaySinh = new NgayThangNam(
                dtpNgaySinh.Value.Day,
                dtpNgaySinh.Value.Month,
                dtpNgaySinh.Value.Year);
            thiSinhDangSua.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            thiSinhDangSua.DanToc = txtDanToc.Text.Trim();
            thiSinhDangSua.TonGiao = txtTonGiao.Text.Trim();
            thiSinhDangSua.NoiSinh = txtNoiSinh.Text.Trim();
            thiSinhDangSua.DiaChi = txtDiaChi.Text.Trim();
            thiSinhDangSua.SoCanCuoc = txtCCCD.Text.Trim();
            thiSinhDangSua.SoDienThoai = txtSDT.Text.Trim();
            thiSinhDangSua.Email = txtEmail.Text.Trim();
            thiSinhDangSua.KhuVuc = cboKhuVuc.Text;
            thiSinhDangSua.DoiTuongUuTien = (int)numUuTien.Value;
            thiSinhDangSua.HoiDongThi = txtHoiDong.Text.Trim();
            if (double.TryParse(txtMon1.Text, out double m1) &&
                double.TryParse(txtMon2.Text, out double m2) &&
                double.TryParse(txtMon3.Text, out double m3))
            {
                switch (khoiDangSua)
                {
                    case "A":
                        var a = thiSinhDangSua as ThiSinhKhoiA;
                        a.Diem.Toan = m1; a.Diem.Ly = m2; a.Diem.Hoa = m3;
                        break;
                    case "B":
                        var b = thiSinhDangSua as ThiSinhKhoiB;
                        b.Diem.Toan = m1; b.Diem.Hoa = m2; b.Diem.Sinh = m3;
                        break;
                    case "C":
                        var c = thiSinhDangSua as ThiSinhKhoiC;
                        c.Diem.Van = m1; c.Diem.Su = m2; c.Diem.Dia = m3;
                        break;
                }
            }
            else
            {
                MessageBox.Show("Điểm nhập không hợp lệ!", "Lỗi nhập liệu");
                return;
            }

            ql.LuuVaoTxt("Data/ThiSinh.txt");
            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo");
            this.Close();
        }

        // ================== HỦY ==================
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
