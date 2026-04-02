using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fordongusu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //for (int i = 4; i <= 40; i=i+5)
            //{
            //    Console.WriteLine($"{i}Merhaba Dünya...");
            //}

            //aşağıdaki döngü hiç çalışmaz...
            //int j = 40;
            //for (; j < 40; j++)
            //{
            //    Console.WriteLine($"{j}Merhaba Dünya...");
            //}

            //1den 100 e kadar olan sayıların toplamını ve ortalamasını ekrana yazdıran program 

            //double toplam=0, ortalama = 0;
            //for (int i = 1; i <= 100; i++)
            //{
            //    toplam += i;
            //}
            //ortalama = toplam / 100;
            //Console.WriteLine($"1 den 100 e kadar olan sayıların toplamı: {toplam}\nOrtalaması: {ortalama}");
            //

            //kullanıcıdan alınan sayıların toplamını ve ortalamsını bulan program. Kullanıcı 0 girdiğinde program sonlanacak ve o ana kadar girilen sayıların toplamı ve ortalaması ekrana yazdırılacak.
            // eksi girdiğinde toplama ve ortalamaya katılmayacak
            double toplam = 0, ortalama = 0;
            int sayi = 10;int sayac = 0;
            for (int i = 0; (i < 10 ); i++)
            {
                Console.WriteLine("Bir sayı girin (0 girdiğinizde program sonlanacak):");
                sayi = Convert.ToInt32(Console.ReadLine());
                if (sayi < 0)
                    continue;
                else if (sayi == 0)
                    break;
                toplam += sayi;
                sayac++;
            }
            ortalama = toplam / sayac;
            Console.WriteLine($"Girdiğiniz sayıların toplamı: {toplam}\nOrtalaması: {ortalama}");


        }
    }
}
