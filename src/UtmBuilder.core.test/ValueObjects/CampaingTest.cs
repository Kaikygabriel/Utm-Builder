using UtmBuilder.core.Exceptions;
using UtmBuilder.core.ValueObjects;

namespace UtmBuilder.core.test.ValueObjects;

public class CampaingTest
{
    [Theory]
    [InlineData("","teste","teste")]
    [InlineData("teste","","teste")]
    [InlineData("teste","teste","")]
    public void Create_Campaing_Should_Return_Exception_When_Is_Invalid(string source,string medium,string name)
    {
        Assert.Throws<InvalidCampaingException>(() =>
        {
            _ = new Campaing(source, medium, name);
        });
    }
    
    [Fact]
    public void Create_Campaing_Should_Return_Success()
    {
        _ = new Campaing("teste", "teste", "teste");
        Assert.True(true);
    }
}