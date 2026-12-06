using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using libCompEmp;

namespace libCompEmp.Tests
{
    public class CompanyTests
    {
        // Тест 1: Добавление компании без фабрики
        // Ожидаемый результат: null
        [Fact]
        public void AddCompany_WithoutFactory_ReturnsNull()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            // фабрику НЕ регистрируем

            // Act
            var result = repo.AddCompany("TestCompany");

            // Assert
            Assert.Null(result);
        }

        // Тест 2: Добавление компании с фабрикой
        // Ожидаемый результат: компания создана, Id == 1, добавлена в контекст
        [Fact]
        public void AddCompany_WithFactory_CreatesCompany()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            // Act
            var company = repo.AddCompany("TestCompany");

            // Assert
            Assert.NotNull(company);
            Assert.Equal(1, company.Id);
            Assert.Contains(company, context.Companies);
        }

        // Тест 3: Добавление нескольких компаний
        // Ожидаемый результат: ID компаний 1, 2, 3
        [Fact]
        public void AddCompany_MultipleCompanies_AssignsCorrectIds()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            // Act
            var company1 = repo.AddCompany("Company1");
            var company2 = repo.AddCompany("Company2");
            var company3 = repo.AddCompany("Company3");

            // Assert
            Assert.Equal(1, company1.Id);
            Assert.Equal(2, company2.Id);
            Assert.Equal(3, company3.Id);
        }

        // Тест 4: Получение всех компаний
        // Ожидаемый результат: не пустая коллекция, количество совпадает
        [Fact]
        public void GetCompanies_WithCompanies_ReturnsAll()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            repo.AddCompany("Company1");
            repo.AddCompany("Company2");

            // Act
            var companies = repo.GetCompanies();

            // Assert
            Assert.NotNull(companies);
            Assert.Equal(2, companies.Count());
        }

        // Тест 5: Получение компании по ID
        // Ожидаемый результат: возвращена та же компания
        [Fact]
        public void GetCompany_ById_ReturnsCorrectCompany()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var created = repo.AddCompany("TestCompany");

            // Act
            var found = repo.GetCompany(created.Id);

            // Assert
            Assert.NotNull(found);
            Assert.Equal(created.Id, found.Id);
            Assert.Equal("TestCompany", found.Name);
        }

        // Тест 6: Получение компании по некорректному ID
        // Ожидаемый результат: null
        [Fact]
        public void GetCompany_InvalidId_ReturnsNull()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);

            // Act
            var result1 = repo.GetCompany(0);
            var result2 = repo.GetCompany(-1);

            // Assert
            Assert.Null(result1);
            Assert.Null(result2);
        }

        // Тест 7: Обновление компании
        // Ожидаемый результат: название изменено, ID остался прежним
        [Fact]
        public void UpdateCompany_ExistingCompany_UpdatesName()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("OldName");
            company.Name = "NewName";

            // Act
            var updated = repo.UpdateCompany(company);

            // Assert
            Assert.NotNull(updated);
            Assert.Equal("NewName", updated.Name);
            Assert.Equal(company.Id, updated.Id);
        }

        // Тест 8: Удаление компании
        // Ожидаемый результат: компания удалена, сотрудники отключены, GetCompany возвращает null
        [Fact]
        public void RemoveCompany_ExistingCompany_RemovesFromContext()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            var company = repo.AddCompany("TestCompany");
            var employee = repo.AddEmployee("Employee1", company);

            // Act
            repo.RemoveCompany(company);

            // Assert
            Assert.Null(repo.GetCompany(company.Id));
            Assert.Null(employee.Company);
            Assert.DoesNotContain(company, context.Companies);
        }
    }
}