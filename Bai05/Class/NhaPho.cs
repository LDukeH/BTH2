using System;
using System.Collections.Generic;
using System.Text;

namespace Bai05.Class
{
    internal class NhaPho : KhuDat
    {
        private int NamXayDung { get; set; }
        private int SoTang { get; set; }

        public NhaPho(string diaDiem, decimal giaBan, double dienTich, int namXayDung, int soTang)
            : base(diaDiem, giaBan, dienTich)
        {
            NamXayDung = namXayDung;
            SoTang = soTang;
        }

        public int GetNamXayDung()
        {
            return NamXayDung;
        }

        public override void Nhap()
        {
            base.Nhap();

            Console.WriteLine("--- Nhap thong tin rieng cho Nha Pho ---");
            int namXayDung;
            do
            {
                Console.Write("Nam xay dung: ");
            } while (!int.TryParse(Console.ReadLine(), out namXayDung) || namXayDung <= 0);
            NamXayDung = namXayDung;

            int soTang;
            do
            {
                Console.Write("So tang: ");
            } while (!int.TryParse(Console.ReadLine(), out soTang) || soTang <= 0);
            SoTang = soTang;
        }

        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"Nam xay dung: {NamXayDung}");
            Console.WriteLine($"So tang: {SoTang}");
            Console.WriteLine("-------------------------");
        }

        public override int Loai()
        {
            return 1; // 0: KhuDat, 1: NhaPho, 2: ChungCu
        }
    }
}