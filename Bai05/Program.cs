using System.Globalization;
using Bai05.Class;

namespace NhaDat
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            DanhSach ds = new DanhSach();

            // Nhap va hien thi danh sach khu dat
            ds.Nhap();
            ds.Xuat();

            // Tinh tong gia ban cua tung loai khu dat
            ds.TongGiaBan();

            //Hien thi co dieu kien
            ds.HienThiCoDieuKien();

            //Tim kiem
            ds.TimKiem();
        }
    }
}