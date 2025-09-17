using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystem
{
        public abstract class Employee
        {
            public string? FirstName { get; set; }
            public string LastName { get; set; } = string.Empty;
            public string SSN { get; set; } = string.Empty;

            public abstract decimal CalculatePay();

            public virtual string GetPayDetails() => $"Pago semanal: {CalculatePay():C2}";

            public abstract string EmployeeType { get; }

            public virtual string FullName => string.IsNullOrEmpty(FirstName) ? LastName : $"{FirstName} {LastName}";
        }
    
}

