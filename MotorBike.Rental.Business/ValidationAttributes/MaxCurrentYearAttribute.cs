using System.ComponentModel.DataAnnotations;

namespace MotorBike.Rental.Business.ValidationAttributes;

public class MaxCurrentYearAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null) 
            return true;

        if (value is int intValue)
            return intValue <= DateTime.Now.Year;

        return false;
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} não pode ser maior que o ano atual ({DateTime.Now.Year}).";
    }
}