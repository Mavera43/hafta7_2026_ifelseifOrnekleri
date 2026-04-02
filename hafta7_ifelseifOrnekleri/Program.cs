using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace hafta7_ifelseifOrnekleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
       
      basadon:       Console.Clear();
            Console.WriteLine("Kilonuzu Girin:");
            double kilo = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Boyunuzu Girin:");
            double boy = Convert.ToDouble(Console.ReadLine());
            //vki = kilo / Math.Pow(boy, 2);
            double vki = kilo / (boy * boy);
            Console.WriteLine($"Vücut kitle indexiniz:{vki}");
            if (vki <18 )
                Console.WriteLine($"VKI : {vki}\tAşırı zayıf");
            else if (vki <25 )
                Console.WriteLine($"VKI : {vki}\tNormal");
            else if (vki <30)
                Console.WriteLine($"VKI : {vki}\tKilolu");
            else if (vki <35)
                Console.WriteLine($"VKI : {vki}\tObez");
            else
                Console.WriteLine($"VKI : {vki}\tCiddi Obez");
            Console.WriteLine("Devam etmek için E yada e  tuşuna basın....");
                string devam = Console.ReadLine();
            if (devam == "E" || devam == "e")
                goto basadon;
            else
                Console.WriteLine("Program Sonlandırıldı...");




        }
    }
}
