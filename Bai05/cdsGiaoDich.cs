using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    internal class cdsGiaoDich
    {
        private List<cGiaoDich> ds = new List<cGiaoDich>(); 

        public void NhapdsGiaoDich()
        {
            int select;
            do
            {
                Console.WriteLine("Giao dịch mà bạn muốn nhập? : ");
                Console.WriteLine("1. Nhập khu đất ");
                Console.WriteLine("2. Nhập nhà phố ");
                Console.WriteLine("3. Nhập chung cư ");
                Console.WriteLine("0. Thoát, không nhập nữa!");
                Console.WriteLine("Mời bạn chọn: ");
                select = int.Parse(Console.ReadLine());

                cGiaoDich gd = null;

                switch (select)
                {
                    case 1: gd = new cKhuDat(); break;
                    case 2: gd = new cNhaPho(); break;
                    case 3: gd = new cChungCu(); break;
                }

                if (gd != null)
                {
                    gd.Nhap();
                    ds.Add(gd);
                }

            } while (select != 0); 

        }

        public void XuatdsGiaoDich()
        {
            foreach(var gd in ds)
            {
                gd.Xuat(); 
            }
        }

        public void TongGiaBan()
        {
            double tongKhuDat = ds.OfType<cKhuDat>().Sum(x => x.giaBan);
            double tongNhaPho = ds.OfType<cNhaPho>().Sum(x => x.giaBan);
            double tongChungCu = ds.OfType<cChungCu>().Sum(x => x.giaBan);

            Console.WriteLine($"\n Tổng giá bán Khu Đất : {tongKhuDat} VND");
            Console.WriteLine($"Tổng giá bán Nhà Phố: {tongNhaPho} VND");
            Console.WriteLine($"Tổng giá bán Chung Cư: {tongChungCu}  VND"); 

        }
        public void LocGiaoDich()
        {
            bool check = false;  
            Console.WriteLine("\n => Kết quả lọc khu đất có diện tích > 100m2 hoặc là nhà phố mà có diện tích >60m2 và năm xây dựng >= 2019");
            foreach (var gd in ds)
            {
                if ((gd is cKhuDat && gd.dienTich > 100) ||
                    (gd is cNhaPho np && gd.dienTich > 60 && np.namXayDung >= 2019))
                {
                    check = true; 
                    gd.Xuat();
                }
            }
            if (check == false) Console.WriteLine("Không có kết quả giao dịch phù hợp !"); 
        }

        public void TiemKiem()
        {
            Console.WriteLine("\n Nhập địa điểm cần tìm: ");
            string DiaDiem = Console.ReadLine();
            Console.WriteLine("Nhập giá bán tối đa: ");
            double giaMax = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập diện tích tối thiểu: ");
            double dtMin = double.Parse(Console.ReadLine());

            var ketQua = ds.Where(gd =>
            (gd is cNhaPho || gd is cChungCu) &&
            gd.diaDiem.ToLower().Contains(DiaDiem.ToLower()) &&
            gd.giaBan <= giaMax && gd.dienTich >= dtMin
            );

            Console.WriteLine($"\n KẾT QUẢ TÌM KIẾM: ");
            if (!ketQua.Any())
                Console.WriteLine("Không có kết quả phù hợp !");
            else
            {
                foreach (var g in ketQua)
                    g.Xuat(); 
            }
        }
    }
}
