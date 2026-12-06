using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;

namespace CEConsole
{
    // Отвечает за форматированный вывод на экран
    public static class ViewUtils
    {
        // Выводит заголовок с очисткой экрана
        public static void PrintHeader(string title)
        {
            Console.Clear();
            Console.WriteLine(" ");
            Console.WriteLine($" {title}");
            Console.WriteLine(" ");
        }

        // Выводит обычное сообщение
        public static void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }

        // Выводит сообщение об ошибке красным цветом
        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        // Выводит разделительную линию
        public static void PrintSeparator()
        {
            Console.WriteLine(new string('-', 40));
        }

        // Выводит информацию о компании и её сотрудниках
        public static void PrintCompanyInfo(Company company)
        {
            Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");

            foreach (var emp in company.Employees)
            {
                PrintEmployeeInfo(emp);
            }
        }

        // Выводит информацию о сотруднике
        public static void PrintEmployeeInfo(Employee employee)
        {
            string companyName = employee.Company != null ? employee.Company.Name : "Неизвестно";
            Console.WriteLine($"  [Emp.ID: {employee.Id}] {employee.Name} → Компания: [{companyName}]");
        }
    }
}