using finalProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace finalProject.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class getnameController : ControllerBase
    {
        [HttpGet("{cat}")]
        public IEnumerable<allUsers> Get(string cat)
        {
            List<allUsers> li = new List<allUsers>();

            var builder = WebApplication.CreateBuilder();
            string conStr = builder.Configuration.GetConnectionString("finalProjectContext");
            SqlConnection conn1 = new SqlConnection(conStr);

            string sql;
            sql = "SELECT * FROM usersaccounts WHERE role = '" + cat + "' ";

            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();

            SqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
            {
                li.Add(new allUsers
                {
                    name = (string)reader["name"],
                    pass = (string)reader["pass"],
                    role = (string)reader["role"]
                });
            }

            conn1.Close();
            return li;
        }
    }
}

