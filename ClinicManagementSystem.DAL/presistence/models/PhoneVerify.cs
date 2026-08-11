using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace ClinicManagementSystem.DAL.presistence.models
{
   public class PhoneVerify:ValidationAttribute
    {
        

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            
                var regex = @"^(010|011|012|015)[0-9]{8}$";
                bool isvalid=Regex.IsMatch((string)value!,regex);

                if (isvalid)
                {

                    return ValidationResult.Success;
                }

                else {

                    var error = "Phone Number must be start with 011 or 012 or 015 or 010 must be 11 characters";
                    return new ValidationResult(error);
                }
            }

           
      
        }
    }

