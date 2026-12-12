using Group9_Project;
using OrderInfo;

ProductService productService = new ProductService();
NameService nameService = new NameService();
CustomerService customerService = new CustomerService(nameService);
OrderService orderService = new OrderService(productService);

// =======Add UI Code Here============



// ===================================

Console.ReadKey();