using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystem
{
    public class BasePlusCommissionEmployee : Employee
    {
        public decimal GrossSales { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal BaseSalary { get; set; }

        public override decimal CalculatePay() => (GrossSales * CommissionRate) + BaseSalary + (BaseSalary * 0.10m);

        public override string GetPayDetails() => $"Pago = {CalculatePay():C2}";

        public override string EmployeeType => "Asalariado por Comisión";
    }
}