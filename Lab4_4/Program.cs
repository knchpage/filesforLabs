using System;

namespace Lab4_3_Task_Report
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================================================");
            Console.WriteLine("   ПРОГРАММА: СУММА ЧЁТНЫХ И ПРОИЗВЕДЕНИЕ НЕЧЁТНЫХ ЧИСЕЛ");
            Console.WriteLine("========================================================================");
            
            bool continueProgram = true;
            
            while (continueProgram)
            {
                Console.WriteLine("\n" + new string('=', 60));
                
                // Ввод количества чисел
                Console.Write("Введите количество чисел для обработки: ");
                int n;
                while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                {
                    Console.WriteLine("Ошибка! Введите целое положительное число.");
                    Console.Write("Введите количество чисел для обработки: ");
                }
                
                // Инициализация переменных
                int sumEven = 0;
                long productOdd = 1;
                int evenCount = 0;
                int oddCount = 0;
                
                // Цикл для ввода и обработки чисел
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Введите число {i + 1}: ");
                    int number;
                    while (!int.TryParse(Console.ReadLine(), out number))
                    {
                        Console.WriteLine("Ошибка! Введите целое число.");
                        Console.Write($"Введите число {i + 1}: ");
                    }
                    
                    // Проверка чётности
                    if (number % 2 == 0)
                    {
                        sumEven += number;
                        evenCount++;
                    }
                    else
                    {
                        productOdd *= number;
                        oddCount++;
                    }
                }
                
                // Вывод результатов
                Console.WriteLine("\n" + new string('-', 40));
                Console.WriteLine("РЕЗУЛЬТАТЫ:");
                Console.WriteLine(new string('-', 40));
                
                if (evenCount > 0)
                {
                    Console.WriteLine($"Сумма чётных чисел: {sumEven}");
                }
                else
                {
                    Console.WriteLine("Нет чётных чисел");
                }
                
                if (oddCount > 0)
                {
                    Console.WriteLine($"Произведение нечётных чисел: {productOdd}");
                }
                else
                {
                    Console.WriteLine("Нет нечётных чисел");
                }
                
                Console.WriteLine(new string('=', 60));
                
                // Запрос на повторный запуск
                Console.Write("\nХотите выполнить ещё один расчёт? (да/нет): ");
                string response = Console.ReadLine()?.ToLower();
                continueProgram = (response == "да" || response == "д");
            }
            
            Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}