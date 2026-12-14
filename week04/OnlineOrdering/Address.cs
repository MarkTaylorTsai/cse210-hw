namespace Cse210.Week04.OnlineOrdering;

public class Address
{
    private static readonly string[] UsaNames = { "USA", "US", "United States", "United States of America" };

    private readonly string _street;
    private readonly string _city;
    private readonly string _stateProvince;
    private readonly string _country;

    public Address(string street, string city, string stateProvince, string country)
    {
        _street = street;
        _city = city;
        _stateProvince = stateProvince;
        _country = country;
    }

    public bool IsInUSA()
    {
        return UsaNames.Contains(_country.Trim(), StringComparer.OrdinalIgnoreCase);
    }

    public string GetFullAddress()
    {
        return $"{_street}\n{_city}, {_stateProvince}\n{_country}";
    }
}
