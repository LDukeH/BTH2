namespace MaTran
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //a)
            int[,] maTran = NhapMaTran();
            XuatMaTran(maTran);

            //b)
            TimKiemPhanTu(maTran);

            //c)
            InSoNguyenTo(maTran);

            //d)
            DongCoNhieuSoNguyenToNhat(maTran);
        }

        //a) Nhap va xuat
        private static int[,] NhapMaTran()
        {
            Console.Write("Nhap vao so dong: ");
            int n = NhapVaKiemTra();
            Console.Write("Nhap vao so cot: ");
            int m = NhapVaKiemTra();
            int[,] matrix = new int[n, m];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"Nhap phan tu [{i},{j}]: ");

                    bool isValid = int.TryParse(Console.ReadLine(), out matrix[i, j]);
                    if (!isValid)
                    {
                        Console.WriteLine("Vui long nhap lai!");
                        j--;
                    }
                }
            }
            return matrix;
        }

        private static void XuatMaTran(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        //b) Tim kiem phan tu
        private static void TimKiemPhanTu(int[,] matrix)
        {
            Console.Write("\nNhap phan tu can tim: ");
            bool isValid = int.TryParse(Console.ReadLine(), out int x);
            if (!isValid)
            {
                Console.WriteLine("Vui long nhap lai!");
                return;
            }

            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] == x)
                    {
                        Console.WriteLine($"Phan tu {x} duoc tim thay tai vi tri [{i},{j}]");
                        found = true;
                    }
                }
            }
            if (!found)
            {
                Console.WriteLine($"Khong tim thay phan tu {x} trong ma tran");
            }
        }

        //c) In ra cac so nguyen to trong ma tran
        private static void InSoNguyenTo(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            Console.WriteLine("\nCac so nguyen to trong ma tran:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (LaSoNguyenTo(matrix[i, j]))
                    {
                        Console.Write(matrix[i, j] + "\t");
                    }
                }
            }
            Console.WriteLine();
        }

        //d) Dong co nhieu so nguyen to nhat
        private static void DongCoNhieuSoNguyenToNhat(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            int maxCount = 0;
            int dong = -1;

            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < m; j++)
                {
                    if (LaSoNguyenTo(matrix[i, j]))
                    {
                        count++;
                    }
                }
                if (count > maxCount)
                {
                    maxCount = count;
                    dong = i;
                }
            }
            if (dong != -1)
            {
                Console.WriteLine($"\nDong co nhieu so nguyen to nhat la dong {dong} voi {maxCount} so nguyen to.");
            }
            else
            {
                Console.WriteLine("\nKhong co so nguyen to trong ma tran.");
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

        private static bool LaSoNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
    }
}