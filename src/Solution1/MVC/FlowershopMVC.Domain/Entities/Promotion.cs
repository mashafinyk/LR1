using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class Promotion : Entity
    {
        public string Name { get; private set; } = string.Empty;

        public DateTime StartDate { get; private set; }

        public DateTime EndDate { get; private set; }

        public decimal Discount { get; private set; }

        public ICollection<Bouquet> Bouquets { get; private set; } = new List<Bouquet>();

        private Promotion()
        {
        }

        public Promotion(string name, DateTime startDate, DateTime endDate, decimal discount)
        {
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
            Discount = discount;
        }
    }
}
