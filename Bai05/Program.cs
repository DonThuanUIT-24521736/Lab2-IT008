using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8; 

            cdsGiaoDich ctyDaiPhu = new cdsGiaoDich();

            Console.WriteLine("Mời nhập vào các giao dịch của công ty Đại Phú: "); 
            ctyDaiPhu.NhapdsGiaoDich();

            Console.WriteLine("Các giao dịch của công ty Đại Phú: ");
            ctyDaiPhu.XuatdsGiaoDich();

            Console.WriteLine("Tổng giá bán của từng giao dịch của công ty Đại Phú: ");
            ctyDaiPhu.TongGiaBan();

            ctyDaiPhu.LocGiaoDich();

            Console.WriteLine("Mời bạn nhập những thông tin để tìm kiếm giao dịch: ");
            ctyDaiPhu.TiemKiem(); 
        }
    }
}
