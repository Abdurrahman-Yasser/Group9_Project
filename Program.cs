using Group9_Project;
using OrderInfo;

ProductService productService = new ProductService();
NameService nameService = new NameService();
CustomerService customerService = new CustomerService(nameService);
OrderService orderService = new OrderService(productService);

// =======Add UI Code Here============

bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("===== MAIN MENU =====");
    Console.WriteLine("1. Customers");
    Console.WriteLine("2. Products");
    Console.WriteLine("3. Orders");
    Console.WriteLine("4. Gift-card first names");
    Console.WriteLine("0. Exit");

    switch (ReadChoice())
    {
        case 1: CustomersMenu(); break;
        case 2: ProductsMenu(); break;
        case 3: OrdersMenu(); break;
        case 4: NamesMenu(); break;
        case 0: running = false; break;
        default: Console.WriteLine("Invalid option."); break;
    }
}
Console.WriteLine("Bye!");


// =============== MENUS ===============

void CustomersMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("--- Customers ---");
        Console.WriteLine("1. Add customer");
        Console.WriteLine("2. List customers");
        Console.WriteLine("3. Edit customer");
        Console.WriteLine("4. Delete customer");
        Console.WriteLine("0. Back");

        switch (ReadChoice())
        {
            case 1: AddCustomer(); break;
            case 2: ListCustomers(); break;
            case 3: EditCustomer(); break;
            case 4: DeleteCustomer(); break;
            case 0: return;
            default: Console.WriteLine("Invalid option."); break;
        }
    }
}

void ProductsMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("--- Products ---");
        Console.WriteLine("1. List products");
        Console.WriteLine("2. Add product");
        Console.WriteLine("3. Edit product");
        Console.WriteLine("4. Delete product");
        Console.WriteLine("0. Back");

        switch (ReadChoice())
        {
            case 1: productService.DisplayAllProducts(); break;
            case 2: AddProduct(); break;
            case 3: EditProduct(); break;
            case 4: DeleteProduct(); break;
            case 0: return;
            default: Console.WriteLine("Invalid option."); break;
        }
    }
}

void OrdersMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("--- Orders ---");
        Console.WriteLine("1. Create order");
        Console.WriteLine("2. View order by id");
        Console.WriteLine("3. List all orders");
        Console.WriteLine("4. Change order address");
        Console.WriteLine("5. Delete order");
        Console.WriteLine("0. Back");

        switch (ReadChoice())
        {
            case 1: CreateOrder(); break;
            case 2: ViewOrder(); break;
            case 3: ListOrders(); break;
            case 4: ChangeOrderAddress(); break;
            case 5: DeleteOrder(); break;
            case 0: return;
            default: Console.WriteLine("Invalid option."); break;
        }
    }
}

void NamesMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("--- Gift-card first names ---");
        Console.WriteLine("1. Show all names");
        Console.WriteLine("2. Search a name");
        Console.WriteLine("3. Delete a name");
        Console.WriteLine("0. Back");

        switch (ReadChoice())
        {
            case 1: nameService.Display_Names(); break;
            case 2: nameService.Search_Name(ReadText("Name to search: ")); break;
            case 3: nameService.Delete_Name(ReadText("Name to delete: ")); break;
            case 0: return;
            default: Console.WriteLine("Invalid option."); break;
        }
    }
}


// =============== CUSTOMER ACTIONS ===============

void AddCustomer()
{
    string name = ReadText("Full name: ");
    if (name == "") { Console.WriteLine("Name is required."); return; }

    string phone = ReadText("Phone number: ");
    customerService.Add(new Customer { Name = name, PhoneNumber = phone });
}

void ListCustomers()
{
    if (customerService.customers.Count == 0)
    {
        Console.WriteLine("No customers yet.");
        return;
    }
    foreach (Customer c in customerService.customers)
    {
        Console.WriteLine($"{c.Id}. {c.Name} - {c.PhoneNumber}");
    }
}

