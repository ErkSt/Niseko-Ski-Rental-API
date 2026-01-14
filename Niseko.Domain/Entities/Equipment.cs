using Niseko.Domain.Common;
using Niseko.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Domain.Entities
{
    public class Equipment
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } // Ej: "Burton Process 155"
        public EquipmentType Type { get; private set; }
        public Money DailyPrice { get; private set; } // Usando el Value Object

        // Optimistic Concurrency (para la Fase 5)
        public byte[] RowVersion { get; private set; }

        // Constructor privado para EF Core y Factory Methods
        private Equipment() { }

        public Equipment(string name, EquipmentType type, Money dailyPrice)
        {
            Id = Guid.NewGuid();
            Name = name;
            Type = type;
            DailyPrice = dailyPrice;
        }

        // Comportamiento, no solo datos
        public void UpdatePrice(Money newPrice)
        {
            if (newPrice.Amount < 0)
                throw new ArgumentException("El precio no puede ser negativo");

            DailyPrice = newPrice;
        }
    }


}
