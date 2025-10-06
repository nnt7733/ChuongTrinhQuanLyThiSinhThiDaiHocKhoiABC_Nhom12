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
    public partial class FormQuanLyThongTin : Form
    {
        private QuanLyThiSinh ql;
        private string currentFile = "Data/ThiSinh.txt";

        public FormQuanLyThongTin(QuanLyThiSinh ql)
        {
            InitializeComponent();
            this.ql = ql;
        }

        private void FormQuanLyThongTin_Load(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        private void HienThiDanhSach()
        {
            var data = ql.GetAll()
                .Select(ts => new
                {
                    Khoi = ts is ThiSinhKhoiA ? "A" : ts is ThiSinhKhoiB ? "B" : ts is ThiSinhKhoiC ? "C" : "",
                    ts.SoBD,
                    ts.HoTen,
                    NgaySinh = ts.NgaySinh?.ToString(),
                    ts.GioiTinh,
                    ts.KhuVuc,
                    ts.DoiTuongUuTien,
                    TongDiem = TinhTong(ts)
                })
                .ToList();

            dgvDanhSach.DataSource = data;
        }

        private static double TinhTong(ThongTinThiSinh ts)
        {
            if (ts is ThiSinhKhoiA a) return a.TongDiem();
            if (ts is ThiSinhKhoiB b) return b.TongDiem();
            if (ts is ThiSinhKhoiC c) return c.TongDiem();
            return 0;
        }

        private void btnTai_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text|*.txt|All|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentFile = ofd.FileName;
                    ql.TaiTuTxt(currentFile);
                    HienThiDanhSach();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text|*.txt|All|*.*";
                sfd.FileName = System.IO.Path.GetFileName(currentFile);
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentFile = sfd.FileName;
                    ql.LuuVaoTxt(currentFile);
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

