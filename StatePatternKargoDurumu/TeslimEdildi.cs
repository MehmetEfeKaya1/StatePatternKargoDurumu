using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternKargoDurumu
{
    public class TeslimEdildi : IKargoDurum
    {
        public void SiparişiKontrolEt(KargoSipariş sipariş)
        {
            Console.WriteLine("Kargo teslim edildi, süreç tamamlandı.");
        }
    }
}
