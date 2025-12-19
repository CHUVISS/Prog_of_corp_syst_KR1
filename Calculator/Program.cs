namespace SimpleCalculator
{
    class Program
    {
        static double memory = 0; // Память калькулятора

        static void Main(string[] args)
        {
            bool exit = false;
            
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== КАЛЬКУЛЯТОР ===");
                Console.WriteLine($"Память: {memory}");
                Console.WriteLine("Выберите операцию:");
                Console.WriteLine("1. Сложение (+)");
                Console.WriteLine("2. Вычитание (-)");
                Console.WriteLine("3. Умножение (*)");
                Console.WriteLine("4. Деление (/)");
                Console.WriteLine("5. Остаток от деления (%)");
                Console.WriteLine("6. Обратное число (1/x)");
                Console.WriteLine("7. Квадрат числа (x^2)");
                Console.WriteLine("8. Квадратный корень (√x)");
                Console.WriteLine("9. M+ (добавить в память)");
                Console.WriteLine("10. M- (вычесть из памяти)");
                Console.WriteLine("11. MR (восстановить из памяти)");
                Console.WriteLine("12. Очистить память (MC)");
                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": Addition(); break;
                    case "2": Subtraction(); break;
                    case "3": Multiplication(); break;
                    case "4": Division(); break;
                    case "5": Modulo(); break;
                    case "6": Reciprocal(); break;
                    case "7": Square(); break;
                    case "8": SquareRoot(); break;
                    case "9": MemoryAdd(); break;
                    case "10": MemorySubtract(); break;
                    case "11": MemoryRecall(); break;
                    case "12": MemoryClear(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        static double GetNumber(string prompt)
        {
            double number;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out number))
                    return number;
                Console.WriteLine("Ошибка! Введите корректное число.");
            }
        }

        static void Addition()
        {
            double a = GetNumber("Введите первое число: ");
            double b = GetNumber("Введите второе число: ");
            Console.WriteLine($"Результат: {a} + {b} = {a + b}");
        }

        static void Subtraction()
        {
            double a = GetNumber("Введите первое число: ");
            double b = GetNumber("Введите второе число: ");
            Console.WriteLine($"Результат: {a} - {b} = {a - b}");
        }

        static void Multiplication()
        {
            double a = GetNumber("Введите первое число: ");
            double b = GetNumber("Введите второе число: ");
            Console.WriteLine($"Результат: {a} * {b} = {a * b}");
        }

        static void Division()
        {
            double a = GetNumber("Введите делимое: ");
            double b;
            while (true)
            {
                b = GetNumber("Введите делитель: ");
                if (b != 0) break;
                Console.WriteLine("Ошибка! Деление на ноль невозможно.");
            }
            Console.WriteLine($"Результат: {a} / {b} = {a / b}");
        }

        static void Modulo()
        {
            double a = GetNumber("Введите первое число: ");
            double b;
            while (true)
            {
                b = GetNumber("Введите второе число: ");
                if (b != 0) break;
                Console.WriteLine("Ошибка! Деление на ноль невозможно.");
            }
            Console.WriteLine($"Результат: {a} % {b} = {a % b}");
        }

        static void Reciprocal()
        {
            double x;
            while (true)
            {
                x = GetNumber("Введите число: ");
                if (x != 0) break;
                Console.WriteLine("Ошибка! Нельзя получить обратное число к нулю.");
            }
            Console.WriteLine($"Результат: 1 / {x} = {1 / x}");
        }

        static void Square()
        {
            double x = GetNumber("Введите число: ");
            Console.WriteLine($"Результат: {x}^2 = {x * x}");
        }

        static void SquareRoot()
        {
            double x;
            while (true)
            {
                x = GetNumber("Введите число: ");
                if (x >= 0) break;
                Console.WriteLine("Ошибка! Нельзя извлечь корень из отрицательного числа.");
            }
            Console.WriteLine($"Результат: √{x} = {Math.Sqrt(x)}");
        }

        static void MemoryAdd()
        {
            double x = GetNumber("Введите число для добавления в память: ");
            memory += x;
            Console.WriteLine($"Память обновлена: {memory}");
        }

        static void MemorySubtract()
        {
            double x = GetNumber("Введите число для вычитания из памяти: ");
            memory -= x;
            Console.WriteLine($"Память обновлена: {memory}");
        }

        static void MemoryRecall()
        {
            Console.WriteLine($"Текущее значение в памяти: {memory}");
        }

        static void MemoryClear()
        {
            memory = 0;
            Console.WriteLine("Память очищена.");
        }
    }
}