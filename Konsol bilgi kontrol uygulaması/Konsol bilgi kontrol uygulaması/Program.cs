namespace Konsol_bilgi_kontrol_uygulaması
{
     class Program
    {
        static void Main(string[] args)
        {
            //personel tc kimlik numarasını alıp belirli kontroller yapma
            //SET ŞARTLARI
            //1-TC KİMLİK NO 11 karakter olmalı
            //2-Tüm karakterler sayısal karakter olmalı
            //GET ŞARTI
            //TC KİMLİK NO ilk 5 karakter alınacak
            {
                Personel p1 = new Personel();
                Console.Write("TC KİMLİK NUMARASI : ");
                p1.TCKİMLİKNO = Console.ReadLine();
                Console.WriteLine("TC KİMLİK NUMARASI İLK 5 HANE : "+p1.TCKİMLİKNO);
            }
        }
    }
}
