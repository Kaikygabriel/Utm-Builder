using UtmBuilder.core.Exceptions;
using UtmBuilder.core.ValueObjects;

namespace UtmBuilder.core.test.Exception;

public class InvalidCampaingExceptionTest
{

    [Theory]
    [InlineData("null",true)]
    [InlineData(null,false)]
    public void Test_Url(string? value,bool result)
    {
        try
        {
            InvalidCampaingException.ThrowIfNull(value);
            Assert.True(result);
        }
        catch (InvalidCampaingException e)
        {
            Assert.False(result);
        }
    }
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