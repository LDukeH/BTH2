using System;
using System.Collections.Generic;
using System.Text;

namespace Bai04
{
    internal class PhanSo
    {
        private int tuSo { get; set; }
        private int mauSo { get; set; }

        public PhanSo()
        {
            tuSo = 0;
            mauSo = 0;
        }

        public PhanSo(int tuSo, int mauSo)
        {
            this.tuSo = tuSo;
            this.mauSo = mauSo;
        }

        public void Nhap()
        {
            Console.Write("Nhap tu so: ");
            int tu = NhapVaKiemTra();
            Console.Write("Nhap mau so: ");
            int mau = NhapVaKiemTra();

            this.tuSo = tu;
            this.mauSo = mau;
        }

        public static void Xuat(PhanSo x)
        {
            int ucln = UCLN(x.tuSo, x.mauSo);

            if (x.mauSo != 0)
            {
                if (x.mauSo < 0)
                {
                    x.tuSo = -x.tuSo;
                    x.mauSo = -x.mauSo;
                }

                x.tuSo /= ucln;
                x.mauSo /= ucln;

                if (x.tuSo == 0)
                {
                    Console.WriteLine(0);
                    return;
                }
                else if (x.mauSo == 1)
                {
                    Console.WriteLine(x.tuSo);
                    return;
                }
                else
                {
                    Console.WriteLine($"{x.tuSo}/{x.mauSo}");
                }
            }
        }

        //Cac phep toan +, -, *, /
        public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            PhanSo c = new PhanSo();
            c.tuSo = a.tuSo * b.mauSo + b.tuSo * a.mauSo;
            c.mauSo = a.mauSo * b.mauSo;
            return c;
        }

        public static PhanSo operator -(PhanSo a, PhanSo b)
        {
            PhanSo c = new PhanSo();
            c.tuSo = a.tuSo * b.mauSo - b.tuSo * a.mauSo;
            c.mauSo = a.mauSo * b.mauSo;
            return c;
        }

        public static PhanSo operator *(PhanSo a, PhanSo b)
        {
            PhanSo c = new PhanSo();
            c.tuSo = a.tuSo * b.tuSo;
            c.mauSo = a.mauSo * b.mauSo;
            return c;
        }

        public static PhanSo operator /(PhanSo a, PhanSo b)
        {
            PhanSo c = new PhanSo();
            c.tuSo = a.tuSo * b.mauSo;
            c.mauSo = a.mauSo * b.tuSo;
            if (b.tuSo == 0)
            {
                Console.WriteLine("Khong the thuc hien phep chia cho 0");
            }
            return c;
        }

        public int getTuSo()
        {
            return this.tuSo;
        }

        public int getMauSo()
        {
            return this.mauSo;
        }

        //Cac ham ho tro
        public static int UCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public static int NhapVaKiemTra()
        {
            int n;
            while (true)
            {
                bool isValid = int.TryParse(Console.ReadLine(), out n);

                if (isValid) return n;
                Console.WriteLine("Vui long nhap lai!");
            }
        }

        public static int SoSanh(PhanSo x, PhanSo y)
        {
            double a = (double)x.tuSo / x.mauSo;
            double b = (double)y.tuSo / y.mauSo;

            if (a > b) return 1;
            else if (a < b) return -1;
            else return 0;
        }
    }
}