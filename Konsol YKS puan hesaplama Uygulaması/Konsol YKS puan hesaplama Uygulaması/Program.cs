namespace Konsol_YKS_puan_hesaplama_Uygulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("YKS PUAN HESAPLAMA UYGULAMASI......");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("DİPLOMA NOTUNUZ: ");
            double diploma_not = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("TYT TÜRKÇE NOTU: ");
            double tyt_turkce = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("TYT MATEMATİK NOTU: ");
            double tyt_matematik = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("TYT SOSYAL NETİ: ");
            double tyt_sosyal = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("TYT FEN NETİ: ");
            double tyt_fen = Convert.ToDouble(Console.ReadLine());
            double tyt_turkce_puan = tyt_turkce * 3.3;
            double tyt_matematik_puan = tyt_matematik * 3.3;
            double tyt_sosyal_puan = tyt_sosyal * 3.4;
            double tyt_fen_puan = tyt_fen * 3.4;
            double diploma_puan = diploma_not * 0.6;
            double tyt_turkce_net2 = tyt_turkce * 1.32;
            double tyt_matematik_net2 = tyt_matematik * 1.32;
            double tyt_sosyal_net2 = tyt_sosyal * 1.36;
            double tyt_fen_net2 = tyt_fen * 1.36;
            double tyt_puan2 = tyt_fen_net2 + tyt_matematik_net2 + tyt_sosyal_net2
                + tyt_turkce_net2;
            double tyt_puan = tyt_fen_puan + tyt_matematik_puan + tyt_turkce_puan + tyt_sosyal_puan + 
              diploma_puan + 40;
            Console.WriteLine("TYT PUANI : "+tyt_puan);
            Console.ReadLine();
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine("AYT MATEMATİK NETİ: ");
            double ayt_matematik = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("AYT EDEBİYAT NETİ: ");
            double ayt_edebiyat = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("AYT SOSYAL NETİ: ");
            double ayt_sosyal = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("AYT FEN NETİ: ");
            double ayt_fen = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("-------------------------------------------------------");
            double ayt_matematik_hesap_sayisal = ayt_matematik * 3;
            double ayt_fen_hesap_sayisal = ayt_fen * 3;
            double ayt_edebiyat_puan_hesap = ayt_edebiyat * 3;
            double ayt_sosyal_puan_hesap = ayt_sosyal * 3;
            double ayt_puan_sayısal = tyt_puan2 + ayt_matematik_hesap_sayisal + ayt_fen_hesap_sayisal +
                diploma_puan + 40;
            double ayt_puan_esit_agirlik = tyt_puan2 + ayt_matematik_hesap_sayisal +
                ayt_edebiyat_puan_hesap + diploma_puan + 40;
            double ayt_puan_sozel = tyt_puan2 + ayt_sosyal_puan_hesap + ayt_edebiyat_puan_hesap +
                diploma_puan + 40;
            Console.WriteLine("AYT SAYISAL PUANI: "+ayt_puan_sayısal);
            Console.WriteLine("AYT EŞİT AĞIRLIK PUANI: "+ayt_puan_esit_agirlik);
            Console.WriteLine("AYT SÖZEL PUANI: "+ayt_puan_sozel);
            double yerlestirme_tyt = tyt_puan * 0.4;
            double yerlestirme_ayt_sayisal = ayt_puan_sayısal * 0.6;
            double yerlestirme_ayt_esit_agirlik = ayt_puan_esit_agirlik * 0.6;
            double yerlestirme_ayt_sozel = ayt_puan_esit_agirlik * 0.6;
            Console.WriteLine("--------------------------------------------------------");
            double yks_puan_sayisal = yerlestirme_tyt + yerlestirme_ayt_sayisal + diploma_puan;
            double yks_puan_esit_agirlik = yerlestirme_tyt + yerlestirme_ayt_esit_agirlik + diploma_puan;
            double yks_puan_sozel = yerlestirme_tyt + yerlestirme_ayt_sozel + diploma_puan;
            Console.WriteLine("YKS SAYISAL PUANI : "+yks_puan_sayisal);
            Console.WriteLine("YKS EŞİT AĞIRLIK PUANI: "+yks_puan_esit_agirlik);
            Console.WriteLine("YKS SÖZEL PUANI: "+yks_puan_sozel);
            Console.ReadLine();



        }
    }
}
