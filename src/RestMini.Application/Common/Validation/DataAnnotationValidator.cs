using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using AppValidationException = RestMini.Application.Common.Exceptions.ValidationException;

namespace RestMini.Application.Common.Validation;

public static class DataAnnotationValidator
{
    public static void Validate<T>(T payload)
    {
        if (payload is null)
        {
            throw new AppValidationException("Payload is required.", new Dictionary<string, string[]>
            {
                ["payload"] = new[] { "A body must be provided." }
            });
        }

        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(payload!);

        if (!Validator.TryValidateObject(payload!, context, validationResults, validateAllProperties: true))
        {
            var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
            foreach (var result in validationResults)
            {
                var memberName = result.MemberNames.FirstOrDefault() ?? string.Empty;
                var message = result.ErrorMessage ?? "Value is invalid.";
                if (!errors.TryGetValue(memberName, out var existing))
                {
                    errors[memberName] = new[] { message };
                }
                else
                {
                    errors[memberName] = existing.Concat(new[] { message }).ToArray();
                }
            }

            throw new AppValidationException("The provided payload is invalid.", errors);
        }
    }
}
