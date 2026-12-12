using OrderInfo;

namespace Group9_Project
{
    // Sam's Work - Revised - Refined
    public class ProductService
    {
        private readonly List<Product> _products = new List<Product>();
        public ProductService()
        {
            _products = new List<Product>
            {
                new Product("Note Book", 80 ),
                new Product("Pencil", 10 ),
                new Product("Stickers", 50 ),
                new Product("Sticky Notes", 80 ),
                new Product("Highlighters", 100 ),
            };
        }
        public Product? GetProductById(int id)
        {
            foreach (Product p in _products)
            {
                if (p.Id == id)
                {
                    return p;
                }
            }
            return null;
        }
        public bool Add(string name, decimal price)
        {
            Product product = new Product(name, price);
            _products.Add(product);

            Console.WriteLine("product added successfully");
            return true;
        }
        public void Edit(int id, string name, decimal price)
        {
            Product? product = GetProductById(id);

            if (product == null)
            {
                Console.WriteLine("product not found");
            }
            else
            {
                product.Name = name;
                product.Price = price;
            }
        }
        public void Delete(int id)
        {
            Product? product = GetProductById(id);

            if (product != null)
            {
                if (product.Id == id)
                {
                    bool removed = _products.Remove(product);

                    if (removed == true)
                    {
                        Console.WriteLine("the product has been removed successfully");

                    }
                    else
                    {
                        Console.WriteLine("something went wrong, product not deleted");
                    }
                }
            }
            else
            {
                Console.WriteLine("product not found");
            }
        }
        public void DisplayAllProducts()
        {
            if (_products.Count == 0)
            {
                Console.WriteLine("no products available");
                return;
            }

            foreach (Product product in _products)
            {
                Console.WriteLine(product.ToString());
            }
        }
    }
}
