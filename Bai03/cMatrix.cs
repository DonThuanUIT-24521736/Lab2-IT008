using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai03
{
    internal class cMatrix
    {
        private int col;
        private int row;
        private int[,] matrix;
        private bool containPrimeNumber; 

        public cMatrix(int n, int m) // Constructor.
        {
            row = n;
            col = m;
            matrix = new int[row, col];
            containPrimeNumber = true; 
        }

        private bool isPrime(int n) // Kiểm tra số nguyên tố 
        {
            if(n < 2) return false; 
            for(int i = 2; i * i <= n; i++)
            {
                if (n % i == 0) return false; 
            }
            return true; 
        }
        public void InputMatrix() // phương thức nhập. 
        {
            Console.WriteLine("a.1) Mời bạn nhập các phần tử trong ma trận: "); 
            for(int i = 0; i < matrix.GetLength(0); i++)
            {
                for(int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"matrix[{i+1},{j+1}] = ");
                    matrix[i, j] = int.Parse(Console.ReadLine()); 
                }
            }
        }
        public void OutputMatrix() // phương thức xuất 
        {
            Console.WriteLine($"a.2) Ma trận {row}x{col}: "); 
            for(int i = 0; i < matrix.GetLength(0); i++)
            {
                for(int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + " "); 
                }
                Console.WriteLine(); 
            }    
        }
        public void findMember(int k) // tìm số nguyên k
        {
            bool found = false; 
            for(int i = 0; i < matrix.GetLength(0); i++)
            {
                for(int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] == k)
                    {
                        if (found == false)
                        {
                            found = true;
                            Console.WriteLine($"Số nguyên {k} chứa trong ma trận tại vị trí: ");
                        }
                            Console.WriteLine($"[{i+1},{j+1}] tức dòng {i+1} cột {j+1}"); 
                        
                    }
                }
            }
            if(found == false)
            {
                Console.WriteLine($"Trong ma trận không có số nguyên {k}"); 
            }
        }
        public void OutputPrimeNumber() // xuất các số nguyên tố trong ma trận 
        {
            bool found = false;
            HashSet<int> primeNumber = new HashSet<int>(); 
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (isPrime(matrix[i, j]))
                    {
                        found = true;
                        primeNumber.Add(matrix[i, j]); 
                    }
                }
            }
            Console.WriteLine();
            if (found == false)
            {
                containPrimeNumber = false;
                Console.WriteLine("c,d) Ma trận không có số nguyên tố nào");
            }
            else
            {
                // nếu có số nguyên tố xuất các số nguyên tố theo thứ tự tăng dần. 
                List<int> primeNumbers = primeNumber.ToList(); 
                primeNumbers.Sort();

                Console.WriteLine("c) Các số nguyên tố trong ma trận là: "); 
                foreach(int p in primeNumbers)
                {
                    Console.Write(p + " ");
                }
                Console.WriteLine();
            }
        }
        public void RowContainMostPrime() // hàng có nhiều số nguyên tố nhất 
        {
            if (containPrimeNumber == false)
            {
                return; 
            }
            int maxCount = 0;
            int rowMax = -1; 

            for(int i = 0; i < matrix.GetLength(0); i++)
            {
                int cnt = 0; 
                for(int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (isPrime(matrix[i, j]) == true)
                    {
                        cnt++; 
                    }
                }
                if (cnt > maxCount) 
                {
                    rowMax = i;
                    maxCount = cnt; 
                }
            }
            Console.WriteLine($"d) Dòng {rowMax+1} chứa nhiều số nguyên tố nhất trong ma trận "); 
        }
    }
}
