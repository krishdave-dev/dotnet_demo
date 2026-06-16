using Microsoft.AspNetCore.Mvc;
using MyWebConsoleApp.Models;
using Microsoft.Data.SqlClient;

namespace MyWebConsoleApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly string _connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=UserDb;Integrated Security=True;Pooling=False;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Name=vscode-mssql;Application Intent=ReadWrite;Command Timeout=30";

        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            var users = new List<User>();
            string query = "select id, username, email from [dbo].[user_details]";

            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                using(SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using(SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Email = reader.GetString(2)
                            });
                        }
                    }
                }
            }
            return Ok(users);
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            string query = "select id, username, email from [dbo].[user_details] where id = @Id ";

            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                using(SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id",id);
                    conn.Open();

                    using(SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var user = new User
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Email = reader.GetString(2)
                            };
                            return Ok(user);
                        }
                    }
                }
            }
            return NotFound($"User with ID {id} not found.");
        }

        [HttpPost]
        public ActionResult CreateUser([FromBody] User newUser)
        {
            string query = "insert into [dbo].[user_details](username, email) values(@Name, @Email)";

            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                using(SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", newUser.Name);
                    cmd.Parameters.AddWithValue("@Email",newUser.Email);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return StatusCode(201, "User Created Successfully");
        }

        [HttpPut("{id}")]
        public ActionResult UpdateUser(int id, [FromBody] User updateduser)
        {
            string query = "update [dbo].[user_details] set username = @Name, email = @Email where id = @Id";
            using(SqlConnection conn = new SqlConnection(_connectionString))
            {
                using(SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name",updateduser.Name);
                    cmd.Parameters.AddWithValue("@Email", updateduser.Email);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if(rowsAffected == 0)  return NotFound($"User with ID {id} not exists");
                }
            }
            return Ok("user updated successfully. ");
        }

         [HttpDelete("{id}")]
        public ActionResult DeleteUser(int id)
        {
            string query = "DELETE FROM [dbo].[user_details] WHERE id = @Id";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0) return NotFound($"User with ID {id} not found.");
                }
            }
            return Ok("User deleted successfully.");
        }
    }


}