using System.ComponentModel.DataAnnotations;
using SimpleStudent.Core.ApiClient;

namespace SimpleStudent.Core.Validation;

/// <summary>
/// Checks a student before it is sent to the API – the same rules as StudentValidator in the .NET API,
/// so the user sees mistakes at once instead of a 400 response.
///
/// Two sources of rules:
///   1. attributes generated from swagger.json on <see cref="Student"/> ([StringLength], [Range]) –
///      read with <see cref="Validator"/> (System.ComponentModel.DataAnnotations);
///   2. rules the contract cannot express well (not empty, email contains "@") – written here.
/// </summary>
public static class StudentValidator
{
    /// <summary>Property name → message. Empty when the student is valid.</summary>
    public static IReadOnlyDictionary<string, string> Validate(Student student)
    {
        var errors = new Dictionary<string, string>();

        // 1. Attributes from the contract
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(student, new ValidationContext(student), results, validateAllProperties: true);
        foreach (var result in results)
            foreach (var member in result.MemberNames)
                errors.TryAdd(member, result.ErrorMessage ?? "Invalid value.");

        // 2. Own rules (same messages as the .NET API)
        Require(errors, nameof(Student.FirstName), student.FirstName, "First name is required.");
        Require(errors, nameof(Student.LastName), student.LastName, "Last name is required.");
        Require(errors, nameof(Student.StudyProgram), student.StudyProgram, "Study program is required.");
        if (string.IsNullOrWhiteSpace(student.Email) || !student.Email.Contains('@'))
            errors[nameof(Student.Email)] = "A valid email is required.";
        if (student.EnrollmentYear is < 2000 or > 2100)
            errors[nameof(Student.EnrollmentYear)] = "Enrollment year must be between 2000 and 2100.";

        return errors;
    }

    private static void Require(Dictionary<string, string> errors, string field, string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value)) errors[field] = message;
    }
}
