using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Pract8.Rules
{
    public class DateValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
                return new ValidationResult(false, "Дата рождения обязательна");

            if (value is DateTime date)
            {
                DateTime minDate = new DateTime(1910, 1, 1);
                DateTime maxDate = DateTime.Today;

                if (date < minDate)
                    return new ValidationResult(false, $"Дата не может быть раньше {minDate:dd.MM.yyyy}");

                if (date > maxDate)
                    return new ValidationResult(false, "Дата не может быть в будущем");

                return ValidationResult.ValidResult;
            }

            return new ValidationResult(false, "Неверный формат даты");
        }
    }
}
