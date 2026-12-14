namespace Cse210.Week04.OnlineOrdering;

internal static class Program
{
    private static void Main()
    {
        Address address1 = new Address("123 Main St", "Seattle", "WA", "USA");
        Customer customer1 = new Customer("John Smith", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Keyboard", "K100", 50.00m, 2));
        order1.AddProduct(new Product("Mouse", "M200", 25.00m, 1));
        order1.AddProduct(new Product("USB Cable", "U300", 10.00m, 3));

        Address address2 = new Address("88 Zhongxiao East Road", "Taipei", "Taipei", "Taiwan");
        Customer customer2 = new Customer("Amy Chen", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Monitor", "MON400", 200.00m, 1));
        order2.AddProduct(new Product("Webcam", "CAM500", 60.00m, 2));

        PrintOrder("ORDER 1", order1);
        Console.WriteLine("----------------------------");
        Console.WriteLine();
        PrintOrder("ORDER 2", order2);
    }

    private static void PrintOrder(string title, Order order)
    {
        Console.WriteLine(title);
        Console.WriteLine();

        Console.WriteLine("Packing Label:");
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine();

        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine();

        Console.WriteLine($"Total Price: ${order.CalculateTotalCost():0.00}");
        Console.WriteLine();
    }
}
