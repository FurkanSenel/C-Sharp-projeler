using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konsol_bilgi_kontrol_uygulaması
{
     public class Personel
    {
        private string TckimlikNo;
        public string TCKİMLİKNO
        {
            get
            {
                return TckimlikNo.Substring(0, 5)+"******";
            }
            set
            {
                bool kontrol = false;
                if (value.Length==11)
                {
                    for (int i = 0; i<value.Length; i++)
                    {
                        bool sayİM = char.IsNumber(value[i]);
                        if (sayİM)
                        {
                            //işlem yapmaya gerek yok
                        }
                        else
                        {
                            kontrol = true;
                            break;
                        }
                    }
                    if(kontrol)
                    {
                        Console.WriteLine("TC kimlik numarasında geçersiz karakter bulundu.");
                        Console.ReadLine();
                    }
                    else
                    {
                        TckimlikNo = value;
                    }
                    
                }
                else
                {
                    Console.WriteLine("Girilen TC kimlik numarası 11 karakterli değildir....");
                    Console.ReadLine();
                }
            }
        }
        
    }
}
