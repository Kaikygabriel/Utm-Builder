using UtmBuilder.core.Exceptions;

namespace UtmBuilder.core.test.Exception;

public class InvalidCampaingExceptionTest
{
    [Fact]
    public void Should_return_Exception_When_Value_Is_Null()
    {
        Assert.Throws<InvalidCampaingException>(() =>
        {
            InvalidCampaingException.ThrowIfNull("");
        });
    }
    
    [Fact]
    public void Should_Return_Void_When_Value_isNOtNull ()
    {
        InvalidCampaingException.ThrowIfNull("teste");
        Assert.True(true);
    }
}