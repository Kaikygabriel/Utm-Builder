using UtmBuilder.core.Exceptions;
using UtmBuilder.core.ValueObjects;

namespace UtmBuilder.core;

public class Utm
{
    private Utm()
    {
        
    }
    public Utm(Url url, Campaing campaing)
    {
        Url = url;
        Campaing = campaing;
    }

    public Url Url { get; private set; } = null!;
    public Campaing Campaing  { get;private set; }= null!;

    public override string ToString()
        => $"{Url.Address}?{string.Join('&',Campaing.GetSegments())}";

    public static implicit operator string(Utm utm)
        => utm.ToString();
    public static implicit operator Utm(string link)
    {
        if (string.IsNullOrWhiteSpace(link))
            throw new UrlInvalidException();
        
        var url =new Url(link);
        
        var urlSegregation = link.Split('?');
        if (urlSegregation.Length != 2)
            throw new UrlInvalidException();
        
        Campaing campaing = urlSegregation[1];

        return new Utm(url, campaing);
    }
    
}