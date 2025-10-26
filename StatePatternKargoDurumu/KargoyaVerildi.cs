using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternKargoDurumu
{
    public class KargoyaVerildi : IKargoDurum
    {
        public void SiparişiKontrolEt(KargoSipariş sipariş)
        {
            Console.WriteLine("Sipariş kargoya verildi");
            sipariş.SetDurum(new TeslimEdildi());
        }
    }
}
