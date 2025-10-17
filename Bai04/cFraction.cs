using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class cFraction : IComparable<cFraction>
    {

        private int Tu; // Tử số.
        private int Mau; // Mẩu số. 
       
        public int getTu()
        {
            return Tu; 
        }
        public void setTu(int tu)
        {
            Tu = tu; 
        }
        public int getMau()
        {
            return Mau; 
        }
        public void setMau(int mau)
        {
            if(mau == 0)
            {
                Console.WriteLine("Mẫu số không thể bằng không! (sẽ tự động gán mẫu bằng 1)");
                Mau = 1; 
            }
            else Mau = mau; 

        }
        
        private int UCLN(int a, int b)
        {
            while(b != 0)
            {
                int temp = a % b;
                a = b;
                b = temp; 
            }
            return a; 
        }
        private void RutGon()
        {
            int ucln = UCLN(Math.Abs(Tu), Math.Abs(Mau));
            Tu /= ucln;
            Mau /= ucln; 

            if(Mau < 0)
            {
                Tu = -Tu;
                Mau = -Mau; 
            }
        }
       // Constructor: 
        public cFraction(int tu = 0, int mau = 1)
        {
            setTu(tu);
            setMau(mau); 
            RutGon(); 
        }

        public static cFraction operator +(cFraction a, cFraction b)
        {
            return new cFraction(a.Tu * b.Mau + b.Tu * a.Mau, a.Mau * b.Mau); 
        }
        public static cFraction operator -(cFraction a, cFraction b)
        {
            return new cFraction(a.Tu * b.Mau - b.Tu * a.Mau, a.Mau * b.Mau); 
        }
        public static cFraction operator *(cFraction a, cFraction b)
        {
            return new cFraction(a.Tu * b.Tu, a.Mau * b.Mau); 
        }
        public static cFraction operator /(cFraction a, cFraction b)
        {
            if(b.Tu == 0)
            {
                throw new DivideByZeroException("Không thể chia cho không!");
            }
            return new cFraction(a.Tu * b.Mau, a.Mau * b.Tu);
        }

        public int CompareTo(cFraction other)
        {
            double a = (double)this.Tu / this.Mau;
            double b = (double)other.Tu / other.Mau;
            return a.CompareTo(b); 
        }
        
        public override string ToString()
        {
            if (Mau == 1) return Tu.ToString();
            return $"{Tu}/{Mau}"; 
        }
    }
}
