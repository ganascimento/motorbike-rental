using MotorBike.Rental.Business.ValidationAttributes;

namespace MotorBike.Rental.Tests.Business.ValidationAttributes;

public class MaxCurrentYearAttributeTests
{
    private readonly MaxCurrentYearAttribute _attribute = new();

    [Fact]
    public void IsValid_ValueLessOrEqualCurrentYear_ReturnsTrue()
    {
        int currentYear = DateTime.Now.Year;

        Assert.True(_attribute.IsValid(currentYear - 1));
        Assert.True(_attribute.IsValid(currentYear));
    }

    [Fact]
    public void IsValid_ValueGreaterThanCurrentYear_ReturnsFalse()
    {
        int nextYear = DateTime.Now.Year + 1;
        Assert.False(_attribute.IsValid(nextYear));
    }

    [Fact]
    public void IsValid_NullValue_ReturnsTrue()
    {
        Assert.True(_attribute.IsValid(null));
    }

    [Fact]
    public void IsValid_InvalidType_ReturnsFalse()
    {
        Assert.False(_attribute.IsValid("2025")); // string, não int
        Assert.False(_attribute.IsValid(12.34));  // double, não int
    }

    [Fact]
    public void FormatErrorMessage_ReturnsCorrectMessage()
    {
        string name = "Ano";
        string expected = $"Ano não pode ser maior que o ano atual ({DateTime.Now.Year}).";

        string result = _attribute.FormatErrorMessage(name);

        Assert.Equal(expected, result);
    }
}