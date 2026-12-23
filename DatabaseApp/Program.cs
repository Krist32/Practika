using Microsoft.Data.SqlClient;

string? connStr = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
if (string.IsNullOrWhiteSpace(connStr))
{
    Console.WriteLine("Переменная PRACTICE_DB_CONNECTION не задана.");
    return;
}


async Task Task28_SelectAsync(string connectionString)
{
    try
    {
        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(
            "SELECT EmployeeName, Salary FROM Employees ORDER BY EmployeeId", conn);

        await using var reader = await cmd.ExecuteReaderAsync();

        Console.WriteLine("=== Task 28: Employees ===");
        while (await reader.ReadAsync())
        {
            string name = reader.GetString(0);
            decimal salary = reader.GetDecimal(1);
            Console.WriteLine($"{name} — {salary:F2}");
        }
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"SQL ошибка (Task 28): {ex.Message}");
    }
}


async Task Task29_AddEmployeeAsync(string connectionString, string name, decimal salary, int deptId)
{
    try
    {
        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        const string sql = @"
INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId)
VALUES (@name, @salary, GETDATE(), @deptId);
SELECT SCOPE_IDENTITY();";

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@salary", salary);
        cmd.Parameters.AddWithValue("@deptId", deptId);

        object? idObj = await cmd.ExecuteScalarAsync();
        int newId = Convert.ToInt32(idObj);

        Console.WriteLine($"=== Task 29: добавлен сотрудник ===");
        Console.WriteLine($"EmployeeId = {newId}");


        await using var checkCmd = new SqlCommand(
            "SELECT EmployeeId, EmployeeName, Salary, DepartmentId FROM Employees WHERE EmployeeId = @id", conn);
        checkCmd.Parameters.AddWithValue("@id", newId);

        await using var reader = await checkCmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            Console.WriteLine($"Подтверждение: {reader.GetInt32(0)} — {reader.GetString(1)} — {reader.GetDecimal(2):F2} — Dept {reader.GetInt32(3)}");
        }
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"SQL ошибка (Task 29): {ex.Message}");
        Console.WriteLine($"Number: {ex.Number}");
    }
}

async Task Task30_DepartmentReportAsync(string connectionString)
{
    try
    {
        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        const string sql = @"
SELECT d.DepartmentName,
       COUNT(e.EmployeeId) AS EmpCount,
       AVG(e.Salary) AS AvgSalary
FROM Departments d
LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
GROUP BY d.DepartmentName
ORDER BY d.DepartmentName;";

        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        Console.WriteLine("=== Task 30: отчёт по отделам ===");
        Console.WriteLine($"{"Отдел",-20}{"Сотрудников",12}{"Средняя ЗП",15}");

        bool hasRows = false;
        while (await reader.ReadAsync())
        {
            hasRows = true;
            string dept = reader.GetString(0);
            int count = reader.GetInt32(1);
            decimal avg = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2);
            Console.WriteLine($"{dept,-20}{count,12}{avg,15:F2}");
        }

        if (!hasRows)
            Console.WriteLine("Нет данных для отчёта.");
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"SQL ошибка (Task 30): {ex.Message}");
    }
}

await Task28_SelectAsync(connStr);
await Task29_AddEmployeeAsync(connStr, "Тестовый Сотрудник", 50000m, 1);
await Task30_DepartmentReportAsync(connStr);