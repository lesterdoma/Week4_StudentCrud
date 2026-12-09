using Microsoft.Data.SqlClient;
using System.Data;

namespace Week4_StudentCrud;

public class StudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // CREATE
    public int Add(Student s)
    {
        const string sql =
            "INSERT INTO Students (FullName, Course, YearLevel) " +
            "VALUES (@name, @course, @year); SELECT SCOPE_IDENTITY();";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);

        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = s.FullName;
        cmd.Parameters.Add("@course", SqlDbType.NVarChar, 20).Value = s.Course;
        cmd.Parameters.Add("@year", SqlDbType.Int).Value = s.YearLevel;

        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    // READ
    public List<Student> GetAll()
    {
        const string sql =
            "SELECT StudentId, FullName, Course, YearLevel FROM Students ORDER BY StudentId";
        var list = new List<Student>();

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Student
            {
                StudentId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Course = reader.GetString(2),
                YearLevel = reader.GetInt32(3)
            });
        }
        return list;
    }

    // UPDATE: targets ONE row by primary key
    public bool Update(Student s)
    {
        const string sql =
            "UPDATE Students SET FullName=@name, Course=@course, YearLevel=@year " +
            "WHERE StudentId=@id";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);

        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = s.FullName;
        cmd.Parameters.Add("@course", SqlDbType.NVarChar, 20).Value = s.Course;
        cmd.Parameters.Add("@year", SqlDbType.Int).Value = s.YearLevel;
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = s.StudentId;

        conn.Open();
        return cmd.ExecuteNonQuery() == 1;   // affected row count check
    }

    // DELETE: targets ONE row by primary key
    public bool Delete(int studentId)
    {
        const string sql = "DELETE FROM Students WHERE StudentId=@id";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = studentId;

        conn.Open();
        return cmd.ExecuteNonQuery() == 1;
    }
}