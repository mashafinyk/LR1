using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class UserAddress : Entity
    {
        public string City { get; private set; } = string.Empty;

        public string Street { get; private set; } = string.Empty;

        public string BuildingNumber { get; private set; } = string.Empty;

        public int UserId { get; private set; }

        public User? User { get; private set; }

        private UserAddress()
        {
        }

        public UserAddress(string city, string street, string buildingNumber, int userId)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
            UserId = userId;
        }
    }
}
