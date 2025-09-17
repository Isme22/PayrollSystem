using System;
using System.Collections.Generic;
using System.Linq;

namespace PayrollSystem
{
    class Program
    {
        private static readonly List<Employee> Employees = new();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Sistema de Nómina - Gestión de Pagos Semanales ===");
            Console.WriteLine("Selecciona una opción del menú.\n");

            while (true)
            {
                Console.WriteLine("Menú Principal:");
                Console.WriteLine("1. Agregar Empleado");
                Console.WriteLine("2. Actualizar Empleado");
                Console.WriteLine("3. Generar Reporte Semanal");
                Console.WriteLine("4. Salir");
                Console.Write("Selecciona una opción (1-4): ");

                string? option = Console.ReadLine()?.Trim();

                switch (option)
                {
                    case "1":
                        AddEmployee();
                        break;
                    case "2":
                        UpdateEmployee();
                        break;
                    case "3":
                        GenerateReport();
                        break;
                    case "4":
                        Console.WriteLine("¡Gracias por usar el Sistema de Nómina!");
                        return;
                    default:
                        Console.WriteLine("Opción inválida. Intenta de nuevo.\n");
                        break;
                }
            }
        }

        private static void AddEmployee()
        {
            Console.WriteLine("\n--- Agregar Nuevo Empleado ---");
            Console.Write("Tipo de Empleado (1: Asalariado, 2: Por Horas, 3: Por Comisión, 4: Asalariado por Comisión): ");
            string? typeInput = Console.ReadLine()?.Trim();

            Employee? employee = typeInput switch
            {
                "1" => CreateSalariedEmployee(),
                "2" => CreateHourlyEmployee(),
                "3" => CreateCommissionEmployee(),
                "4" => CreateBasePlusCommissionEmployee(),
                _ => null
            };

            if (employee != null)
            {
                if (Employees.Any(e => e.SSN == employee.SSN))
                {
                    Console.WriteLine("Error: SSN ya existe. No se agregó el empleado.\n");
                    return;
                }

                Employees.Add(employee);
                Console.WriteLine($"Empleado {employee.FullName} agregado exitosamente.\n");
            }
            else
            {
                Console.WriteLine("Tipo inválido. Intenta de nuevo.\n");
            }
        }

        private static SalariedEmployee CreateSalariedEmployee()
        {
            var emp = new SalariedEmployee();
            PromptCommonFields(emp, promptFirstName: true);
            Console.Write("Salario Semanal: $");
            if (decimal.TryParse(Console.ReadLine(), out decimal salary))
                emp.WeeklySalary = salary;
            else
            {
                Console.WriteLine("Entrada inválida. Usando 0.");
                emp.WeeklySalary = 0;
            }
            return emp;
        }

        private static HourlyEmployee CreateHourlyEmployee()
        {
            var emp = new HourlyEmployee();
            PromptCommonFields(emp, promptFirstName: false);
            Console.Write("Sueldo por Hora: $");
            if (decimal.TryParse(Console.ReadLine(), out decimal rate))
                emp.HourlyRate = rate;
            else
            {
                Console.WriteLine("Entrada inválida. Usando 0.");
                emp.HourlyRate = 0;
            }
            Console.Write("Horas Trabajadas (semanales): ");
            if (decimal.TryParse(Console.ReadLine(), out decimal hours))
                emp.HoursWorked = hours;
            else
            {
                Console.WriteLine("Entrada inválida. Usando 0.");
                emp.HoursWorked = 0;
            }
            return emp;
        }

        private static CommissionEmployee CreateCommissionEmployee()
        {
            var emp = new CommissionEmployee();
            PromptCommonFields(emp, promptFirstName: true);
            Console.Write("Ventas Brutas (semanales): $");
            if (decimal.TryParse(Console.ReadLine(), out decimal sales))
                emp.GrossSales = sales;
            else
            {
                Console.WriteLine("Entrada inválida. Usando 0.");
                emp.GrossSales = 0;
            }
            Console.Write("Tarifa de Comisión (e.g., 0.05 para 5%): ");
            if (decimal.TryParse(Console.ReadLine(), out decimal rate))
                emp.CommissionRate = rate;
            else
            {
                Console.WriteLine("Entrada inválida. Usando 0.");
                emp.CommissionRate = 0;
            }
            return emp;
        }

