using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternKargoDurumu
{
    public class KargoSipariş
    {
        private IKargoDurum kargoDurum;

        public KargoSipariş()
        {
            kargoDurum = new SiparişAlındı();
        }

        public void SetDurum(IKargoDurum durum)
        {
            this.kargoDurum=durum;
        }
        public void SiparisKontrolEt()
        {
            kargoDurum.SiparişiKontrolEt(this);
        }
    }
}
