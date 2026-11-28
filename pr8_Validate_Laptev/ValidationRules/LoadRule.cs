using System.Globalization;
using System.Windows.Controls;

namespace pr8_Validate_Laptev.ValidationRules
{
    public class LoadRule : ValidationRule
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

            if (input.Length < 3)
            {
                return new ValidationResult(false, "Нагрузка должна быть от 3 символов");
            }

            return ValidationResult.ValidResult;
        }
    }
}
