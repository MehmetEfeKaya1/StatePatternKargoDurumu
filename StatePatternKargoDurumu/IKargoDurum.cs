using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatePatternKargoDurumu
{
    public interface IKargoDurum
    {
        void SiparişiKontrolEt(KargoSipariş sipariş);
    }
}
