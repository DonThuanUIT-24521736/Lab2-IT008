using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    internal class cGiaoDich
    {
        public string diaDiem { get;protected set; }
        public double giaBan { get;protected set; }
        public double dienTich { get;protected set; }

        public cGiaoDich() { }

        public cGiaoDich(string diaDiem, double giaBan, double dienTich)
        {
            this.diaDiem = diaDiem;
            this.giaBan = giaBan;
            this.dienTich = dienTich;
        }

        public virtual void Nhap()
        {
            Console.WriteLine("Nhập địa điểm: ");
            diaDiem = Console.ReadLine();
            Console.WriteLine("Nhập giá bán (VND): ");
            giaBan = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập diện tích (m^2): ");
            dienTich = double.Parse(Console.ReadLine());

        }
        public virtual void Xuat()
        {
            Console.WriteLine(
                $"Địa điểm: {diaDiem} \n" +
                $"Giá bán: {giaBan} \n" +
                $"Diện tích: {dienTich} \n"
                );
        }

    }
}
