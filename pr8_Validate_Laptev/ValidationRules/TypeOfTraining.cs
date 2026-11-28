using System.Globalization;
using System.Windows.Controls;

namespace pr8_Validate_Laptev.ValidationRules
{
    public class TypeOfTraining : ValidationRule
    {
        private string[] types = { "Силовая", "Кардио", "Функциональная", "Интервальная", "Восстановительная" };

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

            bool found = false;
            foreach (string type in types)
            {
                if (type.ToLower() == input.ToLower())
                {
                    found = true;
                }
            }

            if (found == false)
            {
                return new ValidationResult(false, "Некорректный тип тренировки");
            }

            return ValidationResult.ValidResult;
        }
    }
}
