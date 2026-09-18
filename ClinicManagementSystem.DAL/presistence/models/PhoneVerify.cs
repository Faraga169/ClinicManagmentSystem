using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace ClinicManagementSystem.DAL.presistence.models
{
    public class PhoneVerify : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            var regex = @"^(010|011|012|015)[0-9]{8}$";
            bool isValid = Regex.IsMatch((string)value, regex);

            if (isValid)
            {
                return ValidationResult.Success;
            }

            var error = "Phone Number must start with 011, 012, 015, or 010 and be 11 characters total";
            return new ValidationResult(error);
        }
    }
}

