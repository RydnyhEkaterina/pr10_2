using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace pr7.ValidationRules
{
    public class PhoneRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Обязательное поле");
            }

            // Убираем форматирование для проверки
            string cleanPhone = Regex.Replace(input, @"[^\d]", "");

            if (cleanPhone.Length == 11 && (cleanPhone.StartsWith("7") || cleanPhone.StartsWith("8")))
            {
                return ValidationResult.ValidResult;
            }
            else if (cleanPhone.Length == 10)
            {
                return ValidationResult.ValidResult;
            }
            else
            {
                return new ValidationResult(false, "Неверный формат номера телефона");
            }
        }
    }
}