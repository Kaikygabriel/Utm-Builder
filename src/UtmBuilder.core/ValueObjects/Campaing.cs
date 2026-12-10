using UtmBuilder.core.Exceptions;

namespace UtmBuilder.core.ValueObjects;

public class Campaing
{
    private const string UtmSourceKey = "utm_source";
    private const string UtmMediumKey = "utm_medium";
    private const string UtmNameKey = "utm_name";
    private const string UtmIdKey = "utm_id";
    private const string UtmTermKey = "utm_term";
    private const string UtmContentKey = "utm_content";
    
    /// <summary>
    ///     Create new Campaing
    /// </summary>
    /// <param name="source">The traffic source that identifies where visitors come from, such as Google, Facebook, or other platforms.</param>
    /// <param name="medium">The marketing channel used to deliver the campaign, such as email, social media, paid ads, or organic search.</param>
    /// <param name="name">The campaign name, used to identify and distinguish it from other marketing campaigns.</param>
    /// <param name="id">A unique identifier assigned to the campaign for tracking and organization purposes.</param>
    /// <param name="term">The keyword or search term associated with the campaign, commonly used for paid search advertising.</param>
    /// <param name="content">Identifies the specific ad, link, or content variation used to differentiate campaign creatives.</param>
    public Campaing(string source, string medium, string name, string? id = null, string? term= null, string? content= null)
    {
        Source = source;
        Medium = medium;
        Name = name;
        Id = id;
        Term = term;
        Content = content;
        
        InvalidCampaingException.ThrowIfNull(source,"Source in campaing is null");
        InvalidCampaingException.ThrowIfNull(Medium,"Medium in campaing is null");
        InvalidCampaingException.ThrowIfNull(Name,"Name in campaing is null");
    }

    /// <summary>
    /// The traffic source that identifies where visitors come from, such as Google, Facebook, or other platforms.
    /// </summary>
    public string Source { get;private set; }
    /// <summary>
    /// The marketing channel used to deliver the campaign, such as email, social media, paid ads, or organic search.
    /// </summary>
    public string Medium { get;private set; }
    /// <summary>
    /// The campaign name, used to identify and distinguish it from other marketing campaigns.
    /// </summary>
    public string Name { get;private set; }
    /// <summary>
    /// A unique identifier assigned to the campaign for tracking and organization purposes.
    /// </summary>
    public string? Id { get; private set; }
    /// <summary>
    /// The keyword or search term associated with the campaign, commonly used for paid search advertising.
    /// </summary>
    public string? Term { get;private set; }
    /// <summary>
    /// Identifies the specific ad, link, or content variation used to differentiate campaign creatives.
    /// </summary>
    public string? Content { get;private set; }

    public List<string> GetSegments()
    {
      var list = new List<string>();
      list = AddIfNotNull(list,UtmSourceKey, Source);
      list = AddIfNotNull(list,UtmNameKey, Name);
      list = AddIfNotNull(list,UtmMediumKey, Medium);
      list = AddIfNotNull(list,UtmContentKey, Content);
      list = AddIfNotNull(list,UtmTermKey, Term);
      list = AddIfNotNull(list,UtmIdKey, Id);
      
      return list;
    }

    private List<string> AddIfNotNull(List<string> list, string key, string? value)
    {
        if(string.IsNullOrWhiteSpace(value))
            return list;
        list.Add($"{key}={value}");
        return list;
    }

    public static implicit operator Campaing(string urlQueryParameters)
    {
        var campaingValues = urlQueryParameters.Split('&');
        var source = "";
        var medium = "";
        var name = "";
        string? content = null;
        string? term = null;
        string? id = null;
        
        foreach (var values in campaingValues)
        {
            var key = values.Split('=')[0];
            var value = values.Split('=')[1];
            if (key.Equals(UtmSourceKey))
                source = value;
            if (key.Equals(UtmMediumKey))
                medium = value;
            if (key.Equals(UtmNameKey))
                name = value;
            if (key.Equals(UtmIdKey))
                id = value;
            if (key.Equals(UtmContentKey))
                content= value;
            if (key.Equals(UtmTermKey))
                term = value;
        }

        if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(medium))
            throw new UrlInvalidException();
        
        return new Campaing(source, medium, name, id, term, content);
    }
}