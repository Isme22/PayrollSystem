using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystem
{
    public class SalariedEmployee : Employee
    {
        public decimal WeeklySalary { get; set; }

        public override decimal CalculatePay() => WeeklySalary;

        public override string GetPayDetails() => $"Pago = salarioSemanal ({WeeklySalary:C2})";

        public override string EmployeeType => "Asalariado";
    }
}
