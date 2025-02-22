using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konsol_öğrenci_uygulaması
{
    public class Öğrenci
    {
        private int ögrno;
        private string isim;
        private int vize1;
        private int vize2;
        private int final;
        private string okulİsmi;

        public Öğrenci(int _ögrno, string _isim, int _vize1, int _vize2, int _final, string _okulİsmi)
        {
            ögrno = _ögrno;
            isim = _isim;
            vize1 = _vize1;
            vize2 = _vize2;
            final = _final;
            okulİsmi = _okulİsmi;
        }
        public void ogrenciBilgileriniGöster()
        {
            Console.WriteLine("Öğrenci numarası : "+ögrno);
            Console.WriteLine("Öğrenci İsmi : "+isim);
            Console.WriteLine("Öğrenci vize1 : "+vize1);
            Console.WriteLine("Öğrenci vize2 : "+vize2);
            Console.WriteLine("Öğrenci final : "+final);
            Console.WriteLine("Öğrencinin okul ismi : "+okulİsmi);
        }
        public double ogrencİNotubul()
        {
            double ortalama = vize1 * 0.2 + vize2 * 0.2 + final * 0.6;
            return ortalama;
        }
        public void okulGetir()
        {
            Console.WriteLine("Öğrencinin okul ismi : "+okulİsmi);
        }
    }
}
