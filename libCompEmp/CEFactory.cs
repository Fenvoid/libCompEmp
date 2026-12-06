using System;
using System.Linq;

namespace libCompEmp
{
    // Фабрика создаёт компании и сотрудников, сама считает ID
    public class CEFactory : IDisposable
    {
        private readonly Repository _repo;
        private bool _disposed;

        public CEFactory(Repository repository)
        {
            if (repository is null)
            {
                throw new ArgumentNullException(nameof(repository));
            }

            _repo = repository;
        }

        public Company CreateCompany(string companyName)
        {
            ThrowIfDisposed();

            var companies = _repo.Context.Companies;

            // ID компании: 1 если список пуст, иначе макс + 1
            int id;
            if (companies.Count == 0)
            {
                id = 1;
            }
            else
            {
                id = companies.Max(c => c.Id) + 1;
            }

            var company = new Company(companyName, id);
            companies.Add(company);
            return company;
        }

        public Employee? CreateEmployee(string employeeName, int companyId)
        {
            ThrowIfDisposed();

            var company = _repo.GetCompany(companyId);
            if (company is null)
                return null;

            return CreateEmployee(employeeName, company);
        }

        public Employee? CreateEmployee(string employeeName, Company company)
        {
            ThrowIfDisposed();

            if (company is null)
                return null;

            if (string.IsNullOrWhiteSpace(employeeName))
                return null;

            // берём компанию из контекста, а не из параметра
            var target = _repo.GetCompany(company.Id);
            if (target is null)
                return null;

            // ID сотрудника уникален внутри компании
            int id;
            if (target.Employees.Count == 0)
            {
                id = 1;
            }
            else
            {
                id = target.Employees.Max(e => e.Id) + 1;
            }

            var employee = new Employee(employeeName, id, target);
            target.Employees.Add(employee);
            return employee;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(CEFactory));
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}