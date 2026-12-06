using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole
{
    public static class ConsoleInput
    {
        // Считывает целое число, повторяет запрос при ошибке
        public static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            int result;
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                ViewUtils.PrintError("Введите корректное целое число.");
                Console.Write(prompt);
            }
            return result;
        }

        // Считывает строку, может вернуть null если пользователь ничего не ввёл
        public static string? ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine()?.Trim();
        }

        // Запрашивает подтверждение действия (y/n, да/нет)
        public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim().ToLower();
            return input is "y" or "yes" or "да" or "д";
        }
    }
}
