namespace Cse210.Week04.OnlineOrdering;

public class Order
{
    public const decimal UsaShippingCost = 5m;
    public const decimal InternationalShippingCost = 35m;

    private readonly List<Product> _products = new List<Product>();
    private readonly Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal GetShippingCost()
    {
        return _customer.IsInUSA() ? UsaShippingCost : InternationalShippingCost;
    }

    public decimal CalculateTotalCost()
    {
        return _products.Sum(product => product.GetTotalCost()) + GetShippingCost();
    }

    public string GetPackingLabel()
    {
        return string.Join("\n", _products.Select(product => $"{product.GetName()} - {product.GetProductId()}"));
    }

    public string GetShippingLabel()
    {
        return $"{_customer.GetName()}\n{_customer.GetAddress()}";
    }
}
