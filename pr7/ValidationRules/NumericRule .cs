using System;
using System.Globalization;
using System.Windows.Controls;

namespace pr7.ValidationRules
{
    public class NumericRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return ValidationResult.ValidResult; // RequiredRule уже проверит это
            }

            if (int.TryParse(input, out _))
            {
                return ValidationResult.ValidResult;
            }
            else
            {
                return new ValidationResult(false, "ID должен быть числом");
            }
        }
    }
}