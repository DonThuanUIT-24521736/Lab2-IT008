using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Mời bạn nhập số dòng của ma trận: ");
            int row = int.Parse(Console.ReadLine());
            Console.WriteLine("Mời bạn nhập số cột của ma trận: "); 
            int col = int.Parse(Console.ReadLine());

            cMatrix matrix = new cMatrix(row, col);
            matrix.InputMatrix(); 
            matrix.OutputMatrix();

            Console.WriteLine("b) Nhập giá trị số nguyên cần tìm: "); 
            int key = int.Parse(Console.ReadLine());
            matrix.findMember(key);

            matrix.OutputPrimeNumber();
            matrix.RowContainMostPrime();

            Console.ReadLine(); 

        }
    }
}
