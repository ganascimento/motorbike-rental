using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MotorBike.Rental.Business.ValidationAttributes;

public class MercosulPlateAttribute : ValidationAttribute
{
    private static readonly Regex PlateRegex = new Regex(@"^[A-Z]{3}-?[0-9][A-Z0-9][0-9]{2}$", RegexOptions.Compiled);

    public override bool IsValid(object? value)
    {
        if (value == null) return true;

        if (value is string str)
            return PlateRegex.IsMatch(str.ToUpper());

        return false;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} deve estar no formato de placa Mercosul (ex: ABC1D23 ou ABC-1D23).";
    }
}