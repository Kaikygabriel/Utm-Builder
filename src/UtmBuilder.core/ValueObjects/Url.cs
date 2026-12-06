using UtmBuilder.core.Abstractions;
using UtmBuilder.core.Exceptions;

namespace UtmBuilder.core.ValueObjects;

public class Url : ValueObject
{
    private Url()
    {
    }
    /// <summary>
    /// Create a new Url
    /// </summary>
    /// <param name="address">Address of Url (WebSite link)</param>
    /// <exception cref="UrlInvalidException">Throw exception if url is invalid</exception>
    public Url(string address)
    {
        UrlInvalidException.ThrowIfUrlInvalid(address);
        
        Address = address;
    }
    /// <summary>
    /// Address of Url (WebSite link)
    /// </summary>
    public string Address { get; private init; } = null!;
}