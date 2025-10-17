using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    internal class cKhuDat : cGiaoDich
    {
        public cKhuDat() : base() { }

        public cKhuDat(string diaDiem, double giaBan, double dienTich) 
        : base (diaDiem, giaBan, dienTich) { }

        public override void Nhap()
        {

            Console.WriteLine("Nhập thông tin khu đất: "); 
            base.Nhap();
        }
        public override void Xuat()
        {
            Console.WriteLine($"Thông Tin Khu Đất tại địa điểm {diaDiem}: ");
            base.Xuat(); 
        }
    
    }
}
