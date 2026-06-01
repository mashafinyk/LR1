using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class Shop : Entity, IAggregateRoot
    {
        public string Address { get; private set; } = string.Empty;

        public string PhoneNumber { get; private set; } = string.Empty;

        public string WorkingHours { get; private set; } = string.Empty;

        public ICollection<Order> Orders { get; private set; } = new List<Order>();

        public ICollection<Delivery> Deliveries { get; private set; } = new List<Delivery>();

        private Shop()
        {
        }

        public Shop(string address, string phoneNumber, string workingHours)
        {
            Address = address;
            PhoneNumber = phoneNumber;
            WorkingHours = workingHours;
        }
    }
}
