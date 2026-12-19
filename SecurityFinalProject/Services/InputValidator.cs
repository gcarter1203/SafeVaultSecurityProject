using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using SecurityFinalProject.Models;

namespace SecurityFinalProject.Services;
public static class InputValidator
{
    public static bool Validate(
        SafeVaultInput input)
    {
        if (input == null)
            return false;

        input.Username =
            input.Username?.Trim() ?? "";

        input.Email =
            input.Email?.Trim() ?? "";

        var results =
            new List<ValidationResult>();

        return Validator.TryValidateObject(
            input,
            new ValidationContext(input),
            results,
            validateAllProperties: true
        );
    }
}