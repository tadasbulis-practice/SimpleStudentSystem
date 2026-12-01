namespace SimpleStudent.Core.ApiClient;

/// <summary>
/// The generated class <c>Student</c> (StudentApiClient.g.cs) is declared <c>partial</c>,
/// so we can add members in a separate file – the generator never overwrites this one.
/// </summary>
public partial class Student
{
    /// <summary>Used by list boxes, combo boxes and confirmation texts.</summary>
    public override string ToString() => $"{FirstName} {LastName} ({StudyProgram}, {EnrollmentYear})";

    /// <summary>A copy, so editing a form does not change the object shown in the list until Save.</summary>
    public Student Clone() => new()
    {
        Id = Id,
        FirstName = FirstName,
        LastName = LastName,
        Email = Email,
        StudyProgram = StudyProgram,
        EnrollmentYear = EnrollmentYear,
    };
}
