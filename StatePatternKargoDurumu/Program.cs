using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternKargoDurumu
{
    internal class Program
    {
        static void Main(string[] args)
        {

            KargoSipariş sipariş = new KargoSipariş();
            sipariş.SiparisKontrolEt();
            
            sipariş.SiparisKontrolEt();
            
            sipariş.SiparisKontrolEt();

            sipariş.SiparisKontrolEt();

            Console.ReadLine();


        }
    }
}
