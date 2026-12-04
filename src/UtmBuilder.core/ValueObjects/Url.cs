using System.Text.RegularExpressions;
using UtmBuilder.core.Abstractions;

namespace UtmBuilder.core.ValueObjects;

public class Url : ValueObject
{
    private Url()
    {
        
    }
    public Url(string address)
    {
        if (Regex.IsMatch(address,
                "^https?:\\/\\/(?:www\\.)?[-a-zA-Z0-9@:%._\\+~#=]{1,256}\\.[a-zA-Z0-9()]{1,63}\\b(?:[-a-zA-Z0-9()@:%_\\+.~#?&\\/=]*)$"))
            throw new Exception("Url invalid");
        Address = address;
    }

    public string Address { get; private init; } = null!;
}