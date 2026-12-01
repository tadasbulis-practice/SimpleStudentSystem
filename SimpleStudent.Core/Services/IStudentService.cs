using SimpleStudent.Core.ApiClient;

namespace SimpleStudent.Core.Services;

/// <summary>
/// Everything the apps can do with students. The UI depends on this interface, not on HTTP:
/// a test or another storage (file, local database) can provide a different implementation.
/// </summary>
public interface IStudentService
{
    Task<InfoResponse> GetInfoAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Creates a new student (Id is ignored) or updates an existing one (Id &gt; 0).</summary>
    Task<Student> SaveAsync(Student student, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
