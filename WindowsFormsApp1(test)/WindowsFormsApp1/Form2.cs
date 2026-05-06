using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        // 1. Dòng này nằm RIÊNG BIỆT ở trên, không nằm trong hàm nào hết
        public NhanVien NhanVienMoi { get; set; }

        public Form2()
        {
            InitializeComponent();
        }

        // 2. Đây là hàm xử lý khi bấm nút Lưu
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy thông tin cơ bản
                string ten = txtTen.Text;
                int ma = int.Parse(txtMa.Text);

                // 2. Tạo đối tượng nhân viên (Full-time hoặc Part-time)
                if (cboLoai.Text == "Full-time")
                    NhanVienMoi = NhanVienFactory.tao("full", ten, ma, 10000000.0, 2000000.0);
                else
                    NhanVienMoi = NhanVienFactory.tao("part", ten, ma, 100, 50000.0);

                // 3. ĐÂY LÀ CHỖ THÊM MỚI: Bốc số từ bàn phím ném vào Object
                // Ép kiểu txtNgayNghi.Text và txtDiTre.Text từ chữ sang số
                NhanVienMoi.ChamCong.NgayNghi = int.Parse(txtNgayNghi.Text);
                NhanVienMoi.ChamCong.DiTre = int.Parse(txtDiTre.Text);

                // 4. Đóng Form 2 và báo cho Form 1 là "Xong rồi đấy!"
                this.DialogResult = DialogResult.OK;
            }
            catch
            {
                MessageBox.Show("Nhập số vào ô Ngày nghỉ/Đi trễ đại ca ơi, đừng nhập chữ!");
            }
        }

        // Nếu bạn lỡ tay nhấp đúp tạo ra hàm btnLuu_Click thì cứ để trống hoặc xóa đi
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Để trống cũng được
        }

        private void txtMa_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.BackColor = Color.FromArgb(0, 123, 255); // Màu xanh dương hiện đại
            btnLuu.ForeColor = Color.White;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLuu.Text = "LƯU NHÂN VIÊN";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}