        private static BasePlusCommissionEmployee CreateBasePlusCommissionEmployee()
        {
            var emp = new BasePlusCommissionEmployee();
            PromptCommonFields(emp, promptFirstName: true);
            Console.Write("Ventas Brutas (semanales): $");
            if (decimal.TryParse(Console.ReadLine(), out decimal sales))
                emp.GrossSales = sales;
            else
            {
                Console.WriteLine("Entrada inválida. Usando 0.");
                emp.GrossSales = 0;
            }
            Console.Write("Tarifa de Comisión (e.g., 0.05 para 5%): ");
            if (decimal.TryParse(Console.ReadLine(), out decimal commRate))
                emp.CommissionRate = commRate;
            else
            {
                Console.WriteLine("Entrada inválida. Usando 0.");
                emp.CommissionRate = 0;
            }
            Console.Write("Salario Base: $");
            if (decimal.TryParse(Console.ReadLine(), out decimal baseSalary))
                emp.BaseSalary = baseSalary;
            else
            {
                Console.WriteLine("Entrada inválida. Usando 0.");
                emp.BaseSalary = 0;
            }
            return emp;
        }

        private static void PromptCommonFields(Employee emp, bool promptFirstName)
        {
            if (promptFirstName)
            {
                Console.Write("Primer Nombre: ");
                emp.FirstName = Console.ReadLine()?.Trim();
            }
            Console.Write("Apellido Paterno: ");
            emp.LastName = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.Write("Número de Seguro Social (SSN): ");
            emp.SSN = Console.ReadLine()?.Trim() ?? string.Empty;
        }

        private static void UpdateEmployee()
        {
            if (!Employees.Any())
            {
                Console.WriteLine("No hay empleados para actualizar.\n");
                return;
            }

            Console.Write("Ingresa SSN del empleado a actualizar: ");
            string? ssn = Console.ReadLine()?.Trim();

            var employee = Employees.FirstOrDefault(e => e.SSN == ssn);
            if (employee == null)
            {
                Console.WriteLine("Empleado no encontrado.\n");
                return;
            }

            Console.WriteLine($"\nActualizando: {employee.FullName} ({employee.EmployeeType})");
            Console.WriteLine("Presiona Enter para mantener valor actual, o ingresa nuevo:");

            bool hasFirstName = employee is not HourlyEmployee;
            if (hasFirstName)
            {
                Console.Write($"Primer Nombre [{employee.FirstName}]: ");
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input)) employee.FirstName = input;
            }

            Console.Write($"Apellido Paterno [{employee.LastName}]: ");
            string? inputLast = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(inputLast)) employee.LastName = inputLast;

            switch (employee)
            {
                case SalariedEmployee sal:
                    Console.Write($"Salario Semanal [{sal.WeeklySalary:C2}]: $");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newSal)) sal.WeeklySalary = newSal;
                    break;
                case HourlyEmployee hour:
                    Console.Write($"Sueldo por Hora [{hour.HourlyRate:C2}]: $");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newRate)) hour.HourlyRate = newRate;
                    Console.Write($"Horas Trabajadas [{hour.HoursWorked}]: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newHours)) hour.HoursWorked = newHours;
                    break;
                case CommissionEmployee comm:
                    Console.Write($"Ventas Brutas [{comm.GrossSales:C2}]: $");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newSales)) comm.GrossSales = newSales;
                    Console.Write($"Tarifa Comisión [{comm.CommissionRate:P2}]: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newCommRate)) comm.CommissionRate = newCommRate;
                    break;
                case BasePlusCommissionEmployee baseComm:
                    Console.Write($"Ventas Brutas [{baseComm.GrossSales:C2}]: $");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newSales2)) baseComm.GrossSales = newSales2;
                    Console.Write($"Tarifa Comisión [{baseComm.CommissionRate:P2}]: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newCommRate2)) baseComm.CommissionRate = newCommRate2;
                    Console.Write($"Salario Base [{baseComm.BaseSalary:C2}]: $");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newBase)) baseComm.BaseSalary = newBase;
                    break;
            }

            Console.WriteLine("Empleado actualizado exitosamente.\n");
        }

        private static void GenerateReport()
        {
            if (!Employees.Any())
            {
                Console.WriteLine("No hay empleados para reportar.\n");
                return;
            }

            Console.WriteLine("\n=== Reporte Semanal de Pagos ===\n");
            decimal totalPay = 0;

            foreach (var emp in Employees)
            {
                Console.WriteLine($"\nEmpleado: {emp.FullName} (SSN: {emp.SSN})");
                Console.WriteLine($"Tipo de Contrato: {emp.EmployeeType}");
                Console.WriteLine(emp.GetPayDetails());
                totalPay += emp.CalculatePay();
            }

            Console.WriteLine($"\nTotal de Pagos Semanales: {totalPay:C2}\n");
            Console.WriteLine("=== Fin del Reporte ===\n");
        }
    }
}


