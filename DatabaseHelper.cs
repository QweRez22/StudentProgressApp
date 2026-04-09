using System;
using System.Data;
using System.Data.SqlClient;

public static class DatabaseHelper
{
    private static string connectionString = @"Data Source=localhost;Initial Catalog=StudentProgress;Integrated Security=True";
    public static DataTable GetStudentById(int studentId)
    {
        string query = @"
        SELECT s.ID, s.Фамилия, s.Имя, s.Отчество, 
               s.Группа_id, s.Форма_обучения_id, s.Год_поступления
        FROM Студенты s
        WHERE s.ID = @id";
        SqlParameter[] parameters = { new SqlParameter("@id", studentId) };
        return ExecuteQuery(query, parameters);
    }

    private static DataTable ExecuteQuery(string query, SqlParameter[] parameters)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }

   
    
    public static DataTable GetStudents()
    {
        string query = @"
            SELECT s.ID, s.Фамилия, s.Имя, s.Отчество, 
                   g.Группа, fo.Форма_обучения, s.Год_поступления
            FROM Студенты s
            JOIN Группа g ON s.Группа_id = g.ID
            JOIN Форма_обучения fo ON s.Форма_обучения_id = fo.ID";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // Добавить студента
    public static void AddStudent(string lastName, string firstName, string middleName,
                                   int groupId, int studyFormId, int year)
    {
        string query = @"INSERT INTO Студенты (Фамилия, Имя, Отчество, Группа_id, Форма_обучения_id, Год_поступления)
                         VALUES (@ln, @fn, @mn, @gid, @sfid, @year)";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ln", lastName);
            cmd.Parameters.AddWithValue("@fn", firstName);
            cmd.Parameters.AddWithValue("@mn", middleName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@gid", groupId);
            cmd.Parameters.AddWithValue("@sfid", studyFormId);
            cmd.Parameters.AddWithValue("@year", year);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // Обновить студента
    public static void UpdateStudent(int id, string lastName, string firstName, string middleName,
                                      int groupId, int studyFormId, int year)
    {
        string query = @"UPDATE Студенты SET Фамилия=@ln, Имя=@fn, Отчество=@mn, 
                         Группа_id=@gid, Форма_обучения_id=@sfid, Год_поступления=@year
                         WHERE ID=@id";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@ln", lastName);
            cmd.Parameters.AddWithValue("@fn", firstName);
            cmd.Parameters.AddWithValue("@mn", middleName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@gid", groupId);
            cmd.Parameters.AddWithValue("@sfid", studyFormId);
            cmd.Parameters.AddWithValue("@year", year);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // Удалить студента
    public static void DeleteStudent(int id)
    {
        string query = "DELETE FROM Студенты WHERE ID = @id";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
    public static void DeleteGradesByStudent(int studentId)
    {
        string query = "DELETE FROM Успеваемость WHERE Студент_id = @id";
        ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@id", studentId) });
    }

    private static void ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Получить список групп для ComboBox
    public static DataTable GetGroups()
    {
        string query = "SELECT ID, Группа FROM Группа";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    // Получить список форм обучения для ComboBox
    public static DataTable GetStudyForms()
    {
        string query = "SELECT ID, Форма_обучения FROM Форма_обучения";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
    public static bool StudentHasGrades(int studentId)
    {
        string query = "SELECT COUNT(*) FROM Успеваемость WHERE Студент_id = @id";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", studentId);
            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }
    }
}