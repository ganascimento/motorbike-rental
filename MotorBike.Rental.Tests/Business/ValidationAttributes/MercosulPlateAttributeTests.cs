using MotorBike.Rental.Business.ValidationAttributes;

namespace MotorBike.Rental.Tests.Business.ValidationAttributes;

public class MercosulPlateAttributeTests
{
    private readonly MercosulPlateAttribute _attribute = new();

    [Theory]
    [InlineData("ABC1D23")]
    [InlineData("abc1d23")]      // letras minúsculas devem passar
    [InlineData("ABC-1D23")]
    [InlineData("abc-1d23")]
    public void IsValid_ValidPlates_ReturnsTrue(string plate)
    {
        bool result = _attribute.IsValid(plate);
        Assert.True(result);
    }

    [Theory]
    [InlineData("AB123CD")]      // formato errado
    [InlineData("ABCDE12")]      // letras demais
    [InlineData("A1B2C3")]       // alternância incorreta
    [InlineData("123-ABC")]      // números na frente
    [InlineData("")]             // string vazia
    public void IsValid_InvalidPlates_ReturnsFalse(string plate)
    {
        bool result = _attribute.IsValid(plate);
        Assert.False(result);
    }

    [Fact]
    public void IsValid_NullValue_ReturnsTrue()
    {
        Assert.True(_attribute.IsValid(null));
    }

    [Fact]
    public void IsValid_InvalidType_ReturnsFalse()
    {
        Assert.False(_attribute.IsValid(12345));    // int
        Assert.False(_attribute.IsValid(12.34));    // double
    }

    [Fact]
    public void FormatErrorMessage_ReturnsCorrectMessage()
    {
        string name = "Placa";
        string expected = "Placa deve estar no formato de placa Mercosul (ex: ABC1D23 ou ABC-1D23).";

        string result = _attribute.FormatErrorMessage(name);

        Assert.Equal(expected, result);
    }
}