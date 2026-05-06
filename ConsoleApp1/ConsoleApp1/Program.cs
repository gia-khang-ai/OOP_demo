using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OOP
{
    internal class Program
    {
        class NhanVien
        {
            private string _Ten;
            private int _Ma;
            private ChamCong _ChamCong;

            public string Ten
            {
                get { return _Ten; }
                set { _Ten = value; }
            }

            public int Ma
            {
                get { return _Ma; }
                set { _Ma = value; }
            }

            public ChamCong ChamCong
            {
                get { return _ChamCong; }
                set { _ChamCong = value; }
            }

            public NhanVien(string Ten, int Ma)
            {
                this.Ten = Ten;
                this.Ma = Ma;
                this.ChamCong = new ChamCong();
            }

            public virtual double tinhluong()
            {
                return 0;
            }
        }

        class ChamCong
        {
            public int NgayNghi { get; set; }
            public int DiTre { get; set; }

            public double tinhphat()
            {
                return DiTre * 50000;
            }
        }

        class NhanVienFullTime : NhanVien
        {
            public double LuongCoBan { get; set; }
            public double Thuong { get; set; }

            public NhanVienFullTime(string Ten, int Ma, double LuongCoBan, double Thuong)
                : base(Ten, Ma)
            {
                this.LuongCoBan = LuongCoBan;
                this.Thuong = Thuong;
            }

            public override double tinhluong()
            {
                double luong1ngay = LuongCoBan / 26;

                int ngayLam = 26 - ChamCong.NgayNghi;
                if (ngayLam < 0) ngayLam = 0;

                double luong = luong1ngay * ngayLam + Thuong - ChamCong.tinhphat();

                if (luong < 0) luong = 0;

                return luong;
            }
        }

        class NhanVienPartTime : NhanVien
        {
            public int SoGio { get; set; }
            public double Luong1Gio { get; set; }

            public NhanVienPartTime(string Ten, int Ma, int SoGio, double Luong1Gio)
                : base(Ten, Ma)
            {
                this.SoGio = SoGio;
                this.Luong1Gio = Luong1Gio;
            }

            public override double tinhluong()
            {
                double luong = SoGio * Luong1Gio - ChamCong.tinhphat();

                if (luong < 0) luong = 0;

                return luong;
            }
        }

        class NhanVienFactory
        {
            public static NhanVien tao(string loai, params object[] data)
            {
                if (loai == "full")
                {
                    return new NhanVienFullTime(
                        (string)data[0],
                        (int)data[1],
                        (double)data[2],
                        (double)data[3]);
                }
                else if (loai == "part")
                {
                    return new NhanVienPartTime(
                        (string)data[0],
                        (int)data[1],
                        (int)data[2],
                        (double)data[3]);
                }
                else
                {
                    throw new Exception("Loai nhan vien khong hop le");
                }
            }
        }

        interface IThue
        {
            double tinhthue(double thuNhap);
        }

        class ThueLuyTien : IThue
        {
            public double tinhthue(double thuNhap)
            {
                double thue = 0;

                if (thuNhap > 10000000)
                {
                    thue += (thuNhap - 10000000) * 0.2;
                    thuNhap = 10000000;
                }

                if (thuNhap > 5000000)
                {
                    thue += (thuNhap - 5000000) * 0.1;
                }

                return thue;
            }
        }

        class BangLuong
        {
            public IThue thue;

            public BangLuong(IThue thue)
            {
                this.thue = thue;
            }

            public double luongthuc(NhanVien nv)
            {
                double luong = nv.tinhluong();
                double tienThue = thue.tinhthue(luong);
                return luong - tienThue;
            }
        }

        class XuatFile
        {
            public static void xuat(List<NhanVien> ds, BangLuong bl)
            {
                using (StreamWriter sw = new StreamWriter("bangluong.txt"))
                {
                    foreach (NhanVien nv in ds)
                    {
                        sw.WriteLine("{0} - {1}", nv.Ten, bl.luongthuc(nv));
                    }
                }
            }
        }

   

        static void khungmenu()
        {
            Console.WriteLine("=====================================");
            Console.WriteLine("        QUAN LY NHAN VIEN");
            Console.WriteLine("=====================================");
            Console.WriteLine("1. Them nhan vien");
            Console.WriteLine("2. Xoa nhan vien");
            Console.WriteLine("3. Sua nhan vien");
            Console.WriteLine("4. Tim kiem");
            Console.WriteLine("5. Xem danh sach");
            Console.WriteLine("6. Xuat file");
            Console.WriteLine("0. Thoat");
            Console.WriteLine("=====================================");
            Console.Write("Chon: ");
        }

        static void immom()
        {
            Console.WriteLine("\nNhan Enter de quay lai menu...");
            Console.ReadLine();
            Console.Clear();
        }


     
        static void them(List<NhanVien> ds)
        {
            Console.Clear();

            Console.Write("Nhap so luong nhan vien muon them: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(" Nhan vien thu {0}", i + 1);

                Console.Write("Loai (full---part): ");
                string loai = Console.ReadLine();

                Console.Write("Ten: ");
                string ten = Console.ReadLine();

                Console.Write("Ma: ");
                int ma = int.Parse(Console.ReadLine());

                bool trung = ds.Any(x => x.Ma == ma);
                if (trung)
                {
                    Console.WriteLine("Ma bi trung! Nhap lai!");
                    i--;
                    continue;
                }

                NhanVien nv;

                if (loai == "full")
                {
                    Console.Write("Luong co ban: ");
                    double lcb = double.Parse(Console.ReadLine());

                    Console.Write("Thuong: ");
                    double thuong = double.Parse(Console.ReadLine());

                    nv = NhanVienFactory.tao("full", ten, ma, lcb, thuong);
                }
                else
                {
                    Console.Write("So gio: ");
                    int gio = int.Parse(Console.ReadLine());

                    Console.Write("Luong 1 gio: ");
                    double l1g = double.Parse(Console.ReadLine());

                    nv = NhanVienFactory.tao("part", ten, ma, gio, l1g);
                }

                Console.Write("Ngay nghi: ");
                nv.ChamCong.NgayNghi = int.Parse(Console.ReadLine());

                Console.Write("Di tre: ");
                nv.ChamCong.DiTre = int.Parse(Console.ReadLine());

                ds.Add(nv);

                Console.WriteLine("Da them!");
            }

            immom();
        }

        static void xoa(List<NhanVien> ds)
        {
            Console.Clear();

            Console.Write("Nhap ma: ");
            int ma = int.Parse(Console.ReadLine());

            var nv = ds.FirstOrDefault(x => x.Ma == ma);

            if (nv != null)
            {
                ds.Remove(nv);
                Console.WriteLine("Da xoa!");
            }
            else
            {
                Console.WriteLine("Khong tim thay!");
            }

            immom();
        }

        static void sua(List<NhanVien> ds)
        {
            Console.Clear();

            Console.Write("Nhap ma: ");
            int ma = int.Parse(Console.ReadLine());

            var nv = ds.FirstOrDefault(x => x.Ma == ma);

            if (nv == null)
            {
                Console.WriteLine("Khong tim thay!");
                immom();
                return;
            }

            Console.Write("Ten moi: ");
            nv.Ten = Console.ReadLine();

            Console.Write("Ngay nghi: ");
            nv.ChamCong.NgayNghi = int.Parse(Console.ReadLine());

            Console.Write("Di tre: ");
            nv.ChamCong.DiTre = int.Parse(Console.ReadLine());

            Console.WriteLine("Da sua!");
            immom();
        }

        static void tim(List<NhanVien> ds)
        {
            Console.Clear();

            Console.Write("Nhap ten: ");
            string ten = Console.ReadLine();

            var kq = ds.Where(x => x.Ten.Contains(ten)).ToList();

            foreach (var nv in kq)
            {
                Console.WriteLine("{0} - {1}", nv.Ten, nv.Ma);
            }

            immom();
        }

        static void xem(List<NhanVien> ds, BangLuong bl)
        {
            Console.Clear();

            foreach (NhanVien nv in ds)
            {
                Console.WriteLine("{0}  {1}  Luong: {2}", nv.Ten, nv.Ma, bl.luongthuc(nv));
            }

            immom();
        }

        static void Main(string[] args)
        {
            List<NhanVien> ds = new List<NhanVien>();

            IThue thue = new ThueLuyTien();
            BangLuong bl = new BangLuong(thue);

            while (true)
            {
                Console.Clear();
                khungmenu();

                int chon = int.Parse(Console.ReadLine());

                switch (chon)
                {
                    case 1: them(ds); break;
                    case 2: xoa(ds); break;
                    case 3: sua(ds); break;
                    case 4: tim(ds); break;
                    case 5: xem(ds, bl); break;
                    case 6:
                        XuatFile.xuat(ds, bl);
                        Console.WriteLine("Da xuat file!");
                        immom();
                        break;
                    case 0: return;
                }
            }
        }
    }
}