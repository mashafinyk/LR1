using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class Payment : Entity
    {
        public string PaymentType { get; private set; } = string.Empty;

        public string Status { get; private set; } = string.Empty;

        public decimal Amount { get; private set; }

        public int OrderId { get; private set; }

        public Order? Order { get; private set; }

        private Payment()
        {
        }

        public Payment(string paymentType, string status, decimal amount, int orderId)
        {
            PaymentType = paymentType;
            Status = status;
            Amount = amount;
            OrderId = orderId;
        }
    }
}
