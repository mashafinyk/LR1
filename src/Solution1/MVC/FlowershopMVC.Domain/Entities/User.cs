using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowershopMVC.Domain.Entities
{
    public class User : Entity, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string PhoneNumber { get; private set; } = string.Empty;

        public string Login { get; private set; } = string.Empty;

        public string Password { get; private set; } = string.Empty;

        public ICollection<UserAddress> UserAddresses { get; private set; } = new List<UserAddress>();

        public ICollection<Order> Orders { get; private set; } = new List<Order>();

        public ICollection<Cart> Carts { get; private set; } = new List<Cart>();

        private User()
        {
        }

        public User(string name, string email, string phoneNumber, string login, string password)
        {
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            Login = login;
            Password = password;
        }
    }
}
