using Cse210.Week04.OnlineOrdering;
using Cse210.Week04.YouTubeVideos;

namespace Cse210.Tests;

public class Week04Tests
{
    [Theory]
    [InlineData("USA", true)]
    [InlineData("usa", true)]
    [InlineData("United States", true)]
    [InlineData("Taiwan", false)]
    public void Address_KnowsWhenItIsInTheUsa(string country, bool expected)
    {
        Assert.Equal(expected, new Address("1 Main St", "City", "ST", country).IsInUSA());
    }

    [Fact]
    public void Order_TotalIncludesUsaShipping()
    {
        var order = new Order(new Customer("John", new Address("1 Main St", "Seattle", "WA", "USA")));
        order.AddProduct(new Product("Keyboard", "K100", 50.00m, 2));
        order.AddProduct(new Product("Mouse", "M200", 25.00m, 1));

        Assert.Equal(130.00m, order.CalculateTotalCost());
    }

    [Fact]
    public void Order_TotalIncludesInternationalShipping()
    {
        var order = new Order(new Customer("Amy", new Address("88 Road", "Taipei", "Taipei", "Taiwan")));
        order.AddProduct(new Product("Monitor", "MON400", 200.00m, 1));

        Assert.Equal(235.00m, order.CalculateTotalCost());
    }

    [Fact]
    public void Order_LabelsListProductsAndAddress()
    {
        var order = new Order(new Customer("John Smith", new Address("123 Main St", "Seattle", "WA", "USA")));
        order.AddProduct(new Product("Keyboard", "K100", 50m, 1));
        order.AddProduct(new Product("Mouse", "M200", 25m, 1));

        Assert.Equal("Keyboard - K100\nMouse - M200", order.GetPackingLabel());
        Assert.Equal("John Smith\n123 Main St\nSeattle, WA\nUSA", order.GetShippingLabel());
    }

    [Fact]
    public void Product_RejectsNegativeQuantity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product("x", "1", 1m, -1));
    }

    [Fact]
    public void Video_CountsComments()
    {
        var video = new Video("Learning C#", "Mark", 420);
        video.AddComment(new Comment("Amy", "Great video!"));
        video.AddComment(new Comment("John", "Very helpful."));

        Assert.Equal(2, video.GetNumberOfComments());
        Assert.Equal("Amy: Great video!", video._comments[0].GetDisplayText());
    }
}
