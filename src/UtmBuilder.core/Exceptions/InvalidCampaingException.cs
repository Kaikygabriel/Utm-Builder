namespace UtmBuilder.core.Exceptions;

public class InvalidCampaingException : Exception
{
    private const string DefaultErrorMessage = "Campaing has a value null!";

    public InvalidCampaingException(string message = DefaultErrorMessage) : base(DefaultErrorMessage)
    {
        
    }

    public static void ThrowIfNull(string value,string message = DefaultErrorMessage)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidCampaingException(message);
    }
}