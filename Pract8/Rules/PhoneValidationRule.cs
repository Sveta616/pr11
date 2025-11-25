using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract8.Rules
{
    public class PhoneValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
                return new ValidationResult(false, "Номер телефона обязателен");

            string input = value.ToString();
            string digits = new string(input.Where(char.IsDigit).ToArray());

            if (digits.Length != 11)
                return new ValidationResult(false, "Номер должен содержать 11 цифр");

            if (!digits.StartsWith("7") && !digits.StartsWith("8"))
                return new ValidationResult(false, "Номер должен начинаться с 7 или 8");

            return ValidationResult.ValidResult;
        }
    }
}
