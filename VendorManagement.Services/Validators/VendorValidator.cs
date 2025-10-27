using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.DTOs;

namespace VendorManagement.Services.Validators
{
    /// <summary>
    /// VendorCreateDto এর validation ক্লাস।
    /// এটি FluentValidation ব্যবহার করে।
    /// </summary>
    public class VendorValidator : AbstractValidator<VendorCreateDto>
    {
        public VendorValidator()
        {
            RuleFor(x => x.VendorCode)
                .NotEmpty().WithMessage("Vendor Code আবশ্যক");

            RuleFor(x => x.VendorName)
                .NotEmpty().WithMessage("Vendor Name আবশ্যক");

            RuleFor(x => x.VendorEmail)
                .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.VendorEmail))
                .WithMessage("সঠিক Email দিতে হবে");

            RuleFor(x => x.CountryName)
                .NotEmpty().WithMessage("Country নাম দিতে হবে");

            RuleFor(x => x.VATRegistrationNo)
                .MaximumLength(50).WithMessage("VAT নম্বর অনেক বড়");
        }
    }
}
