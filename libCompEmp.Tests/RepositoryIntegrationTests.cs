using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using libCompEmp;

namespace libCompEmp.Tests
{
    public class RepositoryIntegrationTests
    {
        // Интеграционный тест 1: Полный сценарий работы
        // Создаём компании, добавляем сотрудников, проверяем всё
        [Fact]
        public void FullScenario_CreateCompaniesAndEmployees_WorksCorrectly()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            // Act - создаём компании
            var company1 = repo.AddCompany("TechCorp");
            var company2 = repo.AddCompany("SoftStudio");

            // добавляем сотрудников
            var emp1 = repo.AddEmployee("Ivan", company1);
            var emp2 = repo.AddEmployee("Maria", company1);
            var emp3 = repo.AddEmployee("Alex", company2);

            // Assert - проверяем компании
            Assert.NotNull(company1);
            Assert.NotNull(company2);
            Assert.Equal(1, company1.Id);
            Assert.Equal(2, company2.Id);
            Assert.Equal(2, context.Companies.Count);

            // проверяем сотрудников
            Assert.NotNull(emp1);
            Assert.NotNull(emp2);
            Assert.NotNull(emp3);
            Assert.Equal(company1.Id, emp1.CompanyId);
            Assert.Equal(company2.Id, emp3.CompanyId);

            // проверяем через методы репозитория
            Assert.Equal(2, repo.GetCompanies().Count());
            Assert.Equal(2, repo.GetEmployees(company1).Count());
            Assert.Equal(1, repo.GetEmployees(company2).Count());

            Assert.Equal(emp1.Id, repo.GetEmployee(emp1.Id, company1.Id).Id);
            Assert.Equal(emp3.Id, repo.GetEmployee(emp3.Id, company2.Id).Id);
        }

        // Интеграционный тест 2: Удаление компании со связанными сотрудниками
        // После удаления компании сотрудники должны быть отключены
        [Fact]
        public void RemoveCompany_WithEmployees_DisconnectsEmployees()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("CascadeCompany");
            var emp1 = repo.AddEmployee("Employee1", company);
            var emp2 = repo.AddEmployee("Employee2", company);

            // Act
            repo.RemoveCompany(company);

            // Assert
            Assert.Null(repo.GetCompany(company.Id));
            Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
            Assert.Null(emp1.Company);
            Assert.Null(emp2.Company);
            Assert.DoesNotContain(company, context.Companies);
        }
    }
}