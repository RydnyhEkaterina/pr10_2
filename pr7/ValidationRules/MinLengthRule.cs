using System;
using System.Globalization;
using System.Windows.Controls;

namespace pr7.ValidationRules
{
    public class MinLengthRule : ValidationRule
    {
        public int MinLength { get; set; } = 6;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();
            if (input.Length < MinLength)
            {
                return new ValidationResult(false, "Минимальная длина: 6 символов");
            }
            return ValidationResult.ValidResult;
        }
    }
}