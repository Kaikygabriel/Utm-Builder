using UtmBuilder.core.ValueObjects;

namespace UtmBuilder.core.test;

public class UtmTest
{
    [Fact]
    public void Convert_Utm_To_String_Should_Return_Success()
    {
        string utm = new Utm(new Url("https://teste.com"), new Campaing("teste", "teste", "trset"));
        Assert.True(true);
    }
    [Fact]
    public void Convert_String_To_Utm_Should_Return_Success()
    {
        Utm utm = "https://teste.com?utm_source=teste&utm_name=trset&utm_medium=teste";
        Assert.True(true);
    }
}