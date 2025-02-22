using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login_uygulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //login uygulaması
            //kullanıcı adı ve şifre başarılı girilirse başarılı giriş yapılacak
            //yanlış girilirse hata verip 3 hak verecek kullanıcı yanlış girdikçe döngü devam edecek
            {
                int hak_sayi = 3;
                {while (true)
                    {
                        Console.WriteLine("kullanıcı adı : ");
                        string kullanıcı_ad = Console.ReadLine();
                        Console.WriteLine("şifre : ");
                        string sifre = Console.ReadLine();
                        if (kullanıcı_ad == "furkan" && sifre == "12345")
                        {
                            Console.WriteLine("giriş başarılıdır.");
                            Console.ReadLine();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("kullanıcı adı veya şifre yanlış....");
                            if (hak_sayi > 0)
                            {
                                hak_sayi -= 1;
                            }
                            else if(hak_sayi == 0)
                            {
                                Console.WriteLine("kullanım hakkınız dolmuştur..");
                                Console.ReadLine();
                                break;
                            }
                        }
                        Console.ReadLine();
                    }

                    




                }
            }

        }
    }
}
