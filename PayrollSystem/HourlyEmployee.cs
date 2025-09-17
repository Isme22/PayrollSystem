using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PayrollSystem
{
    public class HourlyEmployee : Employee
    {
        public decimal HourlyRate { get; set; }
        public decimal HoursWorked { get; set; }

        public override decimal CalculatePay()
        {
            if (HoursWorked <= 40)
                return HourlyRate * HoursWorked;
            else
                return (HourlyRate * 40) + (HourlyRate * 1.5m * (HoursWorked - 40));
        }

        public override string GetPayDetails()
        {
            if (HoursWorked <= 40)
                return $"Pago = sueldoPorHora ({HourlyRate:C2}) x horasTrabajadas ({HoursWorked}) = {CalculatePay():C2}";
            else
                return $"Pago =  {CalculatePay():C2}";
        }

        public override string EmployeeType => "Por Horas";
    }
}