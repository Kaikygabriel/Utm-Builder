using UtmBuilder.core.Exceptions;
using UtmBuilder.core.ValueObjects;

namespace UtmBuilder.core.test.ValueObjects;

public class UrlTest
{
    [Fact]
    public void Create_Url_Should_Return_UrlInvalidException_When_Url_Is_Invalid()
    {
        Assert.Throws<UrlInvalidException>(() =>
        {
           _ = new Url("htpst://teste.pt");
        });
    }
    
    [Fact]
    public void Create_Url_Should_Return_Success()
    {
        var address = "http://teste.com";
        var url = new Url(address);
        Assert.Equal(address,url.Address);
    }
}