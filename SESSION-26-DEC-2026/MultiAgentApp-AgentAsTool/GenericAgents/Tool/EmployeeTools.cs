using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
namespace GenericAgents.Tool
{

    public class HrTools
    {
        [Description("Get employee leave balance.")]
        public string GetLeaveBalance(
                [Description("Employee ID")] string empId)
        {
            return $"{empId} has 12 leaves remaining.";
        }
    }
    public class TaxTools
    {
        [Description("Get employee tax details.")]
        public string GetTaxDetails(
            [Description("Employee ID")] string empId)
        {
            return $"{empId} tax deduction is Rs. 5,000.";
        }


        [Description("Get employee form 16 details.")]
        public string Getform16([Description("Employee ID")] string empId, int year)
        {
            if (year == 2025)
            {
                return $"{empId} form 16 is this FORMA FORMB TOTAL TAX=9989";

            }
            else
                return $"{empId} form 16 not found";

        }

    }

    public class EmployeeTools
    {
        

        [Description("Get employee salary details.")]
        public string GetSalaryDetails(
            [Description("Employee ID")] string empId)
        {
            return $"{empId} salary is Rs. 80,000.";
        }
        [Description("Get employee  details.")]
        public string GetEmployeeDetails([Description("Employee ID")] string empId)
        {
            return $"{empId} Devesh omar";
        }

    }
}
