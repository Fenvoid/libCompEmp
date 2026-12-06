using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;

namespace CEConsole
{
    // Создаёт и настраивает все зависимости приложения
    public static class AppContextInitializer
    {
        public static Repository CreateRepository()
        {
            // контекст хранит все компании
            var context = new ApplicationContext();

            // репозиторий работает с контекстом
            var repository = new Repository(context);

            // фабрика создаёт компании и сотрудников
            var factory = new CEFactory(repository);

            // регистрируем фабрику в репозитории
            repository.FactoryRegistration(factory);

            return repository;
        }
    }
}