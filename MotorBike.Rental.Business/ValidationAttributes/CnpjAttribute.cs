using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MotorBike.Rental.Business.ValidationAttributes;

public class CnpjAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;

        var cnpj = value.ToString();

        if (string.IsNullOrWhiteSpace(cnpj))
            return true;

        cnpj = Regex.Replace(cnpj, @"[^\d]", "");

        if (cnpj.Length != 14)
            return false;

        if (new string(cnpj[0], cnpj.Length) == cnpj)
            return false;

        int[] multiplicador1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplicador2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        string tempCnpj = cnpj[..12];
        int soma = 0;

        for (int i = 0; i < 12; i++)
            soma += int.Parse(tempCnpj[i].ToString()) * multiplicador1[i];

        int resto = (soma % 11);
        int digito = resto < 2 ? 0 : 11 - resto;

        string cnpjCalculado = tempCnpj + digito;
        soma = 0;

        for (int i = 0; i < 13; i++)
            soma += int.Parse(cnpjCalculado[i].ToString()) * multiplicador2[i];

        resto = (soma % 11);
        digito = resto < 2 ? 0 : 11 - resto;
        cnpjCalculado += digito;

        return cnpj.EndsWith(cnpjCalculado.Substring(12, 2));
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} não é um CNPJ válido.";
    }
}