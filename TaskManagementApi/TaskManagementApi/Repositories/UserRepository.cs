using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using TaskManagementApi.DTOs;
using TaskManagementApi.Models;

namespace TaskManagementApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefultConnection");
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT UserID,UserName,Email FROM Users";
                SqlCommand cmd = new SqlCommand(query,con );
                con .Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new User
                    {
                       UserID = (int)reader["UserID"],
                       UserName = reader["UserName"].ToString(),
                       Email = reader["Email"].ToString(),
                    });
                }

                
            }
            return users;
        }

        public User GetUserByID(int id)
        {
            User user = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Users WHERE UserId=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    user = new User
                    {
                        UserID = Convert.ToInt32(reader["UserID"]),
                        UserName = reader["UserName"].ToString(),
                        Email = reader["Email"].ToString()
                    };
                }
            }

            return user;
        }

        public bool AddUser(User user)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Users(UserName,Email)
                         VALUES(@UserName,@Email)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@Email", user.Email);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }




        public bool UserExists(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE UserID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }

        public bool EmailExists(string email)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Email=@Email";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }

        public UserWithTasksDto GetUserWithTasks(int id)
        {
            UserWithTasksDto user = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"
                      SELECT u.UserID, u.UserName, u.Email,
                        t.TaskID, t.Title, t.Description,
                        t.Status, t.CreatedDate
                        FROM Users u
                        LEFT JOIN Tasks t
                        ON u.UserID = t.UserID
                        WHERE u.UserID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (user == null)
                    {
                        user = new UserWithTasksDto
                        {
                            UserID = Convert.ToInt32(reader["UserID"]),
                            UserName = reader["UserName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Tasks = new List<TaskItemResponseDto>()
                        };
                    }

                    if (reader["TaskID"] != DBNull.Value)
                    {
                        user.Tasks.Add(new TaskItemResponseDto
                        {
                            TaskID = Convert.ToInt32(reader["TaskID"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            Status = reader["Status"].ToString(),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            UserID = user.UserID,
                            UserName = user.UserName
                        });
                    }
                }
            }

            return user;
        }
    }
}
