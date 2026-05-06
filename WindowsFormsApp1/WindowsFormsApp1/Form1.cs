using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{

    public partial class Form1 : Form
    {
        string connStr = @"Data Source=DESKTOP-UDC4S7J\SQLEXPRESS;Initial Catalog=QLNV_WINFORM;Integrated Security=True";


        public Form1()
        {
            InitializeComponent();
        }

        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        void loadSQL()
        {
            dgv.Rows.Clear();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = "SELECT * FROM NhanVien";
                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    dgv.Rows.Add(
                        rd["Ten"],
                        rd["Ma"],
                        rd["Loai"],
                        rd["NgayNghi"],
                        rd["DiTre"],
                        Convert.ToDouble(rd["LuongGoc"]).ToString("N0"),
                        Convert.ToDouble(rd["Thue"]).ToString("N0"),
                        Convert.ToDouble(rd["LuongThuc"]).ToString("N0")
                    );
                }
            }
        }
        double tinhthue(double thuNhap)
        {
            if (thuNhap <= 5000000) return 0;
            else if (thuNhap <= 10000000)
                return (thuNhap - 5000000) * 0.1;
            else
                return (5000000 * 0.1) + (thuNhap - 10000000) * 0.2;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open(); // vẫn test kết nối
            }

            cbLoai.Items.Add("full");
            cbLoai.Items.Add("part");

            dgv.Columns.Add("Ten", "Ten");
            dgv.Columns.Add("Ma", "Ma");
            dgv.Columns.Add("Loai", "Loai");
            dgv.Columns.Add("NgayNghi", "Ngay nghi");
            dgv.Columns.Add("DiTre", "Di tre");
            dgv.Columns.Add("LuongGoc", "Luong goc");
            dgv.Columns.Add("Thue", "Thue");
            dgv.Columns.Add("LuongThuc", "Luong thuc");

            // style
            dgv.BackgroundColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            loadSQL();
        }

        private void cbLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLoai.Text == "full")
            {
                txtLuong.Visible = true;
                txtThuong.Visible = true;

                txtGio.Visible = false;
                txtLuongGio.Visible = false;
            }
            else
            {
                txtLuong.Visible = false;
                txtThuong.Visible = false;

                txtGio.Visible = true;
                txtLuongGio.Visible = true;
            }
        }

        private void numTre_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void numNghi_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtTen.Text = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtMa.Text = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            cbLoai.Text = dgv.Rows[e.RowIndex].Cells[2].Value.ToString();

            numNghi.Value = int.Parse(dgv.Rows[e.RowIndex].Cells[3].Value.ToString());
            numTre.Value = int.Parse(dgv.Rows[e.RowIndex].Cells[4].Value.ToString());
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // check rỗng
            if (txtTen.Text == "" || txtMa.Text == "")
            {
                MessageBox.Show("Nhap thieu!");
                return;
            }

            string loai = cbLoai.Text;
            if (loai == "")
            {
                MessageBox.Show("Chon loai!");
                return;
            }

            // check trùng mã
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[1].Value != null && row.Cells[1].Value.ToString() == txtMa.Text)
                {
                    MessageBox.Show("Ma da ton tai!");
                    return;
                }
            }

            string ten = txtTen.Text;
            string ma = txtMa.Text;

            int ngayNghi = (int)numNghi.Value;
            int diTre = (int)numTre.Value;

            double luong = 0;

            // ===== FULL =====
            if (loai == "full")
            {
                double lcb, thuong;

                if (!double.TryParse(txtLuong.Text, out lcb) ||
                    !double.TryParse(txtThuong.Text, out thuong))
                {
                    MessageBox.Show("Nhap sai luong!");
                    return;
                }

                int ngayLam = 26 - ngayNghi;
                if (ngayLam < 0) ngayLam = 0;

                double luong1Ngay = lcb / 26;

                luong = (luong1Ngay * ngayLam) + thuong - (diTre * 50000);
            }

            // ===== PART =====
            else
            {
                int gio;
                double l1g;

                if (!int.TryParse(txtGio.Text, out gio) ||
                    !double.TryParse(txtLuongGio.Text, out l1g))
                {
                    MessageBox.Show("Nhap sai gio!");
                    return;
                }

                luong = (gio * l1g) - (diTre * 50000);
            }

            if (luong < 0) luong = 0;

            double thue = tinhthue(luong);
            double luongThuc = luong - thue;

            dgv.Rows.Add(
                ten,
                ma,
                loai,
                ngayNghi,
                diTre,
                luong.ToString("N0"),
                thue.ToString("N0"),
                luongThuc.ToString("N0")
            );

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"INSERT INTO NhanVien 
(Ma, Ten, Loai, NgayNghi, DiTre, LuongGoc, Thue, LuongThuc)
VALUES (@ma,@ten,@loai,@nghi,@tre,@luong,@thue,@thuc)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@loai", loai);
                cmd.Parameters.AddWithValue("@nghi", ngayNghi);
                cmd.Parameters.AddWithValue("@tre", diTre);
                cmd.Parameters.AddWithValue("@luong", luong);
                cmd.Parameters.AddWithValue("@thue", thue);
                cmd.Parameters.AddWithValue("@thuc", luongThuc);

                cmd.ExecuteNonQuery();
            }
            loadSQL();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chon dong can xoa!");
                return;
            }

            string ma = dgv.SelectedRows[0].Cells[1].Value.ToString();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = "DELETE FROM NhanVien WHERE Ma=@ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", ma);

                cmd.ExecuteNonQuery();
            }

            loadSQL();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;

            string ten = txtTen.Text;
            string ma = txtMa.Text;
            string loai = cbLoai.Text;

            int ngayNghi = (int)numNghi.Value;
            int diTre = (int)numTre.Value;

            double luong = 0;

            if (loai == "full")
            {
                double lcb = double.Parse(txtLuong.Text);
                double thuong = double.Parse(txtThuong.Text);

                int ngayLam = 26 - ngayNghi;
                if (ngayLam < 0) ngayLam = 0;

                double luong1Ngay = lcb / 26;

                luong = (luong1Ngay * ngayLam) + thuong - (diTre * 50000);
            }
            else
            {
                int gio = int.Parse(txtGio.Text);
                double l1g = double.Parse(txtLuongGio.Text);

                luong = (gio * l1g) - (diTre * 50000);
            }

            dgv.CurrentRow.Cells[0].Value = ten;
            dgv.CurrentRow.Cells[1].Value = ma;
            dgv.CurrentRow.Cells[2].Value = loai;
            dgv.CurrentRow.Cells[3].Value = ngayNghi;
            dgv.CurrentRow.Cells[4].Value = diTre;
            dgv.CurrentRow.Cells[5].Value = luong.ToString("N0");
            double thue = tinhthue(luong);
            double luongThuc = luong - thue;

            
            dgv.CurrentRow.Cells[6].Value = thue.ToString("N0");
            dgv.CurrentRow.Cells[7].Value = luongThuc.ToString("N0");
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = @"UPDATE NhanVien SET 
Ten=@ten,
Loai=@loai,
NgayNghi=@nghi,
DiTre=@tre,
LuongGoc=@luong,
Thue=@thue,
LuongThuc=@thuc
WHERE Ma=@ma";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@ten", ten);
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@loai", loai);
                cmd.Parameters.AddWithValue("@nghi", ngayNghi);
                cmd.Parameters.AddWithValue("@tre", diTre);
                cmd.Parameters.AddWithValue("@luong", luong);
                cmd.Parameters.AddWithValue("@thue", thue);
                cmd.Parameters.AddWithValue("@thuc", luongThuc);
                cmd.ExecuteNonQuery();
            }

            loadSQL();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            StreamWriter sw = new StreamWriter("bangluong.txt");

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    sw.WriteLine(
                        row.Cells[0].Value + " | " +
                        row.Cells[1].Value + " | " +
                        row.Cells[2].Value + " | " +
                        row.Cells[3].Value + " | " +
                        row.Cells[4].Value + " | " +
                        row.Cells[5].Value + " | " +
                        row.Cells[6].Value + " | " +
                        row.Cells[7].Value
                    );
                }
            }

            sw.Close();
            MessageBox.Show("Da xuat file!");
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tukhoa = txtTim.Text.Trim();

            dgv.Rows.Clear();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql;

                SqlCommand cmd;

                // nếu là số → tìm theo MÃ
                if (int.TryParse(tukhoa, out _))
                {
                    sql = "SELECT * FROM NhanVien WHERE Ma = @tk";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tk", tukhoa);
                }
                else // nếu là chữ → tìm theo TÊN
                {
                    sql = "SELECT * FROM NhanVien WHERE Ten LIKE @tk";
                    cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tk", "%" + tukhoa + "%");
                }

                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    dgv.Rows.Add(
                        rd["Ten"],
                        rd["Ma"],
                        rd["Loai"],
                        rd["NgayNghi"],
                        rd["DiTre"],
                        Convert.ToDouble(rd["LuongGoc"]).ToString("N0"),
                        Convert.ToDouble(rd["Thue"]).ToString("N0"),
                        Convert.ToDouble(rd["LuongThuc"]).ToString("N0")
                    );
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtTim.Text = "";
            loadSQL();
        }
    }
}
