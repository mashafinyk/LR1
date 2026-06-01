using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class BouquetAndFlower : Entity
    {
        public int FlowerId { get; private set; }

        public TypeOfFlower? Flower { get; private set; }

        public int BouquetId { get; private set; }

        public Bouquet? Bouquet { get; private set; }

        private BouquetAndFlower()
        {
        }

        public BouquetAndFlower(int flowerId, int bouquetId)
        {
            FlowerId = flowerId;
            BouquetId = bouquetId;
        }
    }
}