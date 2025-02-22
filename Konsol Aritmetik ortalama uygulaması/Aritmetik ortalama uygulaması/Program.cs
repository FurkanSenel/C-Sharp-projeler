using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aritmetik_ortalama_uygulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //0'dan başlayıp girilen sayıya kadar olan sayıların toplanıp girilen sayıya bölünüp ortalama 50'den büyükse
            //50'den büyüktür yazdıran 50'den küçükse 50'den küçüktür yazdıran program.
            {
                Console.WriteLine("girilen sayı : ");
                int sayi = Convert.ToInt32(Console.ReadLine());
                int sayac = 0;
                for(int i = 0; i < sayi; i++)
                {
                   sayac += i;
                }
                double ortalama = sayac / sayi;
                if(ortalama > 50)
                {
                    Console.WriteLine("Ortalama 50'den büyüktür.");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Ortalama 50'den küçüktür.");
                    Console.ReadLine();
                }
            }
        }
    }
}
