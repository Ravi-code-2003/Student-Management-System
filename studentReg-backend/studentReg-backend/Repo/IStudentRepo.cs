using studentReg_backend.Model;

namespace studentReg_backend.Repo
{
    public interface IStudentRepo
    {

        Task<List<Student>> GetAll();
        Task<Student> GetbyId(int Id);
        Task<Student> GetByTelephone(string telephone);
        Task<string> Create(Student student);
        Task<string> Update(Student student, int Id);
        Task<string> Remove(int Id);
    }
}
