namespace Konsol_hesap_makinesi
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("HESAP MAKİNESİ");
            Console.WriteLine("İLK SAYI : ");
            double ilk_sayi = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("--------------------------");
            Console.WriteLine("1-TOPLAMA");
            Console.WriteLine("2-ÇIKARMA");
            Console.WriteLine("3-ÇARPMA");
            Console.WriteLine("4-BÖLME");
            Console.WriteLine("5-KAREKÖKLERİN TOPLAMI");
            Console.WriteLine("6-KAREKÖKLERİN ÇIKARIMI");
            Console.WriteLine("7-KAREKÖKLERİN ÇARPIMI");
            Console.WriteLine("8-KAREKÖKLERİN BÖLÜMÜ");
            Console.WriteLine("9-SAYILARIN KAREKÖKÜ");
            Console.WriteLine("--------------------------");
            Console.WriteLine("İŞLEMİ SEÇİN : ");
            string secim = Console.ReadLine();
            Console.WriteLine("İKİNCİ SAYI : ");
            double ikinci_sayi = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("---------------------------");
            if (secim == "1")
            {
                double toplama = ilk_sayi + ikinci_sayi;
                Console.WriteLine("SONUÇ : "+toplama);
                Console.ReadLine();
            }
            else if(secim == "2")
            {
                double cikarma = ilk_sayi - ikinci_sayi;
                Console.WriteLine("SONUÇ : " + cikarma);
                Console.ReadLine();
            }
            else if(secim == "3")
            {
                double carpma = ilk_sayi * ikinci_sayi;
                Console.WriteLine("SONUÇ : "+carpma);
                Console.ReadLine();
            }
            else if(secim == "4")
            {
                double bolme = ilk_sayi / ikinci_sayi;
                Console.WriteLine("SONUÇ : "+bolme);
                Console.ReadLine();
            }
            else if(secim == "5")
            {
                double karekok_toplam = Math.Sqrt(ilk_sayi) + Math.Sqrt(ikinci_sayi);
                Console.WriteLine("SONUÇ : "+karekok_toplam);
                Console.ReadLine();
            }
            else if(secim == "6")
            {
                double karekok_cikarma = Math.Sqrt(ilk_sayi) - Math.Sqrt(ikinci_sayi);
                Console.WriteLine("SONUÇ : "+karekok_cikarma);
                Console.ReadLine();
            }
            else if(secim == "7")
            {
                double karekok_carpim = Math.Sqrt(ilk_sayi) * Math.Sqrt(ikinci_sayi);
                Console.WriteLine("SONUÇ : "+karekok_carpim);
                Console.ReadLine();
            }
            else if(secim == "8")
            {
                double karekok_bolme = Math.Sqrt(ilk_sayi) / Math.Sqrt(ikinci_sayi);
                Console.WriteLine("SONUÇ : "+karekok_bolme);
                Console.ReadLine();
            }
            else if (secim == "9")
            {
                double karekok = Math.Sqrt(ilk_sayi);
                double karekok2 = Math.Sqrt(ikinci_sayi);
                Console.WriteLine("1.SONUÇ : " + karekok);
                Console.WriteLine("2.SONUÇ : " + karekok2);
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("TEKRAR DENEYİN");
                Console.ReadLine();
            }

        }



    }

}