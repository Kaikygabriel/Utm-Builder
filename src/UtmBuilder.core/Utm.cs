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
}