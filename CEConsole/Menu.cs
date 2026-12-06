using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;

namespace CEConsole
{
    // Реализует циклическое консольное меню
    public class Menu
    {
        private readonly Repository _repo;

        public Menu()
        {
            _repo = AppContextInitializer.CreateRepository();
        }

        // Запускает главное меню приложения
        public void Run()
        {
            bool running = true;

            while (running)
            {
                ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");

                Console.WriteLine("1. Управление компаниями");
                Console.WriteLine("2. Управление сотрудниками");
                Console.WriteLine("3. Просмотр данных");
                Console.WriteLine("4. Очистка всех данных");
                Console.WriteLine("5. Выход");

                int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");

                switch (choice)
                {
                    case 1:
                        CompanyMenu();
                        break;
                    case 2:
                        EmployeeMenu();
                        break;
                    case 3:
                        ViewData();
                        break;
                    case 4:
                        ClearData();
                        break;
                    case 5:
                        running = false;
                        break;
                    default:
                        ViewUtils.PrintError("Неверный выбор.");
                        break;
                }
            }
        }

        // Подменю управления компаниями
        private void CompanyMenu()
        {
            bool back = false;

            while (!back)
            {
                ViewUtils.PrintHeader("Управление компаниями");

                Console.WriteLine("1. Добавить компанию");
                Console.WriteLine("2. Показать список компаний");
                Console.WriteLine("3. Обновить компанию");
                Console.WriteLine("4. Удалить компанию");
                Console.WriteLine("5. Назад");

                int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");

                switch (choice)
                {
                    case 1:
                        AddCompany();
                        break;
                    case 2:
                        ShowCompanies();
                        break;
                    case 3:
                        UpdateCompany();
                        break;
                    case 4:
                        DeleteCompany();
                        break;
                    case 5:
                        back = true;
                        break;
                }

                if (!back)
                {
                    Console.WriteLine("\nНажмите Enter...");
                    Console.ReadLine();
                }
            }
        }

        // Добавление новой компании
        private void AddCompany()
        {
            string? name = ConsoleInput.ReadString("Название компании: ");

            if (string.IsNullOrWhiteSpace(name))
            {
                ViewUtils.PrintError("Название не может быть пустым.");
                return;
            }

            Company? comp = _repo.AddCompany(name);

            if (comp != null)
            {
                ViewUtils.PrintMessage($"Компания '{comp.Name}' создана (ID: {comp.Id})");
            }
            else
            {
                ViewUtils.PrintError("Ошибка создания компании.");
            }
        }

        // Показ списка всех компаний
        private void ShowCompanies()
        {
            var companies = _repo.GetCompanies();

            if (!companies.Any())
            {
                ViewUtils.PrintMessage("Нет компаний.");
                return;
            }

            foreach (var c in companies)
            {
                ViewUtils.PrintCompanyInfo(c);
            }
        }

        // Обновление названия компании по ID
        private void UpdateCompany()
        {
            int id = ConsoleInput.ReadInt("ID компании для обновления: ");

            Company? existing = _repo.GetCompany(id);

            if (existing == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                return;
            }

            string? newName = ConsoleInput.ReadString($"Новое название (текущее: {existing.Name}): ");

            if (string.IsNullOrWhiteSpace(newName))
            {
                ViewUtils.PrintError("Название не может быть пустым.");
                return;
            }

            existing.Name = newName;
            _repo.UpdateCompany(existing);

            ViewUtils.PrintMessage("Компания обновлена.");
        }

        // Удаление компании по ID с подтверждением
        private void DeleteCompany()
        {
            int delId = ConsoleInput.ReadInt("ID компании для удаления: ");

            Company? toDelete = _repo.GetCompany(delId);

            if (toDelete == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                return;
            }

            if (ConsoleInput.Confirm())
            {
                _repo.RemoveCompany(toDelete);
                ViewUtils.PrintMessage("Компания удалена.");
            }
            else
            {
                ViewUtils.PrintMessage("Действие отменено.");
            }
        }

