using System;
using System.Globalization;
using System.Windows.Controls;

namespace pr8_Validate_Laptev.ValidationRules
{
    public class DurationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return ValidationResult.ValidResult;
            }

            string input = value.ToString().Trim();
            if (input == "")
            {
                return ValidationResult.ValidResult;
            }

            try
            {
                int minutes = Convert.ToInt32(input);
                if (minutes <= 0)
                {
                    return new ValidationResult(false, "Продолжительность должна быть больше 0");
                }
            }
            catch
            {
                return new ValidationResult(false, "Необходимо ввести целое число");
            }

            return ValidationResult.ValidResult;
        }
    }
}
