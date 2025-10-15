using System;
using System.Collections.Generic;
using System.Text;

namespace Bai05.Class
{
    internal class ChungCu : KhuDat
    {
        private int Tang { get; set; }

        public ChungCu(string diaDiem, decimal giaBan, double dienTich, int namXayDung, int soTang)
            : base(diaDiem, giaBan, dienTich)
        {
            Tang = soTang;
        }

        public override void Nhap()
        {
            base.Nhap(); // 1. Gọi hàm Nhap() của lớp cha

            // 2. Nhập thêm thông tin riêng của Chung Cư
            Console.WriteLine("--- Nhap thông tin rieng cua Chung Cu ---");
            int tang;
            do
            {
                Console.Write("Tang so: ");
            } while (!int.TryParse(Console.ReadLine(), out tang) || tang <= 0);
            Tang = tang;
        }

        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"Tang: {Tang}");
            Console.WriteLine("-------------------------");
        }

        public override int Loai()
        {
            return 2; // 0: KhuDat, 1: NhaPho, 2: ChungCu
        }
    }
}