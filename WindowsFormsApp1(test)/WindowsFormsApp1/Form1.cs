using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        BangLuong bl = new BangLuong(new ThueLuyTien());
        private void button1_Click(object sender, EventArgs e)
        {
            using (Form2 f = new Form2())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    NhanVien nv = (NhanVien)f.NhanVienMoi;

                    // Tính số ngày đi làm để hiện lên bảng
                    int ngayDiLam = 22 - nv.ChamCong.NgayNghi;

                    // Thêm vào bảng đúng thứ tự (như cái hình image_29325a.png của bạn)
                    dgvNhanVien.Rows.Add(
                        nv.Ma,
                        nv.Ten,
                        (nv is NhanVienFullTime ? "Full-time" : "Part-time"),
                        ngayDiLam,          // Hiện số ngày đi làm vừa tính
                        nv.ChamCong.DiTre,    // Hiện số lần đi trễ vừa nhập từ bàn phím
                        bl.thue.tinhthue(nv.tinhluong()).ToString("N0"),
                        bl.luongthuc(nv).ToString("N0") + " VNĐ"
                        );
                }
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                // Hỏi lại cho chắc trước khi xóa
                var result = MessageBox.Show("Xóa thật hả đại ca?", "Xác nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    dgvNhanVien.Rows.Remove(dgvNhanVien.CurrentRow);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.BackColor = Color.FromArgb(220, 53, 69); // Màu đỏ chuyên cho nút xóa
            btnXoa.ForeColor = Color.White;
            btnXoa.FlatAppearance.BorderSize = 0;
            NhanVien nv1 = NhanVienFactory.tao("full", "Nguyễn Văn Khang", 101, 15000000.0, 2000000.0);
            nv1.ChamCong.NgayNghi = 0;
            nv1.ChamCong.DiTre = 0;
            ThemVaoBang(nv1); // Gọi cái hàm phụ mình viết ở dưới

            NhanVien nv2 = NhanVienFactory.tao("part", "Trần Thị Bé Hai", 102, 100, 50000.0);
            nv2.ChamCong.NgayNghi = 2;
            nv2.ChamCong.DiTre = 1;
            ThemVaoBang(nv2);
        }
        private void ThemVaoBang(NhanVien nv)
        {
            string loai = (nv is NhanVienFullTime) ? "Full-time" : "Part-time";
            int ngayLam = 22 - nv.ChamCong.NgayNghi;

            // Đổ vào bảng đúng thứ tự cột của đại ca
            dgvNhanVien.Rows.Add(
                nv.Ma,
                nv.Ten,
                loai,
                ngayLam,
                nv.ChamCong.DiTre,
                bl.thue.tinhthue(nv.tinhluong()).ToString("N0"),
                bl.luongthuc(nv).ToString("N0") + " VNĐ"
            );
        }
    }

}
