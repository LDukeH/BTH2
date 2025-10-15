using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Globalization;

namespace NgayTrongThang
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Nhap thang: ");
            int m = NhapVaKiemTra();

            if (m < 1 || m > 12)
            {
                Console.WriteLine("Thang khong hop le! Vui long nhap lai.");
                return;
            }

            Console.Write("Nhap nam: ");
            int y = NhapVaKiemTra();

            if (y > 9999)
            {
                Console.WriteLine("Nam khong hop le! Vui long nhap lai.");
                return;
            }

            LichThang(m, y);
        }

        //Lich thang
        private static void LichThang(int m, int y)
        {
            string[] ngayTrongTuan = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];

            string[] names = DateTimeFormatInfo.CurrentInfo.AbbreviatedDayNames;

            int soNgayTrongThang = DateTime.DaysInMonth(y, m);
            string ngayDauTrongThang = names[(int)new DateTime(y, m, 1).DayOfWeek];

            Console.WriteLine($"\nMonth: {m}/{y}:");
            for (int i = 0; i < names.Length; i++)
            {
                Console.Write(names[i] + "\t");
            }
            Console.WriteLine();

            bool started = false;

            int day = 1;

            for (int i = 0; i < 7 * 6; i++)
            {
                if (i % 7 == 0 && i != 0)
                {
                    Console.WriteLine();
                }
                if (ngayDauTrongThang == ngayTrongTuan[i % 7])
                {
                    started = true;
                }

                if (started && day <= soNgayTrongThang)
                {
                    Console.Write(day + "\t");
                    day++;
                }
                else
                {
                    Console.Write("\t");
                }
            }
        }

        //Ham kiem tra
        private static int NhapVaKiemTra()
        {
            int n;
            while (true)
            {
                bool isValid = int.TryParse(Console.ReadLine(), out n);

                if (isValid && n > 0) return n;
                Console.WriteLine("Vui long nhap lai!");
            }
        }
    }
}