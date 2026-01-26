using Dapper;
using studentReg_backend.Model;
using studentReg_backend.Model.Data;
using System.Data;

namespace studentReg_backend.Repo
{
    public class StudentRepo : IStudentRepo
    {
        private readonly DapperDBContext _context;  

        public StudentRepo(DapperDBContext context)
        {
            this._context = context;
        }

        //Create Students
        public async Task<string> Create(Student student)
        {
            try
            {
                string response = string.Empty;
                string query = "Insert into Students(FullName, Address, DateOfBirth, Gender, Email, Telephone) values (@FullName, @Address, @DateOfBirth, @Gender, @Email, @Telephone)";
                var parameters = new DynamicParameters();
                parameters.Add("FullName", student.FullName, DbType.String);
                parameters.Add("Address", student.Address, DbType.String);
                parameters.Add("DateOfBirth", student.DateOfBirth, DbType.DateTime);
                parameters.Add("Gender", student.Gender, DbType.String);
                parameters.Add("Email", student.Email, DbType.String);
                parameters.Add("Telephone", student.Telephone, DbType.String);

                using (var connection = _context.CreateConnection())
                {
                    await connection.ExecuteAsync(query, parameters);
                    response = "pass";
                }
                return response;
            }catch(Exception ex) { throw ex; }
        }

        //Get all students
        public async Task<List<Student>> GetAll()
        {
            string query = "SELECT * FROM Students";
            using(var connection = _context.CreateConnection())
            {
                var studentlist = await connection.QueryAsync<Student>(query);
                return studentlist.ToList();
            }
        }

        //Get student by id
        public async Task<Student> GetbyId(int Id)
        {
            string query = "SELECT * FROM Students where Id = @Id";
            using (var connection = _context.CreateConnection())
            {
                var studentlist = await connection.QueryFirstOrDefaultAsync<Student>(query, new {Id});
                return studentlist;
            }
        }

        public async Task<Student> GetByTelephone(string telephone)
        {
            string query = "Select * From Students Where Telephone = @Telephone";
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Student>(query, new { Telephone = telephone });
            }
        }

        //Remove student
        public async Task<string> Remove(int Id)
        {
            string response = string.Empty;
            string query = "Delete FROM Students where Id = @Id";
            using (var connection = _context.CreateConnection())
            {
                var studentlist = await connection.ExecuteAsync(query, new { Id });
                response = "pass";
            }
            return response;
        }

        //Update student
        public async Task<string> Update(Student student, int Id)
        {
            string response = string.Empty;
            string query = "Update Students set Fullname=@Fullname, Address=@Address, DateOfBirth=@DateOfBirth, Gender=@Gender, Email=@Email, Telephone=@Telephone where Id=@Id";
            var parameters = new DynamicParameters();

            parameters.Add("Id", Id, DbType.Int32);
            parameters.Add("FullName", student.FullName, DbType.String);
            parameters.Add("Address", student.Address, DbType.String);
            parameters.Add("DateOfBirth", student.DateOfBirth, DbType.DateTime);
            parameters.Add("Gender", student.Gender, DbType.String);
            parameters.Add("Email", student.Email, DbType.String);
            parameters.Add("Telephone", student.Telephone, DbType.String);

            using (var connection = _context.CreateConnection())
            {
                await connection.ExecuteAsync(query, parameters);
                response = "pass";
            }
            return response;
        }


    }
}
