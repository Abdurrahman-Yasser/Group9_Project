using Group9_Project;
using System.Data;

namespace OrderInfo
{
    // Sam's Work - Revised - Refined
    public class OrderService
    {
        private List<Order> orders; 
        private readonly ProductService _productService;

        public OrderService(ProductService productService)
        {
            _productService = productService;
            orders = new List<Order>();
        }

        public Order? GetById(int id)
        {
            foreach (Order o in orders)
            {
                if (o.Id == id)
                {
                    return o;
                }
            }
            return null;
        }
        public void addOrder(Order order)
        {
            if (order != null)
            {

                // =====Abdurrahman's Work======
                Product? product = _productService.GetProductById(order.ProductId); 
                if (product == null) { Console.WriteLine("product not found"); return; }
                order.Amount = product.Price;
                // =============================
                order.Count = orders.Where(o => o.CustomerId == order.CustomerId).Count() + 1; //Habiba's Work
                orders.Add(order);
            }
            else
            {
                Console.WriteLine("No Order Provided");
            }
        }
        public void editOrder(int orderid, string address)
        {
            Order? order = GetById(orderid);
            if (order != null)
            {
                if (!string.IsNullOrWhiteSpace(address))
                {
                    order.Address = address;
                    Console.WriteLine("address updated");
                }
                else
                {
                    Console.WriteLine("invalid address");
                }
            }
            else
            {
                Console.WriteLine("order not found");
                return;
            }

        }
        public void deleteoOrder(int id)
        {
            Order? order = GetById(id);

            if (order != null)
            {
                bool removed = orders.Remove(order);

                if (removed == true)
                {
                    Console.WriteLine("the order has been removed successfully");
                }
                else
                {
                    Console.WriteLine("something went wrong, order not deleted");
                }
            }
            else
            {
                Console.WriteLine("order not found");
            }
        }
    }
}