
using System.Text.Json;

public static class EmployeeDataStore
{
    private static List<Employee> employees = new();

    public static void Load()
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory+"data\\",
            "empdata.json"
        );

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "Employee JSON file not found.", filePath
            );
        }

        string json = File.ReadAllText(filePath);

        var data = JsonSerializer.Deserialize<EmployeeData>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        );

        employees = data?.Employees ?? new List<Employee>();

        Console.WriteLine(
            $"Employee records loaded: {employees.Count}"
        );
    }

    public static Employee? GetEmployee(int employeeId)
    {
        return employees.FirstOrDefault(
            e => e.EmployeeId == employeeId
        );
    }
}