void EditCustomer()
{
    int? id = ReadInt("Customer id: ");
    if (id == null) return;
    if (customerService.GetById(id.Value) == null) return;   // GetById already prints "Doesn't Exist"

    string name = ReadText("New name: ");
    if (name == "") { Console.WriteLine("Name is required."); return; }
    string phone = ReadText("New phone number: ");

    if (customerService.Edit(id.Value, name, phone)) Console.WriteLine("Customer updated.");
}

void DeleteCustomer()
{
    int? id = ReadInt("Customer id: ");
    if (id == null) return;

    if (customerService.Delete(id.Value)) Console.WriteLine("Customer deleted.");
}


// =============== PRODUCT ACTIONS ===============

void AddProduct()
{
    string name = ReadText("Product name: ");
    if (name == "") { Console.WriteLine("Name is required."); return; }

    decimal? price = ReadDecimal("Price: ");
    if (price == null) return;

    productService.Add(name, price.Value);   // prints "product added successfully"
}

void EditProduct()
{
    int? id = ReadInt("Product id: ");
    if (id == null) return;
    if (productService.GetProductById(id.Value) == null) { Console.WriteLine("product not found"); return; }

    string name = ReadText("New name: ");
    if (name == "") { Console.WriteLine("Name is required."); return; }
    decimal? price = ReadDecimal("New price: ");
    if (price == null) return;

    productService.Edit(id.Value, name, price.Value);
    Console.WriteLine("Product updated.");
}

void DeleteProduct()
{
    int? id = ReadInt("Product id: ");
    if (id == null) return;

    productService.Delete(id.Value);   // prints its own result
}


// =============== ORDER ACTIONS ===============

void CreateOrder()
{
    int? customerId = ReadInt("Customer id: ");
    if (customerId == null) return;
    if (customerService.GetById(customerId.Value) == null) return;   // prints "Doesn't Exist"

    productService.DisplayAllProducts();
    int? productId = ReadInt("Product id: ");
    if (productId == null) return;
    if (productService.GetProductById(productId.Value) == null) { Console.WriteLine("product not found"); return; }

    string address = ReadText("Shipping address: ");
    if (address == "") { Console.WriteLine("Shipping address is required."); return; }

    // All checks done BEFORE "new Order", because every new Order uses up an id.
    Order order = new Order { CustomerId = customerId.Value, ProductId = productId.Value, Address = address };
    orderService.addOrder(order);

    Console.WriteLine("Order created:");
    PrintOrder(order);
}

void ViewOrder()
{
    int? id = ReadInt("Order id: ");
    if (id == null) return;

    Order? order = orderService.GetById(id.Value);
    if (order == null) Console.WriteLine("order not found");
    else PrintOrder(order);
}

void ListOrders()
{
    if (orderService.orders.Count == 0)
    {
        Console.WriteLine("No orders yet.");
        return;
    }
    foreach (Order o in orderService.orders)
    {
        PrintOrder(o);
    }
}

void ChangeOrderAddress()
{
    int? id = ReadInt("Order id: ");
    if (id == null) return;

    string address = ReadText("New shipping address: ");
    orderService.editOrder(id.Value, address);   // prints its own result
}

void DeleteOrder()
{
    int? id = ReadInt("Order id: ");
    if (id == null) return;

    orderService.deleteoOrder(id.Value);   // prints its own result
}

void PrintOrder(Order o)
{
    Console.WriteLine($"Order {o.Id} | customer {o.CustomerId} | product {o.ProductId} | " +
                      $"address: {o.Address} | amount {o.Amount} | order #{o.Count} of this customer");
}


// =============== INPUT VALIDATIONS ===============

int ReadChoice()
{
    Console.Write("Choose an option: ");
    return int.TryParse(Console.ReadLine(), out int choice) ? choice : -1;
}

string ReadText(string prompt)
{
    Console.Write(prompt);
    return (Console.ReadLine() ?? "").Trim();
}

int? ReadInt(string prompt)
{
    Console.Write(prompt);
    if (int.TryParse(Console.ReadLine(), out int value)) return value;

    Console.WriteLine("Please enter a whole number.");
    return null;
}

decimal? ReadDecimal(string prompt)
{
    Console.Write(prompt);
    if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0) return value;

    Console.WriteLine("Please enter a valid price.");
    return null;
}

// ===================================

Console.ReadKey();