//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace PayrollSystem
//{
//    public abstract class Employee
//    {
//        //PROPIEDADES
//        public string? FirstName { get; set; }
//        public string LastName { get; set; } = string.Empty;
//        public string SSN { get; set; } = string.Empty;
//        //METODOS
//        public abstract decimal CalculatePay();

//        public virtual string GetPayDetails() => $"Pago semanal: {CalculatePay():C2}";

//        public abstract string EmployeeType { get; }

//        public virtual string FullName => string.IsNullOrEmpty(FirstName) ? LastName : $"{FirstName} {LastName}";
//    }

//    public class SalariedEmployee : Employee
//    {
//        public decimal WeeklySalary { get; set; }

//        public override decimal CalculatePay() => WeeklySalary;

//        public override string GetPayDetails() => $"Pago = salarioSemanal ({WeeklySalary:C2})";

//        public override string EmployeeType => "Asalariado";
//    }

//    public class HourlyEmployee : Employee
//    {
//        public decimal HourlyRate { get; set; }
//        public decimal HoursWorked { get; set; }

//        public override decimal CalculatePay()
//        {
//            if (HoursWorked <= 40)
//                return HourlyRate * HoursWorked;
//            else
//                return (HourlyRate * 40) + (HourlyRate * 1.5m * (HoursWorked - 40));
//        }

//        public override string GetPayDetails()
//        {
//            if (HoursWorked <= 40)
//                return $"Pago = {CalculatePay():C2}";
//            else
//                return $"Pago = {CalculatePay():C2}";
//        }

//        public override string EmployeeType => "Por Horas";
//    }

//    public class CommissionEmployee : Employee
//    {
//        public decimal GrossSales { get; set; }
//        public decimal CommissionRate { get; set; }

//        public override decimal CalculatePay() => GrossSales * CommissionRate;

//        public override string GetPayDetails() => $"Pago = {CalculatePay():C2}";

//        public override string EmployeeType => "Por Comisión";
//    }

//    public class BasePlusCommissionEmployee : Employee
//    {
//        public decimal GrossSales { get; set; }
//        public decimal CommissionRate { get; set; }
//        public decimal BaseSalary { get; set; }

//        public override decimal CalculatePay() => (GrossSales * CommissionRate) + BaseSalary + (BaseSalary * 0.10m);

//        public override string GetPayDetails() => $"Pago = {CalculatePay():C2}";
//        public override string EmployeeType => "Asalariado por Comisión";
//    }

//    class Program
//    {
//        private static readonly List<Employee> Employees = new();

//        static void Main(string[] args)
//        {
//            Console.WriteLine("=== Sistema de Nómina - Gestión de Pagos Semanales ===");
//            Console.WriteLine("Selecciona una opción del menú.\n");

//            while (true)
//            {
//                Console.WriteLine("Menú Principal:");
//                Console.WriteLine("1. Agregar Empleado");
//                Console.WriteLine("2. Actualizar Empleado");
//                Console.WriteLine("3. Generar Reporte Semanal");
//                Console.WriteLine("4. Salir");
//                Console.Write("Selecciona una opción (1-4): ");

//                string? option = Console.ReadLine()?.Trim();

//                switch (option)
//                {
//                    case "1":
//                        AddEmployee();
//                        break;
//                    case "2":
//                        UpdateEmployee();
//                        break;
//                    case "3":
//                        GenerateReport();
//                        break;
//                    case "4":
//                        Console.WriteLine("¡Gracias por usar el Sistema de Nómina!");
//                        return;
//                    default:
//                        Console.WriteLine("Opción inválida. Intenta de nuevo.\n");
//                        break;
//                }
//            }
//        }

//        private static void AddEmployee()
//        {
//            Console.WriteLine("\n--- Agregar Nuevo Empleado ---");
//            Console.Write("Tipo de Empleado (1: Asalariado, 2: Por Horas, 3: Por Comisión, 4: Asalariado por Comisión): ");
//            string? typeInput = Console.ReadLine()?.Trim();

