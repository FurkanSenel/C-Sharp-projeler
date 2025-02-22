using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM_uygulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ATM uygulaması
            //ATM uygulamasına şifre ile doğru giriş yapılırsa istenilen işlem yapılacak
            //yanlış şifre girilirse giriş yapılamayacak ve işlem de yapılamayacak
            //şifre yanlışsa 3 hak verilir hak biterse hesap kitlenir ve bir daha giriş yapılamaz.
            //1-BAKİYE GÖRÜNTÜLEME
            //2-PARA ÇEKME
            //3-PARA YATIRMA
            //4-MAKBUZ ALMA
            //5-HESAPTAN ÇIKIŞ YAPMA
            {
                double bakiye = 14500;
                double hak_sayi = 3;
                Console.WriteLine("HOŞGELDİNİZ...");
                Console.WriteLine();
                Console.Write("ŞİFRE GİRİN : ");
                {
                    while (true)
                    {
                        string sifre = Console.ReadLine();
                        if (sifre == "7892")
                        {
                            Console.WriteLine();
                            Console.WriteLine("GİRİŞ YAPILDI...");
                            Console.WriteLine();
                            Console.Write("İŞLEMİ SEÇİN : ");

                            string secim = Console.ReadLine();

                            while (true)
                            {
                                if (secim == "1")
                                {
                                    Console.WriteLine("MEVCUT BAKİYE : " + bakiye + " TL");
                                    Console.ReadLine();
                                    Console.Write("YAPMAK İSTEDİĞİNİZ BAŞKA İŞLEM : ");
                                    secim = Console.ReadLine();
                                }
                                else if (secim == "2")
                                {
                                    Console.WriteLine("ÇEKİLECEK PARA TUTARI : ");
                                    double cekilecek_para = Convert.ToDouble(Console.ReadLine());
                                    if (bakiye >= cekilecek_para)
                                    {
                                        Console.WriteLine("ÇEKİLEN PARA TUTARI : " + cekilecek_para + " TL");
                                        double yeni_para = bakiye - cekilecek_para;
                                        Console.WriteLine("KALAN BAKİYE : " + yeni_para + " TL");
                                        Console.ReadLine();
                                        Console.Write("YAPMAK İSTEDİĞİNİZ BAŞKA İŞLEM : ");
                                        secim = Console.ReadLine();
                                    }
                                    else
                                    {
                                        Console.WriteLine("BAKİYEDEN FAZLA PARA ÇEKİLEMEZ....");
                                        Console.ReadLine();
                                        Console.Write("YAPMAK İSTEDİĞİNİZ BAŞKA İŞLEM : ");
                                        secim = Console.ReadLine();
                                    }
                                }
                                else if (secim == "3")
                                {
                                    Console.WriteLine("YATIRILACAK PARA TUTARI : ");
                                    double yatirilacak_para = Convert.ToDouble(Console.ReadLine());
                                    Console.WriteLine("YATIRILAN PARA TUTARI : " + yatirilacak_para + " TL");
                                    double yeni_para2 = bakiye + yatirilacak_para;
                                    Console.WriteLine("MEVCUT BAKİYE : " + yeni_para2 + " TL");
                                    Console.ReadLine();
                                    Console.Write("YAPMAK İSTEDİĞİNİZ BAŞKA İŞLEM : ");
                                    secim = Console.ReadLine();
                                }
                                else if (secim == "4")
                                {
                                    Console.WriteLine("MAKBUZ İSTİYOR MUSUNUZ ? ");
                                    string makbuz = Console.ReadLine();
                                    if (makbuz == "1")
                                    {
                                        Console.WriteLine("İŞLEM MAKBUZU VERİLİYOR...");
                                        Console.ReadLine();
                                        Console.WriteLine("YAPMAK İSTEDİĞİNİZ BAŞKA İŞLEM : ");
                                        secim = Console.ReadLine();
                                    }
                                    else if (makbuz == "2")
                                    {
                                        Console.WriteLine("İSTEĞİNİZ ÜZERİNE MAKBUZ İPTAL EDİLMİŞTİR...");
                                        Console.ReadLine();
                                        Console.WriteLine("YAPMAK İSTEDİĞİNİZ BAŞKA İŞLEM : ");
                                        secim = Console.ReadLine();
                                    }
                                    else
                                    {
                                        Console.WriteLine("LÜTFEN GEÇERLİ BİR İŞLEM YAPIN...");
                                        Console.ReadLine();
                                        Console.Write("YAPMAK İSTEDİĞİNİZ BAŞKA İŞLEM : ");
                                        secim = Console.ReadLine();
                                    }
                                }
                                else if (secim == "5")
                                {
                                    Console.Clear();
                                    Console.WriteLine("ÇIKIŞ YAPILIYOR...");
                                    Console.ReadLine();
                                    Console.Clear();
                                    Console.WriteLine("ÇIKIŞ YAPILDI...");
                                    Console.ReadLine();
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("LÜTFEN GEÇERLİ BİR İŞLEM YAPIN...");
                                    Console.ReadLine();
                                    Console.Write("YAPMAK İSTEDİĞİNİZ BAŞKA İŞLEM : ");
                                    secim = Console.ReadLine();
                                }
                            }
                            break;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("ŞİFRE YANLIŞ TEKRAR DENEYİN...");
                            Console.Write("ŞİFRE : ");
                            if (hak_sayi > 0)
                            {
                                hak_sayi -= 1;
                            }
                            else if (hak_sayi == 0)
                            {
                                Console.Clear();
                                Console.WriteLine();
                                Console.WriteLine("ŞİFRE YANLIŞ KULLANIM HAKKINIZ DOLMUŞTUR...");
                                Console.ReadLine();
                                break;
                            }
                        }
                    }


                }
                
            }
        }
    }
}
