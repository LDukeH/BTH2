using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Bai05.Class
{
    internal class KhuDat
    {
        protected string DiaDiem { get; set; }
        protected decimal GiaBan { get; set; }
        protected double DienTich { get; set; }

        // Constructor (Hàm khởi tạo) cho lớp cha
        public KhuDat(string diaDiem, decimal giaBan, double dienTich)
        {
            DiaDiem = diaDiem;
            GiaBan = giaBan;
            DienTich = dienTich;
        }

        public decimal GetGiaBan()
        {
            return GiaBan;
        }

        public double GetDienTich()
        {
            return DienTich;
        }

        public string GetDiaDiem()
        {
            return DiaDiem;
        }

        public virtual int Loai()
        {
            return 0; // 0: KhuDat, 1: NhaPho, 2: ChungCu
        }

        public virtual void Nhap()
        {
            Console.WriteLine("\n--- Nhap thong tin ---");
            do
            {
                Console.Write("Dia diem: ");
                DiaDiem = Console.ReadLine();
            } while (string.IsNullOrEmpty(DiaDiem));

            decimal giaBan;
            do
            {
                Console.Write("Gia ban (VND): ");
            } while (!decimal.TryParse(Console.ReadLine(), out giaBan) || giaBan < 0);
            GiaBan = giaBan;

            double dienTich;
            do
            {
                Console.Write("Dien tich (m2): ");
            } while (!double.TryParse(Console.ReadLine(), out dienTich) || dienTich <= 0);
            DienTich = dienTich;
        }

        public virtual void Xuat()
        {
            var culture = new CultureInfo("vi-VN");
            Console.WriteLine("--- Thong tin Khu Dat ---");
            Console.WriteLine($"Dia diem: {DiaDiem}");
            Console.WriteLine($"Gia ban: {GiaBan.ToString()} VND");
            Console.WriteLine($"Dien tich: {DienTich} m2");
        }
    }
}