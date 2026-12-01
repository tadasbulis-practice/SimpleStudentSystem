using SimpleStudent.Core.ApiClient;
using SimpleStudent.Core.Configuration;

namespace SimpleStudent.Core.Services;

/// <summary>
/// <see cref="IStudentService"/> that calls the REST API through the generated client.
/// The client comes from <see cref="ApiConnection"/>, so switching Dev / Test / Production needs no change here.
/// </summary>
public sealed class StudentService(ApiConnection connection) : IStudentService
{
    public Task<InfoResponse> GetInfoAsync(CancellationToken cancellationToken = default) =>
        connection.Client.GetInfoAsync(cancellationToken);

    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var students = await connection.Client.GetStudentsAsync(cancellationToken);
        return students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToList();
    }

    public Task<Student> SaveAsync(Student student, CancellationToken cancellationToken = default) =>
        student.Id == 0
            ? connection.Client.CreateStudentAsync(student, cancellationToken)
            : connection.Client.UpdateStudentAsync(student.Id, student, cancellationToken);

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        connection.Client.DeleteStudentAsync(id, cancellationToken);
}
