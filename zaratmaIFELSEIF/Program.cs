using System;

namespace zaratmaIFELSEIF
{
    internal class Program
    {
        void zaratmaV1()
        {
            //rastgele 3 zar atılacak.
            //zarların toplamı 14 dan büyükse "Kazandınız" değilse "Kaybettiniz" yazsın.
            //Random metodu rastgele sayı üretmeye yarar. Random sınıfından bir nesne oluşturup, bu nesnenin Next metodunu kullanarak rastgele sayılar üretebiliriz.
            int sayac = 0;
            Random rnd = new Random();
        basadon:
            int z1 = rnd.Next(1, 7); // 1 ile 6 arasında rastgele bir sayı üretir
            int z2 = rnd.Next(1, 7);
            int z3 = rnd.Next(1, 7);

            if (sayac == 3) goto son;
            sayac++;
            int toplam = z1 + z2 + z3;
            Console.WriteLine($"Atılan zarlar:\n {z1}\t{z2}\t{z3}\t={toplam}");

            if (toplam >= 14)
                Console.WriteLine("Kazandınız");
            else
                Console.WriteLine("Kaybettiniz");

            if (toplam < 14)
                goto basadon;
            else
                Console.WriteLine($"{sayac}. denemeden sonra 14 puanın üzerine çıktınız");
            son:
            Console.WriteLine("3 deneme hakkınız bitiği için program sonlandı...");
        }

        static void Main(string[] args)
        {
            int sayac = 0;  Random rnd = new Random()       basadon:
            int z1 = rnd.Next(1, 7); // 1 ile 6 arasında rastgele bir sayı üretir
            int z2 = rnd.Next(1, 7);              int z3 = rnd.Next(1, 7);
            sayac++;               int toplam = z1 + z2 + z3;
            Console.WriteLine($"Atılan zarlar:\n {z1}\t{z2}\t{z3}\t={toplam}");
            if (z1 == z2 && z2 == z3)
            {
                toplam += 10; // Eğer üç zar da eşitse toplam puana 10 ekleyelim
                Console.WriteLine("Üçlü atma gerçekleşti. Bu yüzden +10 puan kazandınız");
            }
            else if (z1 == z2 || z1 == z3 || z2 == z3)
            {
                toplam += 5; // Eğer zarlar arasında eşit olan varsa toplam puana 5 ekleyelim
                Console.WriteLine("Çift atma gerçekleşti. Bu yüzden +5 puan kazandınız");
            }
            if (toplam >= 14)
                Console.WriteLine("Kazandınız");
            else
                Console.WriteLine("Kaybettiniz");

            if(toplam<14)
                goto basadon;
            else
            Console.WriteLine($"{sayac}. denemeden sonra 14 puanın üzerine çıktınız");
            

        }
    }
}
