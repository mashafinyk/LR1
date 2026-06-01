using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class Order : Entity, IAggregateRoot
    {
        public DateTime Date { get; private set; }

        public string Status { get; private set; } = string.Empty;

        public decimal Price { get; private set; }

        public string DeliveryType { get; private set; } = string.Empty;

        public string PaymentType { get; private set; } = string.Empty;

        public int UserId { get; private set; }

        public User? User { get; private set; }

        public int ShopId { get; private set; }

        public Shop? Shop { get; private set; }

        public ICollection<OrderBouquet> OrderBouquets { get; private set; } = new List<OrderBouquet>();

        public ICollection<Payment> Payments { get; private set; } = new List<Payment>();

        public ICollection<Response> Responses { get; private set; } = new List<Response>();

        private Order()
        {
        }

        public Order(
            DateTime date,
            string status,
            decimal price,
            string deliveryType,
            string paymentType,
            int userId,
            int shopId)
        {
            Date = date;
            Status = status;
            Price = price;
            DeliveryType = deliveryType;
            PaymentType = paymentType;
            UserId = userId;
            ShopId = shopId;
        }
    }
}
