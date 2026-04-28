using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Models
{
    public class Attendee
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public Address HomeAddress { get; set; }

        public Badge Badge { get; set; }
        public ICollection<EventRegistration> Registrations { get; set; }

    }
}
