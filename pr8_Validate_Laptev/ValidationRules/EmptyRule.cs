using System.Globalization;
using System.Windows.Controls;

namespace pr8_Validate_Laptev.ValidationRules
{
    public class EmptyRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "Строка не должна быть пустой");
            }

            string input = value.ToString().Trim();
            if (input == "")
            {
                return new ValidationResult(false, "Строка не должна быть пустой");
            }

            return ValidationResult.ValidResult;
        }
    }
}
