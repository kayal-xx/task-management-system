using Microsoft.Data.SqlClient;
using TaskManagementApi.DTOs;
using TaskManagementApi.Models;

namespace TaskManagementApi.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        public List<TaskItemResponseDto> GetAllTasks()
        {
            List<TaskItemResponseDto> tasks = new();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"SELECT t.TaskID,t.Title,t.Description,
                         t.Status,t.CreatedDate,
                         u.UserID,u.UserName
                         FROM Tasks t
                         INNER JOIN Users u
                         ON t.UserID=u.UserID";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    tasks.Add(new TaskItemResponseDto
                    {
                        TaskID = Convert.ToInt32(reader["TaskID"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        Status = reader["Status"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                        UserID = Convert.ToInt32(reader["UserID"]),
                        UserName = reader["UserName"].ToString()
                    });
                }
            }

            return tasks;
        }

        public TaskItemResponseDto GetTaskByID(int id)
        {
            TaskItemResponseDto task = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"SELECT t.*,u.UserName
                         FROM Tasks t
                         INNER JOIN Users u
                         ON t.UserID=u.UserID
                         WHERE TaskID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    task = new TaskItemResponseDto
                    {
                        TaskID = Convert.ToInt32(reader["TaskID"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        Status = reader["Status"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                        UserID = Convert.ToInt32(reader["UserID"]),
                        UserName = reader["UserName"].ToString()
                    };
                }
            }

            return task;
        }

        public bool AddTask(TaskItem task)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Tasks
                        (Title,Description,Status,CreatedDate,UserID)
                        VALUES
                        (@Title,@Description,@Status,@CreatedDate,@UserID)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Title", task.Title);
                cmd.Parameters.AddWithValue("@Description", task.Description);
                cmd.Parameters.AddWithValue("@Status", task.Status);
                cmd.Parameters.AddWithValue("@CreatedDate", task.CreatedDate);
                cmd.Parameters.AddWithValue("@UserID", task.UserID);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool UpdateTask(TaskItem task)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Tasks
                         SET Title=@Title,
                             Description=@Description,
                             Status=@Status,
                             UserID=@UserID
                         WHERE TaskID=@TaskID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
                cmd.Parameters.AddWithValue("@Title", task.Title);
                cmd.Parameters.AddWithValue("@Description", task.Description);
                cmd.Parameters.AddWithValue("@Status", task.Status);
                cmd.Parameters.AddWithValue("@UserID", task.UserID);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool DeleteTask(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Tasks WHERE TaskID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool ChangeStatus(int id, string status)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE Tasks
                         SET Status=@Status
                         WHERE TaskID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public List<TaskItemResponseDto> SearchTasks(string title)
        {
            List<TaskItemResponseDto> tasks = new();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"SELECT t.*,u.UserName
                         FROM Tasks t
                         INNER JOIN Users u
                         ON t.UserID=u.UserID
                         WHERE Title LIKE @Title";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Title", "%" + title + "%");

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    tasks.Add(new TaskItemResponseDto
                    {
                        TaskID = Convert.ToInt32(reader["TaskID"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        Status = reader["Status"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                        UserID = Convert.ToInt32(reader["UserID"]),
                        UserName = reader["UserName"].ToString()
                    });
                }
            }

            return tasks;
        }

        public bool TaskExists(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Tasks WHERE TaskID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }
    }
}