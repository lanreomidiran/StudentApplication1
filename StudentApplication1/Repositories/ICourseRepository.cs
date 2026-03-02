using System.Collections.Generic;
using System.Threading.Tasks;
using StudentApplication1.Models;

namespace StudentApplication1.Repositories
{
    public class ICourseRepository
    {
        Task<IEnumerable<Student>> GetStudentsAsync();
        Task<Student> GetStudentByIdAsync(int id);
        Task<Student> AddStudentAsync(Student student);
        Task<Student> UpdateStudentAsync(Student student);
        Task<bool> DeleteStudentAsync(int id);
    }
}
