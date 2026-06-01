using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class TypeOfFlower : Entity
    {
        public string Name { get; private set; } = string.Empty;

        public string Colour { get; private set; } = string.Empty;

        public double Height { get; private set; }

        public decimal Price { get; private set; }

        public ICollection<BouquetAndFlower> BouquetAndFlowers { get; private set; } = new List<BouquetAndFlower>();

        private TypeOfFlower()
        {
        }

        public TypeOfFlower(string name, string colour, double height, decimal price)
        {
            Name = name;
            Colour = colour;
            Height = height;
            Price = price;
        }
    }
}
