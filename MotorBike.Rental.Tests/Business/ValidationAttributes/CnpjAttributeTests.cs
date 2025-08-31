using MotorBike.Rental.Business.ValidationAttributes;

namespace MotorBike.Rental.Tests.Business.ValidationAttributes;

public class CnpjAttributeTests
{
    private readonly CnpjAttribute _cnpjValidator = new();

    [Theory]
    [InlineData("04.252.011/0001-10")] // válido
    [InlineData("04252011000110")]     // válido sem formatação
    public void IsValid_ValidCnpjs_ReturnsTrue(string cnpj)
    {
        var result = _cnpjValidator.IsValid(cnpj);
        Assert.True(result);
    }

    [Theory]
    [InlineData("11.111.111/1111-11")] // todos iguais
    [InlineData("1234567890123")]      // menor que 14 dígitos
    [InlineData("123456789012345")]    // maior que 14 dígitos
    [InlineData("04.252.011/0001-11")] // inválido
    [InlineData("")]                    // vazio deve retornar true (segundo código)
    public void IsValid_InvalidCnpjs_ReturnsFalseOrTrue(string cnpj)
    {
        var result = _cnpjValidator.IsValid(cnpj);

        if (string.IsNullOrWhiteSpace(cnpj) || cnpj == null)
            Assert.True(result);
        else
            Assert.False(result);
    }

    [Fact]
    public void FormatErrorMessage_ReturnsCorrectMessage()
    {
        var message = _cnpjValidator.FormatErrorMessage("Cnpj");
        Assert.Equal("Cnpj não é um CNPJ válido.", message);
    }
}