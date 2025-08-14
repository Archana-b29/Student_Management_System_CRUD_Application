using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.API.Data;
using StudentManagementSystem.API.Models;
using System.Data;

namespace StudentManagementSystem.API.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            var students = new List<Student>();

            using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "sp_GetAllStudents";
            command.CommandType = CommandType.StoredProcedure;

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                students.Add(new Student
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name"),
                    Age = reader.GetInt32("Age"),
                    Grade = reader.GetString("Grade"),
                    Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                    CreatedDate = reader.GetDateTime("CreatedDate"),
                    UpdatedDate = reader.GetDateTime("UpdatedDate")
                });
            }

            return students;
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "sp_GetStudentById";
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@Id", id));

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Student
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name"),
                    Age = reader.GetInt32("Age"),
                    Grade = reader.GetString("Grade"),
                    Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                    CreatedDate = reader.GetDateTime("CreatedDate"),
                    UpdatedDate = reader.GetDateTime("UpdatedDate")
                };
            }

            return null;
        }

        public async Task<int> CreateStudentAsync(Student student)
        {
            using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "sp_CreateStudent";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@Name", student.Name));
            command.Parameters.Add(new SqlParameter("@Age", student.Age));
            command.Parameters.Add(new SqlParameter("@Grade", student.Grade));
            command.Parameters.Add(new SqlParameter("@Email", (object?)student.Email ?? DBNull.Value));

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateStudentAsync(int id, Student student)
        {
            using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "sp_UpdateStudent";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@Id", id));
            command.Parameters.Add(new SqlParameter("@Name", student.Name));
            command.Parameters.Add(new SqlParameter("@Age", student.Age));
            command.Parameters.Add(new SqlParameter("@Grade", student.Grade));
            command.Parameters.Add(new SqlParameter("@Email", (object?)student.Email ?? DBNull.Value));

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "sp_DeleteStudent";
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@Id", id));

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> StudentExistsAsync(int id)
        {
            return await _context.Students.AnyAsync(s => s.Id == id);
        }
    }
}