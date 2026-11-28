using System;
using System.Globalization;
using System.Windows.Controls;

namespace pr8_Validate_Laptev.ValidationRules
{
    public class FutureDateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return ValidationResult.ValidResult;
            }

            try
            {
                DateTime input = Convert.ToDateTime(value);
                if (input.Date > DateTime.Today)
                {
                    return new ValidationResult(false, "Не должно быть будущего времени");
                }
            }
            catch
            {
                return new ValidationResult(false, "Некорректная дата");
            }

            return ValidationResult.ValidResult;
        }
    }
}
