using FluentValidation;
using SchoolProject.Data.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Core.Validators
{
    public class AddStudentValidator:AbstractValidator<Student>
    {

        public AddStudentValidator()
        {
            ApplyValidationRules();
            ApplyCustomValidationRule();
        }
        public void ApplyValidationRules()
        {
            RuleFor(x => x.Name).
                NotEmpty().WithMessage("Name Must Be Empty")
                .NotNull() .WithMessage("Name must not be null").
                MaximumLength(10).WithMessage("max length is 10");

            RuleFor(x => x.Address).
                NotEmpty().WithMessage("{PropertyName} Must Be Empty")
                .NotNull().WithMessage("{PropertyValue} must not be null").
                MaximumLength(10).WithMessage("{PropertyName} max length is 10");
        }
        public void ApplyCustomValidationRule()
        {

        }
    }
}
