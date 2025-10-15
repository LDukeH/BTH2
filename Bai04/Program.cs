using System.Numerics;
using Bai04;

namespace BaiPhanSo
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            PhanSo x = new PhanSo();
            PhanSo y = new PhanSo();

            Console.WriteLine("Nhap phan so x:");
            x.Nhap();

            if (x.getMauSo() == 0)
            {
                Console.WriteLine("Mau so khong hop le!");
                return;
            }

            Console.WriteLine("Nhap phan so y:");
            y.Nhap();

            if (y.getMauSo() == 0)
            {
                Console.WriteLine("Mau so khong hop le!");
                return;
            }

            //Cac phep toan +,-,*,/
            Console.Write("Tong: ");
            PhanSo.Xuat(x + y);

            Console.Write("Hieu: ");
            PhanSo.Xuat(x - y);

            Console.Write("Tich: ");
            PhanSo.Xuat(x * y);

            Console.Write("Thuong: ");
            PhanSo.Xuat(x / y);

            //Mang cac phan so
            Console.Write("\nNhap so luong phan so co trong day: ");
            int n = PhanSo.NhapVaKiemTra();

            PhanSo[] arr = new PhanSo[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhap phan so thu {i + 1}:");
                arr[i] = new PhanSo();
                arr[i].Nhap();
                if (arr[i].getMauSo() == 0)
                {
                    Console.WriteLine("Mau so khong hop le!");
                    return;
                }
            }

            //Sap xep mang tang dan
            arr.Sort((a, b) => PhanSo.SoSanh(a, b));

            //Mang sau khi sap xep
            Console.WriteLine("\nMang sau khi sap xep:");
            for (int i = 0; i < n; i++)
            {
                PhanSo.Xuat(arr[i]);
            }
        }
    }
}