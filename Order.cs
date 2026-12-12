using System.Numerics;
using System.Threading.Channels;

namespace OrderInfo
{
    // Habiba's Work - Revised - Refined
    public class Order
    {
        private static int _counter = 1;
        public int Id { get; set; } = _counter++;
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public string? Address { get; set; }
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }
}