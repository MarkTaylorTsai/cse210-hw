namespace Cse210.Week01.Exercise1;

public static class NameFormatter
{
    /// <summary>Formats a name like "Your name is Bond, James Bond."</summary>
    public static string BondStyle(string firstName, string lastName) =>
        $"Your name is {lastName}, {firstName} {lastName}.";
}