        // Подменю управления сотрудниками
        private void EmployeeMenu()
        {
            bool back = false;

            while (!back)
            {
                ViewUtils.PrintHeader("Управление сотрудниками");

                Console.WriteLine("1. Добавить сотрудника");
                Console.WriteLine("2. Показать сотрудников");
                Console.WriteLine("3. Обновить сотрудника");
                Console.WriteLine("4. Удалить сотрудника");
                Console.WriteLine("5. Назад");

                int choice = ConsoleInput.ReadInt("\nВыберите пункт: ");

                switch (choice)
                {
                    case 1:
                        AddEmployee();
                        break;
                    case 2:
                        ShowEmployees();
                        break;
                    case 3:
                        UpdateEmployee();
                        break;
                    case 4:
                        DeleteEmployee();
                        break;
                    case 5:
                        back = true;
                        break;
                }

                if (!back)
                {
                    Console.WriteLine("\nНажмите Enter...");
                    Console.ReadLine();
                }
            }
        }

        // Добавление сотрудника в компанию
        private void AddEmployee()
        {
            int compId = ConsoleInput.ReadInt("ID компании: ");

            Company? company = _repo.GetCompany(compId);

            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                return;
            }

            string? empName = ConsoleInput.ReadString("Имя сотрудника: ");

            if (string.IsNullOrWhiteSpace(empName))
            {
                ViewUtils.PrintError("Имя не может быть пустым.");
                return;
            }

            Employee? emp = _repo.AddEmployee(empName, company);

            if (emp != null)
            {
                ViewUtils.PrintMessage($"Сотрудник '{emp.Name}' создан (ID: {emp.Id})");
            }
            else
            {
                ViewUtils.PrintError("Ошибка создания сотрудника.");
            }
        }

        // Показ сотрудников компании
        private void ShowEmployees()
        {
            int cId = ConsoleInput.ReadInt("ID компании: ");

            Company? c = _repo.GetCompany(cId);

            if (c == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                return;
            }

            var emps = _repo.GetEmployees(c);

            if (!emps.Any())
            {
                ViewUtils.PrintMessage("Нет сотрудников.");
                return;
            }

            foreach (var e in emps)
            {
                Console.WriteLine($"[ID: {e.Id}] {e.Name}");
            }
        }

        // Обновление имени сотрудника
        private void UpdateEmployee()
        {
            int uCompId = ConsoleInput.ReadInt("ID компании: ");

            Company? uComp = _repo.GetCompany(uCompId);

            if (uComp == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                return;
            }

            int uEmpId = ConsoleInput.ReadInt("ID сотрудника: ");

            Employee? uEmp = _repo.GetEmployee(uEmpId, uCompId);

            if (uEmp == null)
            {
                ViewUtils.PrintError("Сотрудник не найден.");
                return;
            }

            string? newName = ConsoleInput.ReadString($"Новое имя (текущее: {uEmp.Name}): ");

            if (string.IsNullOrWhiteSpace(newName))
            {
                ViewUtils.PrintError("Имя не может быть пустым.");
                return;
            }

            uEmp.Name = newName;
            _repo.UpdateEmployee(uEmp, uComp);

            ViewUtils.PrintMessage("Сотрудник обновлён.");
        }

        // Удаление сотрудника с подтверждением
        private void DeleteEmployee()
        {
            int dCompId = ConsoleInput.ReadInt("ID компании: ");

            Company? dComp = _repo.GetCompany(dCompId);

            if (dComp == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                return;
            }

            int dEmpId = ConsoleInput.ReadInt("ID сотрудника: ");

            Employee? dEmp = _repo.GetEmployee(dEmpId, dCompId);

            if (dEmp == null)
            {
                ViewUtils.PrintError("Сотрудник не найден.");
                return;
            }

            if (ConsoleInput.Confirm())
            {
                _repo.RemoveEmployee(dEmp, dComp);
                ViewUtils.PrintMessage("Сотрудник удалён.");
            }
            else
            {
                ViewUtils.PrintMessage("Действие отменено.");
            }
        }

        // Просмотр всех данных (компании и сотрудники)
        private void ViewData()
        {
            ViewUtils.PrintHeader("Просмотр данных");

            var companies = _repo.GetCompanies();

            Console.WriteLine($"Всего компаний: {companies.Count()}");
            ViewUtils.PrintSeparator();

            foreach (var c in companies)
            {
                ViewUtils.PrintCompanyInfo(c);
            }

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        // Очистка всех данных с подтверждением
        private void ClearData()
        {
            if (ConsoleInput.Confirm("Вы уверены, что хотите очистить ВСЕ данные? (y/n): "))
            {
                _repo.Context.Companies.Clear();
                ViewUtils.PrintMessage("Все данные очищены.");
            }
            else
            {
                ViewUtils.PrintMessage("Очистка отменена.");
            }

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}