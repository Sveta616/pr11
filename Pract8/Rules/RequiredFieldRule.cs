using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract8.Rules
{
    public class RequiredFieldRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input == string.Empty)
                return new ValidationResult(false, "Поле обязательно для заполнения");

            if (input.Any(char.IsDigit))
                return new ValidationResult(false, "Поле не должно содержать цифры");

            return ValidationResult.ValidResult;
        }
    }
}
