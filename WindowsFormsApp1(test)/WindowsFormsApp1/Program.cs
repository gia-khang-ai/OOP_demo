using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1 // Lưu ý: Tên này phải giống tên dự án của bạn
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }

    // --- COPY TOÀN BỘ CÁC CLASS CỦA BẠN VÀO ĐÂY ---
    // Mình đã sửa 'class' thành 'public class' để các Form có thể thấy nhau

    public class NhanVien
    {
        public string Ten { get; set; }
        public int Ma { get; set; }
        public ChamCong ChamCong { get; set; }

        public NhanVien(string Ten, int Ma)
        {
            this.Ten = Ten;
            this.Ma = Ma;
            this.ChamCong = new ChamCong();
        }

        public virtual double tinhluong() { return 0; }
    }

    public class ChamCong
    {
        public int NgayNghi { get; set; }
        public int DiTre { get; set; }
        public double tinhphat() { return DiTre * 50000; }
    }

    public class NhanVienFullTime : NhanVien
    {
        public double LuongCoBan { get; set; }
        public double Thuong { get; set; }
        public NhanVienFullTime(string Ten, int Ma, double LuongCoBan, double Thuong) : base(Ten, Ma)
        {
            this.LuongCoBan = LuongCoBan;
            this.Thuong = Thuong;
        }
        public override double tinhluong()
        {
            double luong1ngay = LuongCoBan / 22;
            int ngayLam = 22 - ChamCong.NgayNghi;
            double luong = (luong1ngay * (ngayLam < 0 ? 0 : ngayLam)) + Thuong - ChamCong.tinhphat();
            return luong < 0 ? 0 : luong;
        }
    }

    public class NhanVienPartTime : NhanVien
    {
        public int SoGio { get; set; }
        public double Luong1Gio { get; set; }
        public NhanVienPartTime(string Ten, int Ma, int SoGio, double Luong1Gio) : base(Ten, Ma)
        {
            this.SoGio = SoGio;
            this.Luong1Gio = Luong1Gio;
        }
        public override double tinhluong()
        {
            double luong = (SoGio * Luong1Gio) - ChamCong.tinhphat();
            return luong < 0 ? 0 : luong;
        }
    }

    public class NhanVienFactory
    {
        public static NhanVien tao(string loai, params object[] data)
        {
            if (loai == "full") return new NhanVienFullTime((string)data[0], (int)data[1], (double)data[2], (double)data[3]);
            if (loai == "part") return new NhanVienPartTime((string)data[0], (int)data[1], (int)data[2], (double)data[3]);
            throw new Exception("Loai ko hop le");
        }
    }

    public interface IThue { double tinhthue(double thuNhap); }

    public class ThueLuyTien : IThue
    {
        public double tinhthue(double thuNhap)
        {
            if (thuNhap <= 5000000) return 0;
            if (thuNhap <= 10000000) return (thuNhap - 5000000) * 0.1;
            return (5000000 * 0.1) + (thuNhap - 10000000) * 0.2;
        }
    }

    public class BangLuong
    {
        public IThue thue;
        public BangLuong(IThue thue) { this.thue = thue; }
        public double luongthuc(NhanVien nv)
        {
            double luong = nv.tinhluong();
            return luong - thue.tinhthue(luong);
        }
    }
}