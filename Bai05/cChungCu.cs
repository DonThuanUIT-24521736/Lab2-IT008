using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    internal class cChungCu : cGiaoDich
    {
        public int Tang { get;protected set; }

        public cChungCu() : base() { }
        public cChungCu(string diaDiem, double giaBan, double dienTich, int Tang)
            : base(diaDiem, giaBan, dienTich)
        {
            this.Tang = Tang; 
        }
        public override void Nhap()
        {
            Console.WriteLine("Nhập thông tin chung cư: ");
            base.Nhap();
            Console.WriteLine("Nhập số tầng: "); 
            Tang = int.Parse(Console.ReadLine());
        }
        public override void Xuat()
        {
            Console.WriteLine($"Thông tin chung cư tại địa điểm {diaDiem}");
            base.Xuat();
            Console.WriteLine($"Tầng : {Tang}"); 
        }
    }
}
