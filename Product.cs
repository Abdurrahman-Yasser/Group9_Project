namespace OrderInfo
{
    // Sam's Work - Revised - Refined
    public class Product
    {
        private static int _counter = 1;
        public int Id { get; } = _counter++;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
        public override string ToString()
        {
            return $"product name {Name}, product price {Price}, product id {Id}";
        }
    }
}