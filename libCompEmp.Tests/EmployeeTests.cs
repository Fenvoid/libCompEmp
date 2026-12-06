using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using libCompEmp;

namespace libCompEmp.Tests
{
    public class EmployeeTests
    {
        // Тест 1: Добавление сотрудника без фабрики
        // Ожидаемый результат: null
        [Fact]
        public void AddEmployee_WithoutFactory_ReturnsNull()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var company = new Company("TestCompany", 1);

            // Act
            var result = repo.AddEmployee("Employee1", company);

            // Assert
            Assert.Null(result);
        }

        // Тест 2: Добавление сотрудника по объекту компании
        // Ожидаемый результат: сотрудник создан, связан с компанией
        [Fact]
        public void AddEmployee_WithCompanyObject_CreatesEmployee()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("TestCompany");

            // Act
            var employee = repo.AddEmployee("Ivan", company);

            // Assert
            Assert.NotNull(employee);
            Assert.Equal(company.Id, employee.CompanyId);
            Assert.Equal(company, employee.Company);
            Assert.Contains(employee, company.Employees);
        }

        // Тест 3: Добавление сотрудника по ID компании
        // Ожидаемый результат: сотрудник создан, связан с компанией
        [Fact]
        public void AddEmployee_WithCompanyId_CreatesEmployee()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("TestCompany");

            // Act
            var employee = repo.AddEmployee("Petrov", company.Id);

            // Assert
            Assert.NotNull(employee);
            Assert.Equal(company.Id, employee.CompanyId);
            Assert.Equal(company, employee.Company);
        }

        // Тест 4: Добавление нескольких сотрудников
        // Ожидаемый результат: ID сотрудников 1, 2
        [Fact]
        public void AddEmployee_MultipleEmployees_AssignsCorrectIds()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("TestCompany");

            // Act
            var emp1 = repo.AddEmployee("Employee1", company);
            var emp2 = repo.AddEmployee("Employee2", company);

            // Assert
            Assert.Equal(1, emp1.Id);
            Assert.Equal(2, emp2.Id);
        }

        // Тест 5: Получение всех сотрудников компании
        // Ожидаемый результат: количество сотрудников совпадает
        [Fact]
        public void GetEmployees_WithCompany_ReturnsAllEmployees()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("TestCompany");
            repo.AddEmployee("Employee1", company);
            repo.AddEmployee("Employee2", company);

            // Act
            var employees = repo.GetEmployees(company);

            // Assert
            Assert.NotNull(employees);
            Assert.Equal(2, employees.Count());
        }

        // Тест 6: Получение сотрудника по ID
        // Ожидаемый результат: сотрудник найден
        [Fact]
        public void GetEmployee_ById_ReturnsCorrectEmployee()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("TestCompany");
            var employee = repo.AddEmployee("Employee1", company);

            // Act
            var found = repo.GetEmployee(employee.Id, company.Id);

            // Assert
            Assert.NotNull(found);
            Assert.Equal(employee.Id, found.Id);
            Assert.Equal("Employee1", found.Name);
        }

        // Тест 7: Получение сотрудника по некорректным ID
        // Ожидаемый результат: null
        [Fact]
        public void GetEmployee_InvalidIds_ReturnsNull()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);

            // Act
            var result1 = repo.GetEmployee(0, 1);
            var result2 = repo.GetEmployee(1, 0);
            var result3 = repo.GetEmployee(-1, -1);

            // Assert
            Assert.Null(result1);
            Assert.Null(result2);
            Assert.Null(result3);
        }

        // Тест 8: Обновление сотрудника
        // Ожидаемый результат: имя обновлено, ID остался прежним
        [Fact]
        public void UpdateEmployee_ExistingEmployee_UpdatesName()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("TestCompany");
            var employee = repo.AddEmployee("OldName", company);
            employee.Name = "NewName";

            // Act
            var updated = repo.UpdateEmployee(employee, company);

            // Assert
            Assert.NotNull(updated);
            Assert.Equal("NewName", updated.Name);
            Assert.Equal(employee.Id, updated.Id);
        }

        // Тест 9: Удаление сотрудника
        // Ожидаемый результат: сотрудник удалён из коллекции компании
        [Fact]
        public void RemoveEmployee_ExistingEmployee_RemovesFromCompany()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("TestCompany");
            var employee = repo.AddEmployee("Employee1", company);

            // Act
            repo.RemoveEmployee(employee, company);

            // Assert
            Assert.DoesNotContain(employee, company.Employees);
            Assert.Null(employee.Company);
        }
    }
}