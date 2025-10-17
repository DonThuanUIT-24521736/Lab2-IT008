using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Program
    {
        static cFraction NhapPhanSo()
        {
            // Nhập tử số: 
            Console.Write("Tử số = ");
            int tu = int.Parse(Console.ReadLine());
            // Nhập mẫu số: 
            bool check = false;
            int mau = 1;
            do
            {
                if (check == false)
                {
                    check = true;
                }
                else
                {
                    Console.WriteLine("Mẫu số không thể bằng 0, vui lòng nhập lại !");
                }
                Console.Write("Mẫu số = ");
                mau = int.Parse(Console.ReadLine());
            }
            while (mau == 0);

            return new cFraction(tu, mau);
        }
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // --- Phần 1: Nhập 2 phân số ---
            Console.WriteLine("Nhập phân số thứ nhất:");
            cFraction a = NhapPhanSo();

            Console.WriteLine("Nhập phân số thứ hai:");
            cFraction b = NhapPhanSo();

            Console.WriteLine("\nKết quả:");
            Console.WriteLine($"Tổng: {a + b}");
            Console.WriteLine($"Hiệu: {a - b}");
            Console.WriteLine($"Tích: {a * b}");
            Console.WriteLine($"Thương: {a / b}");

            // --- Phần 2: Nhập danh sách phân số ---
            Console.Write("\nNhập số lượng phân số trong dãy: ");
            int n = int.Parse(Console.ReadLine());
            List<cFraction> list = new List<cFraction>();

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Phân số thứ {i + 1}:");
                list.Add(NhapPhanSo());
            }

            // Tìm phân số lớn nhất
            cFraction max = list[0];
            foreach (cFraction f in list)
                if (f.CompareTo(max) > 0)
                    max = f;

            Console.WriteLine($"\nPhân số lớn nhất là: {max}");

            // Sắp xếp tăng dần
            list.Sort();
            Console.WriteLine("Dãy phân số sau khi sắp tăng dần:");
            foreach (cFraction f in list)
                Console.Write(f + " ");
            Console.WriteLine();
        }

    }
}