//            Employee? employee = typeInput switch
//            {
//                "1" => CreateSalariedEmployee(),
//                "2" => CreateHourlyEmployee(),
//                "3" => CreateCommissionEmployee(),
//                "4" => CreateBasePlusCommissionEmployee(),
//                _ => null
//            };

//            if (employee != null)
//            {
//                if (Employees.Any(e => e.SSN == employee.SSN))
//                {
//                    Console.WriteLine("Error: SSN ya existe. No se agregó el empleado.\n");
//                    return;
//                }

//                Employees.Add(employee);
//                Console.WriteLine($"Empleado {employee.FullName} agregado exitosamente.\n");
//            }
//            else
//            {
//                Console.WriteLine("Tipo inválido. Intenta de nuevo.\n");
//            }
//        }

//        private static SalariedEmployee CreateSalariedEmployee()
//        {
//            var emp = new SalariedEmployee();
//            PromptCommonFields(emp, promptFirstName: true);
//            Console.Write("Salario Semanal: $");
//            if (decimal.TryParse(Console.ReadLine(), out decimal salary))
//                emp.WeeklySalary = salary;
//            else
//            {
//                Console.WriteLine("Entrada inválida. Usando 0.");
//                emp.WeeklySalary = 0;
//            }
//            return emp;
//        }

//        private static HourlyEmployee CreateHourlyEmployee()
//        {
//            var emp = new HourlyEmployee();
//            PromptCommonFields(emp, promptFirstName: false);
//            Console.Write("Sueldo por Hora: $");
//            if (decimal.TryParse(Console.ReadLine(), out decimal rate))
//                emp.HourlyRate = rate;
//            else
//            {
//                Console.WriteLine("Entrada inválida. Usando 0.");
//                emp.HourlyRate = 0;
//            }
//            Console.Write("Horas Trabajadas (semanales): ");
//            if (decimal.TryParse(Console.ReadLine(), out decimal hours))
//                emp.HoursWorked = hours;
//            else
//            {
//                Console.WriteLine("Entrada inválida. Usando 0.");
//                emp.HoursWorked = 0;
//            }
//            return emp;
//        }

//        private static CommissionEmployee CreateCommissionEmployee()
//        {
//            var emp = new CommissionEmployee();
//            PromptCommonFields(emp, promptFirstName: true);
//            Console.Write("Ventas Brutas (semanales): $");
//            if (decimal.TryParse(Console.ReadLine(), out decimal sales))
//                emp.GrossSales = sales;
//            else
//            {
//                Console.WriteLine("Entrada inválida. Usando 0.");
//                emp.GrossSales = 0;
//            }
//            Console.Write("Tarifa de Comisión (e.g., 0.05 para 5%): ");
//            if (decimal.TryParse(Console.ReadLine(), out decimal rate))
//                emp.CommissionRate = rate;
//            else
//            {
//                Console.WriteLine("Entrada inválida. Usando 0.");
//                emp.CommissionRate = 0;
//            }
//            return emp;
//        }

//        private static BasePlusCommissionEmployee CreateBasePlusCommissionEmployee()
//        {
//            var emp = new BasePlusCommissionEmployee();
//            PromptCommonFields(emp, promptFirstName: true);
//            Console.Write("Ventas Brutas (semanales): $");
//            if (decimal.TryParse(Console.ReadLine(), out decimal sales))
//                emp.GrossSales = sales;
//            else
//            {
//                Console.WriteLine("Entrada inválida. Usando 0.");
//                emp.GrossSales = 0;
//            }
//            Console.Write("Tarifa de Comisión (e.g., 0.05 para 5%): ");
//            if (decimal.TryParse(Console.ReadLine(), out decimal commRate))
//                emp.CommissionRate = commRate;
//            else
//            {
//                Console.WriteLine("Entrada inválida. Usando 0.");
//                emp.CommissionRate = 0;
//            }
//            Console.Write("Salario Base: $");
//            if (decimal.TryParse(Console.ReadLine(), out decimal baseSalary))
//                emp.BaseSalary = baseSalary;
//            else
//            {
//                Console.WriteLine("Entrada inválida. Usando 0.");
//                emp.BaseSalary = 0;
//            }
//            return emp;
//        }

//        private static void PromptCommonFields(Employee emp, bool promptFirstName)
//        {
//            if (promptFirstName)
//            {
//                Console.Write("Primer Nombre: ");
//                emp.FirstName = Console.ReadLine()?.Trim();
//            }
//            Console.Write("Apellido Paterno: ");
//            emp.LastName = Console.ReadLine()?.Trim() ?? string.Empty;
//            Console.Write("Número de Seguro Social (SSN): ");
//            emp.SSN = Console.ReadLine()?.Trim() ?? string.Empty;
//        }

