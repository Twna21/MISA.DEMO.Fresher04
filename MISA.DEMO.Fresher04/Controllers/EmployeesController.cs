using Dapper;
using Microsoft.AspNetCore.Mvc;
using MISA.DEMO.Fresher04.Model;
using MySqlConnector;

namespace MISA.DEMO.Fresher04.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly string connectionString;
        private MySqlConnection sqlConnector;

        public EmployeesController(IConfiguration config)
        {
            connectionString = config.GetConnectionString("MISA_DEMO");
        }
        [HttpGet]
        public IActionResult Get()
        {
            using (sqlConnector = new MySqlConnection(connectionString))
            {
                var sql = $"SELECT * FROM employee";

                var data = sqlConnector.Query<Employee>(sql);
                return Ok(data);
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(string? id)
        {
            using (sqlConnector = new MySqlConnection(connectionString))
            {
                var sql = $"SELECT * FROM employee WHERE employee_id = @id";

                // khai báo tham số 
                var parameters = new DynamicParameters();
                parameters.Add("@id", id);

                var data = sqlConnector.QueryFirstOrDefault<Employee>(sql, param: parameters);
                return Ok(data);
            }
        }


        [HttpPost]
        public IActionResult Post([FromBody] Employee employee)
        {
            using (sqlConnector = new MySqlConnection(connectionString))
            {
                var sql = $"INSERT INTO employee (employee_id, employee_code, full_name, date_of_birth) " +
                          $"VALUES (@EmployeeId, @EmployeeCode, @FullName, @DateOfBirth)";
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", Guid.NewGuid());
                parameters.Add("@EmployeeCode", employee.EmployeeCode);
                parameters.Add("@FullName", employee.FullName);
                parameters.Add("@DateOfBirth", employee.DateOfBirth);
                var rowsAffect = sqlConnector.Execute(sql, param: parameters);
                return Ok(rowsAffect);
            }
        }
    }
}
