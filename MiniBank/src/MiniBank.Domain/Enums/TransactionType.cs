using System;
using System.Collections.Generic;
using System.Text;

namespace MiniBank.Domain.Enums
{
    internal enum TransactionType
    {
        depot,
        retrait,
        virement_reçu,
        virement_envoyé

    }
}
