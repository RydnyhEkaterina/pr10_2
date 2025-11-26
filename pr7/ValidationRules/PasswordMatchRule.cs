using System;
using System.Globalization;
using System.Windows.Controls;

namespace pr7.ValidationRules
{
    public class PasswordMatchRule : ValidationRule
    {
        public string ComparePassword { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var confirmPassword = (value ?? "").ToString();
            var password = ComparePassword ?? "";

            if (password != confirmPassword)
            {
                return new ValidationResult(false, "Пароли не совпадают");
            }
            return ValidationResult.ValidResult;
        }
    }
}

