using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashTable_SAOD
{
    internal class Subscriber
    {
        public string PhoneNumber { get; private set; }
        public string Name { get; private set; }
        public string Address { get; private set; }

        public Subscriber(
            string phoneNumber,
            string name,
            string address)
        {
            PhoneNumber = phoneNumber;
            Name = name;
            Address = address;
        }

        public override string ToString()
        {
            return $"{Name} ({PhoneNumber})";
        }

        public string ToStringFull()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Name: {Name}");
            sb.AppendLine($"Phone: {PhoneNumber}");
            sb.AppendLine($"Address: {Address}");

            return sb.ToString();
        }
    }
}
