using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystem
{
    public class CommissionEmployee : Employee
    {
        public decimal GrossSales { get; set; }
        public decimal CommissionRate { get; set; }

        public override decimal CalculatePay() => GrossSales * CommissionRate;

        public override string GetPayDetails() => $"Pago =  {CalculatePay():C2}";

        public override string EmployeeType => "Por Comisión";
    }
}