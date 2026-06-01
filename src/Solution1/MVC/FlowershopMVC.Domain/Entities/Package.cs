using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class Package : Entity
    {
        public string Kind { get; private set; } = string.Empty;

        public string Colour { get; private set; } = string.Empty;

        public decimal Price { get; private set; }

        public ICollection<OrderBouquet> OrderBouquets { get; private set; } = new List<OrderBouquet>();

        private Package()
        {
        }

        public Package(string kind, string colour, decimal price)
        {
            Kind = kind;
            Colour = colour;
            Price = price;
        }
    }
}
