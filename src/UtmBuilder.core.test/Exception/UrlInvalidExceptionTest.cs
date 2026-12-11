using UtmBuilder.core.Exceptions;

namespace UtmBuilder.core.test.Exception;

public class UrlInvalidExceptionTest
{
    [Fact]
    public void Should_Throw_Exception_When_Url_Is_Invalid()
    {
        Assert.Throws<UrlInvalidException>(() =>
        {
            var urlInvalid = "htptp://teste.tt";
            UrlInvalidException.ThrowIfUrlInvalid(urlInvalid);
        });
    }
    
    [Fact]
    public void Should_Return_Void_When_Url_Is_Valid()
    {
        var url = "https://teste.com";
        UrlInvalidException.ThrowIfUrlInvalid(url);

        Assert.True(true);
    }
}