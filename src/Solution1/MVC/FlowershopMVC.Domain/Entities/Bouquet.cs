using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class Bouquet : Entity, IAggregateRoot
    {
        public decimal Price { get; private set; }

        public double Height { get; private set; }

        public string Kind { get; private set; } = string.Empty;

        public int? PromotionId { get; private set; }

        public Promotion? Promotion { get; private set; }

        public ICollection<OrderBouquet> OrderBouquets { get; private set; } = new List<OrderBouquet>();

        public ICollection<BouquetAndFlower> BouquetAndFlowers { get; private set; } = new List<BouquetAndFlower>();

        private Bouquet()
        {
        }

        public Bouquet(decimal price, double height, string kind)
        {
            Price = price;
            Height = height;
            Kind = kind;
        }
    }
}