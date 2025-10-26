using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternKargoDurumu
{
    public class Hazırlanıyor : IKargoDurum
    {
        public void SiparişiKontrolEt(KargoSipariş sipariş)
        {
            Console.WriteLine("Kargo hazırlanıyor, paketleme işlemleri devam ediyor.");
            sipariş.SetDurum(new KargoyaVerildi());
        }
    }
}
