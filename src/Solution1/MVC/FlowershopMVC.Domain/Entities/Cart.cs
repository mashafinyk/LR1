using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class Cart : Entity, IAggregateRoot
    {
        public DateTime CreationDate { get; private set; }

        public string Status { get; private set; } = string.Empty;

        public int UserId { get; private set; }

        public User? User { get; private set; }

        private Cart()
        {
        }

        public Cart(DateTime creationDate, string status, int userId)
        {
            CreationDate = creationDate;
            Status = status;
            UserId = userId;
        }
    }
}
