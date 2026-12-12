using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Mohammed's Work
namespace Group9_Project
{
    public class Customer
    {
        private static int _counter = 1;
        public int Id { get; } = _counter++;
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
