using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Domain.Common
{
    public record Money(decimal Amount, string Currency)
    {
        public static Money Zero() => new(0, "USD");
        public static Money FromDecimal(decimal amount, string currency) => new(amount, currency);
    }
}
