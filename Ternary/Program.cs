using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ternary operatör: Koşul ? Doğruysa : Yanlışsa
            Console.WriteLine("Bir sayı girin:");
            int sayi = Convert.ToInt32(Console.ReadLine());
            string sonuc = sayi % 2 == 0 ? "Çift" : "Tek";
            Console.WriteLine($"Girdiğiniz sayı {sonuc}");

            //öğrenci ortalaması 50 ve üzerinde ise "Geçti" değilse "Kaldı" yazsın
            double ortalama= 75.5;
            if (ortalama>=50)
                Console.WriteLine("Geçti");
            else
                Console.WriteLine("Kaldı");

            //odev sıfır ise ödev vermedi, değilse verdi
            //ödev verenlerin ortalamsı 10 puan artırılacak, vermeyenlerin ortalaması 10 puan düşürülecek
            double odev = 0;
            if (odev==0)
            {
                ortalama -= 10;
            }
            else
            {
                ortalama += 10;
            }
            ortalama = (odev == 0) ? ortalama - 10 : ortalama + 10;

            double satisDegeri = 1200;
            double indirim = 0;
            if (satisDegeri > 1000)
                indirim = 100;
            else
                indirim = 50;
            //ternary yöntemi ile yapacak olursak
            indirim = (satisDegeri > 1000) ? 100 : 50;

        }
    }
}
