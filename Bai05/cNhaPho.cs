using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    internal class cNhaPho : cGiaoDich
    {
        public int namXayDung { get;protected set; }
        public int soTang { get;protected set; }
        public cNhaPho() : base() { }

        public cNhaPho(string diaDiem, double giaBan, double dienTich, int namXayDung, int soTang)
            : base(diaDiem, giaBan, dienTich)
        {
            this.namXayDung = namXayDung;
            this.soTang = soTang; 
        }

        public override void Nhap()
        {
            Console.WriteLine("Nhập thông tin nhà phố: ");
            base.Nhap();
            Console.WriteLine("Nhập năm xây dựng: "); 
            namXayDung = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhập số tầng: "); 
            soTang = int.Parse(Console.ReadLine());
        }

        public override void Xuat()
        {
            Console.WriteLine($"Thông tin nhà phố tại địa điểm {diaDiem}: ");
            base.Xuat();
            Console.WriteLine($"Năm xây dựng: {namXayDung} \n" +
                              $"Số tầng: {soTang}"
                );
        }

    }
}
