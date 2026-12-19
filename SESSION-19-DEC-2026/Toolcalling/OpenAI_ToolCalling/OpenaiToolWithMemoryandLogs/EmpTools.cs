
using System.ComponentModel;

public static class EmployeeDataTools
{
    [Description("Get the leave balance of an employee using employee ID.")]
    public static string GetLeaveBalance(int employeeId)
    {
        Console.WriteLine(
            "\nC# Method Executed: GetLeaveBalance"
        );

        var employee =
            EmployeeDataStore.GetEmployee(employeeId);

        if (employee == null)
            return $"Employee {employeeId} not found.";

        return $"Employee {employee.Name} has {employee.LeaveBalance} leave days remaining.";
    }

    [Description("Get the salary details of an employee using employee ID.")]
    public static string GetSalaryDetails(int employeeId)
    {
        Console.WriteLine(
            "\nC# Method Executed: GetSalaryDetails"
        );

        var employee =
            EmployeeDataStore.GetEmployee(employeeId);

        if (employee == null)
            return $"Employee {employeeId} not found.";

        return $"Employee: {employee.Name}, Salary: INR {employee.Salary:N0}.";
    }

    [Description("Get the basic details of an employee using employee ID.")]
    public static string GetEmployeeDetails(int employeeId)
    {
        Console.WriteLine(
            "\nC# Method Executed: GetEmployeeDetails"
        );

        var employee =
            EmployeeDataStore.GetEmployee(employeeId);

        if (employee == null)
            return $"Employee {employeeId} not found.";

        return $"Employee ID: {employee.EmployeeId}, Name: {employee.Name}, Department: {employee.Department}, Designation: {employee.Designation}, Email: {employee.Email}.";
    }
}
