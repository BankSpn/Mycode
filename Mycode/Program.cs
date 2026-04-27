using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

string connStr = "Server=BANK\\SQLEXPRESS;Database=CompanyDB;Trusted_Connection=True;TrustServerCertificate=True;";

app.MapPost("/add-employee", (Employee emp) =>
{
    if (string.IsNullOrWhiteSpace(emp.FullName) || string.IsNullOrWhiteSpace(emp.Position))
    {
        return Results.BadRequest(new { message = "กรุณากรอกข้อมูลให้ครบทุกช่อง!" });
    }

    using var conn = new SqlConnection(connStr);
    string sql = "INSERT INTO Employees (FullName, Position) VALUES (@name, @role)";
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@name", emp.FullName);
    cmd.Parameters.AddWithValue("@role", emp.Position);

    conn.Open();
    cmd.ExecuteNonQuery();

    return Results.Ok(new { message = $"บันทึกคุณ {emp.FullName} เรียบร้อยแล้ว!" });
});

app.MapGet("/get-employees", () =>
{
    var employees = new List<Employee>();
    using var conn = new SqlConnection(connStr);
    const string sql = "SELECT Id, FullName, Position FROM Employees";

    using var cmd = new SqlCommand(sql, conn);
    conn.Open();
    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        employees.Add(new Employee(
            (int)reader["Id"],
            reader["FullName"]?.ToString() ?? "",
            reader["Position"]?.ToString() ?? ""
        ));
    }

    return Results.Ok(employees);
});

app.MapDelete("/delete-employee/{id}", (int id) =>
{
    using var conn = new SqlConnection(connStr);
    string sql = "DELETE FROM Employees WHERE Id = @id";
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@id", id);

    conn.Open();
    int rows = cmd.ExecuteNonQuery();

    return rows > 0
        ? Results.Ok(new { message = "ลบข้อมูลเรียบร้อย" })
        : Results.NotFound(new { message = "ไม่พบรหัสพนักงานนี้" });
});

app.Run();

public record Employee(int? Id, string FullName, string Position);