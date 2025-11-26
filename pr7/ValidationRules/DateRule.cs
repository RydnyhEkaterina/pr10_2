using System;
using System.Globalization;
using System.Windows.Controls;

namespace pr7.ValidationRules
{
    public class DateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Обязательное поле");
            }

            if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                if (date > DateTime.Now)
                {
                    return new ValidationResult(false, "Дата не может быть в будущем");
                }
                return ValidationResult.ValidResult;
            }
            else
            {
                return new ValidationResult(false, "Неверный формат даты (дд.мм.гггг)");
            }
        }
    }
}