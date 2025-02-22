namespace Konsol_öğrenci_uygulaması
{
    class Program
    {
        static void Main(string[] args)
        {
            //Öğrenci uygulaması (private ve yapıcı metot ile)
            //öğrenci seçimine göre
            //1-Öğrenci bilgileri
            //2-Öğrencinin ortalaması
            //3-Öğrencinin okulu
            //4-Çıkış yap
            {
                bool kontrol = true;
                Öğrenci ogrenci1 = new Öğrenci(20, "furkan", 50, 40, 73, "Cü üniversitesi");
                Console.WriteLine("Uygulamaya hoşgeldiniz.. Yapmak istediğiniz işlemi seçin..");
                
                
                while(kontrol)
                {
                    islemGöster();
                    string secim = Console.ReadLine();
                    switch (secim)
                    {
                        case "1":
                            ogrenci1.ogrenciBilgileriniGöster();
                            break;
                            
                            case "2":
                            double ogrenciOrtalama = ogrenci1.ogrencİNotubul();
                            Console.WriteLine("Öğrencinin ortalaması : "+ogrenciOrtalama);
                            break;
                            case "3":
                            ogrenci1.okulGetir();
                            break;
                        case "4":
                            kontrol = false;
                            break;
                    }
                }
            }
            static void islemGöster()
            {
                Console.WriteLine("1 - Öğrenci Bilgileri Göster.");
                Console.WriteLine("2 - Öğrenci Ortalamasını Göster.");
                Console.WriteLine("3 - Öğrenci Okulunu Göster.");
                Console.WriteLine("4 - Çıkış yap.");
            }
        }
    }
}
