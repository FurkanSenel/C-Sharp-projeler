using System.Xml.Schema;

namespace Konsol_hesap_makinesi_uygulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("HESAP MAKİNESİ");
            double firstnum, secondnum, result = 0;
            string mathop;
            Console.Write("Sayı 1: ");
            firstnum = Convert.ToDouble(Console.ReadLine());
            Console.Write("Sayı 2: ");
            secondnum = Convert.ToDouble(Console.ReadLine());
            Console.Write("işlem: ");
            mathop = Console.ReadLine();
            if(mathop != string.Empty)//empty boş dizeyi temsil eder./
            {
                switch(mathop)
                {
                    case "+":
                        result = firstnum + secondnum;
                        Console.WriteLine("Toplamı: {0}",result);
                        break;
                    case "-":
                        result = firstnum - secondnum;
                        Console.WriteLine("Çıkarma: {0}",result);
                        break;
                    case "*":
                        result = firstnum * secondnum;
                        Console.WriteLine("Çarpımı: {0}",result);
                        break;
                        case "/":
                        result = firstnum / secondnum;
                        Console.WriteLine("Bölümü: {0}",result);
                        break;
                    default:
                        break;
                }
            }
            else
            {
                Console.WriteLine("İşlem Yapılamadı.");
            }
            Console.ReadLine();
        }
    }
}
