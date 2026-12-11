using System.Text.RegularExpressions;

namespace UtmBuilder.core.Exceptions;

public partial class UrlInvalidException(string message = "Url Invalid !") : Exception(message)
{
    private const string UrlRegexPattern = @"^https?:\/\/(?:www\.)?[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)+[^\s]*$";

    public static void ThrowIfUrlInvalid(string address,string message = "Url Invalid")
    {
        if(!MyRegex.IsMatch(address))
            throw new UrlInvalidException(message);
    }

    [GeneratedRegex(UrlRegexPattern)]
    private static partial Regex MyRegex { get; }
}