using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole
{
    class Program
    {
        static void Main()
        {
            // создаём меню и запускаем приложение
            var app = new Menu();
            app.Run();
        }
    }
}