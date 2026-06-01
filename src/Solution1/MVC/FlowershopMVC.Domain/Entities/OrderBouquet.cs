using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class OrderBouquet : Entity
    {
        public int OrderId { get; private set; }

        public Order? Order { get; private set; }

        public int BouquetId { get; private set; }

        public Bouquet? Bouquet { get; private set; }

        public int PackageId { get; private set; }

        public Package? Package { get; private set; }

        private OrderBouquet()
        {
        }

        public OrderBouquet(int orderId, int bouquetId, int packageId)
        {
            OrderId = orderId;
            BouquetId = bouquetId;
            PackageId = packageId;
        }
    }
}
