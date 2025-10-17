using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai01
{
    internal class Program
    {
        static bool checkInput(int m, int y)
        {
            if (m < 1 || m > 12 || y < 0)
            {
                Console.WriteLine("Tháng năm bạn nhập không hợp lệ!");
                Console.WriteLine("Mời bạn nhập lại!");
                return false;
            }
            return true; 
        }
        static void createCalendar(int m, int y)
        {
            Console.WriteLine("<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3<3"); 
            Console.WriteLine($"<3<3<3 Lịch tháng {m:00} năm {y} E>E>E>");
            Console.WriteLine("|Sun |Mon |Tue |Wed |Thu |Fri |Sat |");

            DateTime firstDay = new DateTime(y, m, 1);
            int startDay = (int)firstDay.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(y, m);

            for(int i = 0; i < startDay; i++)
            {
                Console.Write("     "); 
            }
            Console.Write(" "); 
            for(int day = 1; day <= daysInMonth; day++)
            {
                if (day < 10)
                    Console.Write($"{day}    ");
                else
                    Console.Write($"{day}   "); 


                if((startDay + day) % 7 == 0)
                {
                    Console.WriteLine();
                    Console.Write(" "); 
                }
            }
        }
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            int m = 0;
            int y = 0; 
            while(true)
            {
                do
                {
                    Console.WriteLine("Mời bạn nhập vào tháng: ");
                    m = int.Parse(Console.ReadLine());
                    Console.WriteLine("Mời bạn nhập vào năm: ");
                    y = int.Parse(Console.ReadLine());
                }
                while (!checkInput(m, y));

                createCalendar(m, y);
                Console.ReadLine();

                Console.WriteLine("Bạn có muốn tiếp tục không?");
                char check = ' ';
                Console.WriteLine("Nhấn y -> Enter nếu muốn tiếp tục, nếu không thì nhấn chữ bất kỳ");
                check = char.Parse(Console.ReadLine());
                if (check != 'y') break; 
                
            }
        }
    }
}
