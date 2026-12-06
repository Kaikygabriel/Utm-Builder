using System.Text.RegularExpressions;

namespace UtmBuilder.core.Exceptions;

public partial class UrlInvalidException(string message = "Url Invalid !") : Exception(message)
{
    private const string UrlRegexPattern = @"/((http|https):\/\/)?([\w-]+\.)+[\w-]+(\/[\w- .\/?%&=]*)?/gm";

    public static void ThrowIfUrlInvalid(string address,string message = "Url Invalid")
    {
        if(MyRegex.IsMatch(address))
            throw new UrlInvalidException(message);
    }

    [GeneratedRegex(UrlRegexPattern)]
    private static partial Regex MyRegex { get; }
}