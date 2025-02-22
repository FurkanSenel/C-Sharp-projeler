namespace Otomobil_hız__süre_ve_mesafe_hesaplama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("YAPMAK İSTEDİĞİNİZ İŞLEMİ SEÇİN");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("1-OTOMOBİLİN HIZINI HESAPLAMA");
            Console.WriteLine("2-OTOMOBİLİN GİDECEĞİ SÜRE");
            Console.WriteLine("3-OTOMOBİLİN ALACAĞI YOL UZUNLUĞU");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("İŞLEM : ");
            string secim = Console.ReadLine();
            if(secim == "1")
            {
                Console.WriteLine("GİDİLEN MESAFE(KİLOMETRE,METRE) : ");
                double mesafe = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("GİDİLEN SÜRE(SAAT,DAKİKA): ");
                double zaman = Convert.ToDouble(Console.ReadLine());
                double sonuc_hiz = mesafe / zaman;
                Console.WriteLine("OTOMOBİLİN HIZI : " + sonuc_hiz);
                Console.ReadLine();
            }
            else if(secim == "2")
            {
                Console.WriteLine("GİDİLECEK MESAFE(KİLOMETRE,METRE) : ");
                double mesafe2 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("GİDİLEN HIZ(KM/H) : ");
                double hiz = Convert.ToDouble(Console.ReadLine());
                double sonuc_zaman = mesafe2 / hiz;
                Console.WriteLine("OTOMOBİLİN VARACAĞI SÜRE(SAAT,DAKİKA) : "+sonuc_zaman);
                Console.ReadLine();
            }
            else if(secim == "3")
            {
                Console.WriteLine("GİDİLEN HIZ(KM/H) : ");
                double hiz2 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("GİDİLEN SÜRE(SAAT,DAKİKA) : ");
                double zaman2 = Convert.ToDouble(Console.ReadLine());
                double sonuc_mesafe = hiz2 * zaman2;
                Console.WriteLine("OTOMOBİLİN GİTTİĞİ MESAFE(KİLOMETRE,METRE) : "+sonuc_mesafe+" KM");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("YENİDEN DENEYİN....");
                Console.ReadLine();
            }
        }
    }
}
