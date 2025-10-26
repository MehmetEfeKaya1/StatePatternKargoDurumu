using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternKargoDurumu
{
    public class SiparişAlındı : IKargoDurum
    {
        public void SiparişiKontrolEt(KargoSipariş sipariş)
        {
            Console.WriteLine("Sipariş alındı, hazırlık aşamasına geçiliyor.");
            sipariş.SetDurum(new Hazırlanıyor());
        }
    }
}
