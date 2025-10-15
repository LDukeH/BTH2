using System;
using System.Collections.Generic;
using System.Text;

namespace Bai05.Class
{
    internal class DanhSach
    {
        private List<KhuDat> danhSachKhuDat;
        private int soLuongKhuDat;

        public DanhSach()
        {
            danhSachKhuDat = new List<KhuDat>();
        }

        public void Nhap()
        {
            do
            {
                Console.Write("Nhap so luong khu dat: ");
            } while (!int.TryParse(Console.ReadLine(), out soLuongKhuDat) || soLuongKhuDat <= 0);

            for (int i = 0; i < soLuongKhuDat; i++)
            {
                Console.WriteLine($"\n--- Nhap thong tin khu dat thu {i + 1} ---");
                int loai;
                do
                {
                    Console.Write("Chon loai khu dat (0: Khu Dat, 1: Nha Pho, 2: Chung Cu): ");
                } while (!int.TryParse(Console.ReadLine(), out loai) || loai < 0 || loai > 2);
                KhuDat khuDat;
                switch (loai)
                {
                    case 0:
                        khuDat = new KhuDat("", 0, 0);
                        break;

                    case 1:
                        khuDat = new NhaPho("", 0, 0, 0, 0);
                        break;

                    case 2:
                        khuDat = new ChungCu("", 0, 0, 0, 0);
                        break;

                    default:
                        Console.Error.WriteLine("Loai khong hop le, mac dinh là Khu Dat.");
                        khuDat = new KhuDat("", 0, 0);
                        break;
                }
                khuDat.Nhap();
                danhSachKhuDat.Add(khuDat);
            }
        }

        public void Xuat()
        {
            Console.WriteLine("\n--- Danh sach tat ca khu dat ---");
            foreach (var khuDat in danhSachKhuDat)
            {
                khuDat.Xuat();
            }
        }

        public void TongGiaBan()
        {
            decimal tongGiaBan = 0;
            foreach (var khuDat in danhSachKhuDat)
            {
                tongGiaBan += khuDat.GetGiaBan();
            }
            Console.WriteLine($"\nTong gia ban cua tat ca khu dat: {tongGiaBan:N0} VND");
        }

        public void HienThiCoDieuKien()
        {
            Console.WriteLine("\n--- Danh sach khu dat du dieu kien ---");
            foreach (var khuDat in danhSachKhuDat)
            {
                if (khuDat.GetDienTich() > 100)
                {
                    khuDat.Xuat();
                }
                else if (khuDat.Loai() == 1 && khuDat is NhaPho nhaPho)
                {
                    if (nhaPho.GetNamXayDung() >= 2019 && nhaPho.GetDienTich() > 60)
                    {
                        nhaPho.Xuat();
                    }
                }
            }
        }

        public void TimKiem()
        {
            string diaDiem;
            decimal giaBan;
            double dienTich;
            Console.WriteLine("\n---- Tim kiem khu dat ----");

            //Nhap va kiem tra
            do
            {
                Console.Write("Dia diem: ");
                diaDiem = Console.ReadLine();
            } while (string.IsNullOrEmpty(diaDiem));

            do
            {
                Console.Write("Gia ban (VND): ");
            } while (!decimal.TryParse(Console.ReadLine(), out giaBan) || giaBan < 0);

            do
            {
                Console.Write("Dien tich (m2): ");
            } while (!double.TryParse(Console.ReadLine(), out dienTich) || dienTich <= 0);

            bool timThay = false;
            Console.WriteLine("\n--- Danh sach khu dat phu hop voi tim kiem ---");
            foreach (var khuDat in danhSachKhuDat)
            {
                if (String.Equals(diaDiem, khuDat.GetDiaDiem(), StringComparison.OrdinalIgnoreCase))
                {
                    if (khuDat.GetGiaBan() <= giaBan && khuDat.GetDienTich() >= dienTich)
                    {
                        khuDat.Xuat();
                        timThay = true;
                    }
                }
            }

            if (!timThay)
            {
                Console.Write("\nKhong tim thay khu dat nao phu hop voi tim kiem.");
            }
        }
    }
}