//        private static void UpdateEmployee()
//        {
//            if (!Employees.Any())
//            {
//                Console.WriteLine("No hay empleados para actualizar.\n");
//                return;
//            }

//            Console.Write("Ingresa SSN del empleado a actualizar: ");
//            string? ssn = Console.ReadLine()?.Trim();

//            var employee = Employees.FirstOrDefault(e => e.SSN == ssn);
//            if (employee == null)
//            {
//                Console.WriteLine("Empleado no encontrado.\n");
//                return;
//            }

//            Console.WriteLine($"\nActualizando: {employee.FullName} ({employee.EmployeeType})");
//            Console.WriteLine("Presiona Enter para mantener valor actual, o ingresa nuevo:");

//            bool hasFirstName = employee is not HourlyEmployee;
//            if (hasFirstName)
//            {
//                Console.Write($"Primer Nombre [{employee.FirstName}]: ");
//                string? input = Console.ReadLine()?.Trim();
//                if (!string.IsNullOrEmpty(input)) employee.FirstName = input;
//            }

//            Console.Write($"Apellido Paterno [{employee.LastName}]: ");
//            string? inputLast = Console.ReadLine()?.Trim();
//            if (!string.IsNullOrEmpty(inputLast)) employee.LastName = inputLast;

//            switch (employee)
//            {
//                case SalariedEmployee sal:
//                    Console.Write($"Salario Semanal [{sal.WeeklySalary:C2}]: $");
//                    if (decimal.TryParse(Console.ReadLine(), out decimal newSal)) sal.WeeklySalary = newSal;
//                    break;
//                case HourlyEmployee hour:
//                    Console.Write($"Sueldo por Hora [{hour.HourlyRate:C2}]: $");
//                    if (decimal.TryParse(Console.ReadLine(), out decimal newRate)) hour.HourlyRate = newRate;
//                    Console.Write($"Horas Trabajadas [{hour.HoursWorked}]: ");
//                    if (decimal.TryParse(Console.ReadLine(), out decimal newHours)) hour.HoursWorked = newHours;
//                    break;
//                case CommissionEmployee comm:
//                    Console.Write($"Ventas Brutas [{comm.GrossSales:C2}]: $");
//                    if (decimal.TryParse(Console.ReadLine(), out decimal newSales)) comm.GrossSales = newSales;
//                    Console.Write($"Tarifa Comisión [{comm.CommissionRate:P2}]: ");
//                    if (decimal.TryParse(Console.ReadLine(), out decimal newCommRate)) comm.CommissionRate = newCommRate;
//                    break;
//                case BasePlusCommissionEmployee baseComm:
//                    Console.Write($"Ventas Brutas [{baseComm.GrossSales:C2}]: $");
//                    if (decimal.TryParse(Console.ReadLine(), out decimal newSales2)) baseComm.GrossSales = newSales2;
//                    Console.Write($"Tarifa Comisión [{baseComm.CommissionRate:P2}]: ");
//                    if (decimal.TryParse(Console.ReadLine(), out decimal newCommRate2)) baseComm.CommissionRate = newCommRate2;
//                    Console.Write($"Salario Base [{baseComm.BaseSalary:C2}]: $");
//                    if (decimal.TryParse(Console.ReadLine(), out decimal newBase)) baseComm.BaseSalary = newBase;
//                    break;
//            }

//            Console.WriteLine("Empleado actualizado exitosamente.\n");
//        }

//        private static void GenerateReport()
//        {
//            if (!Employees.Any())
//            {
//                Console.WriteLine("No hay empleados para reportar.\n");
//                return;
//            }

//            Console.WriteLine("\n=== Reporte Semanal de Pagos ===");
//            decimal totalPay = 0;

//            foreach (var emp in Employees)
//            {
//                Console.WriteLine($"\nEmpleado: {emp.FullName} (SSN: {emp.SSN})");
//                Console.WriteLine($"Tipo de Contrato: {emp.EmployeeType}");
//                Console.WriteLine(emp.GetPayDetails());
//                totalPay += emp.CalculatePay();
//            }

//            Console.WriteLine($"\nTotal de Pagos Semanales: {totalPay:C2}");
//            Console.WriteLine("=== Fin del Reporte ===\n");
//        }
//    }
//}