using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics.Eventing.Reader;

namespace Bai02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;


            Console.WriteLine("Enter the folder path you want to view: ");
            string path = Console.ReadLine();
            while (!Directory.Exists(path))
            {
                Console.WriteLine("The path does not exist!");
                Console.WriteLine("Please enter the correct path");
                path = Console.ReadLine();
            }

            
            Console.WriteLine($"\n \n Directory of {path}");

            string[] dirs = Directory.GetDirectories(path);
            foreach (string dir in dirs)
            {
                DirectoryInfo infoD = new DirectoryInfo(dir);
                Console.WriteLine($"{infoD.CreationTime:dd/MM/yyyy  hh:mm tt}     <DIR>     {infoD.Name}");
            }

            Console.WriteLine($"\t\t {dirs.Length} Dir(s)"); 
            string[] files = Directory.GetFiles(path);
            long totalSize = 0;
            foreach (string file in files)
            {
                FileInfo infoF = new FileInfo(file);
                totalSize += infoF.Length;
                Console.WriteLine($"{infoF.CreationTime:dd/MM/yy hh:mm tt} {infoF.Length,15:N0} {infoF.Name}"); 
            }

            Console.WriteLine("Summary:"); 
            Console.WriteLine($"\t\t {files.Length} file(s)   {totalSize:N0} bytes"); 
           
        }
    }
}
